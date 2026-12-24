shader_type canvas_item;
render_mode blend_mix;

// 阴谋：数字化全息 + 背后烟雾与扭曲（海市蜃楼）。
// 内层（card_mask 内）：读屏扭曲后的卡面 → 叠烟雾 → 叠数字全息 → 描边。
// 外层（outer_pass）只飘卡外一圈雾，用同一个卡面 SDF 反裁，不读屏。
//
// 读屏必须先在场景里放 BackBufferCopy：screen_tex 取的是「最近一次 backbuffer 拷贝」，
// 否则快照可能只含卡牌早期节点。屏幕纹理是预乘 alpha，采样后要除回直通。
//
// 不要用「同色重影」做虚影：采样到的就是卡面自身像素，mix 回同色区域视觉恒等，怎么调都看不见。
// 想让整张牌动起来只能改采样位置——位移会带动卡图轮廓/文字边缘，才看得见。
//
// 位移必须用导数雅可比换到屏幕空间：卡面本地像素直加 SCREEN_PIXEL_SIZE 的话，
// 手牌把卡牌旋转/缩放后扰动方向会与卡面轴线错开，且幅度不随卡牌缩放。
//
// 扫描线/数据流柱/方块都是高周期图案：卡牌缩小时会欠采样，糊成斜向摩列
// （表现为「扫描方向不对」）。都用 aa_fade 按屏幕周期淡出。

uniform sampler2D noise_tex : repeat_enable, filter_linear;
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;

// 本节点矩形（像素）。SDF 以卡面中心为原点：内层 == 卡面，外层为外扩后的尺寸。
uniform vec2 rect_px = vec2(300.0, 422.0);
uniform vec2 card_px = vec2(300.0, 422.0);
uniform float corner_radius : hint_range(0.0, 0.2) = 0.055;

// 烟雾
uniform vec2 smoke_tiling = vec2(1.6, 2.2);
uniform float smoke_speed : hint_range(0.0, 0.4) = 0.05;
uniform float smoke_alpha : hint_range(0.0, 1.0) = 0.5;
uniform vec4 smoke_dark : source_color = vec4(0.10, 0.07, 0.28, 1.0);
uniform vec4 smoke_light : source_color = vec4(0.55, 0.47, 0.98, 1.0);

// 扭曲（海市蜃楼）：读屏后按噪声位移重采样整张卡
uniform float distort_strength : hint_range(0.0, 16.0) = 2.0;
uniform float distort_scale : hint_range(1.0, 30.0) = 9.0;
uniform float distort_speed : hint_range(0.0, 4.0) = 0.6;

// 数字全息
uniform vec4 holo_color : source_color = vec4(0.45, 0.88, 1.0, 1.0);
uniform float scan_density : hint_range(20.0, 600.0) = 160.0;
uniform float scan_speed : hint_range(0.0, 8.0) = 1.6;
uniform float scan_alpha : hint_range(0.0, 1.0) = 0.18;
uniform float stream_columns : hint_range(10.0, 220.0) = 64.0;
uniform float stream_speed : hint_range(0.0, 3.0) = 0.55;
uniform float stream_alpha : hint_range(0.0, 1.0) = 0.18;
uniform float block_density : hint_range(8.0, 120.0) = 34.0;
uniform float block_alpha : hint_range(0.0, 1.0) = 0.12;

// 边缘描边（内层）/ 卡外雾环带（外层）
uniform vec4 edge_color : source_color = vec4(0.72, 0.96, 1.0, 1.0);
uniform float edge_width : hint_range(0.0, 40.0) = 2.5;
uniform bool outer_pass = false;
uniform float outer_alpha : hint_range(0.0, 1.0) = 0.45;
uniform float outer_fade : hint_range(4.0, 120.0) = 46.0;

float hash21(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

// 双线性平滑的值噪声：给扭曲提供平滑起伏，不用 fbm，避免高频抖动
float value_noise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	float a = hash21(i);
	float b = hash21(i + vec2(1.0, 0.0));
	float c = hash21(i + vec2(0.0, 1.0));
	float d = hash21(i + vec2(1.0, 1.0));
	return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

// 高周期图案的屏率自适应：d = fwidth(周期坐标)，屏幕周期 = 1/d。
// 周期低于 min_px 时必然欠采样（手牌里卡牌被缩小），淡出比硬画干净。
float aa_fade(float d, float min_px) {
	float period_px = 1.0 / max(d, 1e-6);
	return clamp((period_px - 1.0) / max(min_px - 1.0, 1e-6), 0.0, 1.0);
}

// 到最近周期边界的距离（0..0.5），用夹画可抗锯齿的软边带
float band_dist(float p) {
	return abs(fract(p + 0.5) - 0.5);
}

float rounded_rect_sdf(vec2 p, vec2 half_size, float radius) {
	vec2 d = abs(p) - half_size + vec2(radius);
	return length(max(d, vec2(0.0))) + min(max(d.x, d.y), 0.0) - radius;
}

void fragment() {
	// 顶点色：卡牌淡出/变灰时 overlay 要跟着走
	vec4 tint = COLOR;

	float t = TIME;
	vec2 uv = UV;
	vec2 p = (uv - 0.5) * rect_px;
	// 用卡高归一化，烟雾与网格才不会因 300:422 的宽高比被压扁
	vec2 np = p / card_px.y;

	// 两层异速异向滚动（原版烟雾弥漫的双采样思路），叠出翻涌感
	vec2 s1 = np * smoke_tiling * vec2(1.0, 1.4) - vec2(0.0, t * smoke_speed);
	vec2 s2 = np * smoke_tiling * 1.55 + vec2(t * smoke_speed * 0.7, -t * smoke_speed * 0.4);
	float n = mix(texture(noise_tex, s1 * 0.6).r, texture(noise_tex, s2 * 0.6).r, 0.45);
	float smoke = smoothstep(0.30, 0.92, n);

	// 卡面圆角：内层画描边，外层反裁出卡外环带
	float sdf = rounded_rect_sdf(p, card_px * 0.5, corner_radius * card_px.y);

	if (outer_pass) {
		// 只在卡外：sdf=0 处为 0，出边 3px 最强，再往外淡出
		float ring = smoothstep(0.0, 3.0, sdf) * (1.0 - smoothstep(3.0, outer_fade, sdf));
		float oa = ring * (0.3 + 0.7 * smoke) * outer_alpha;
		vec3 oc = mix(smoke_dark.rgb, smoke_light.rgb, smoke);
		COLOR = vec4(oc * tint.rgb, oa * tint.a);
	} else {
		// ① 扭曲：读屏后按平滑噪声位移重采样，整张牌轻微游动
		vec2 nq = np * distort_scale;
		float nt = t * distort_speed;
		float nx = value_noise(nq + vec2(0.0, -nt)) - 0.5;
		float ny = value_noise(nq * 1.3 + vec2(19.3, -nt * 1.4)) - 0.5;
		// 位移以「卡面本地像素」为单位，再用导数雅可比换到屏幕 UV。
		mat2 jac_screen = mat2(dFdx(SCREEN_UV), dFdy(SCREEN_UV));
		mat2 jac_local = mat2(dFdx(UV), dFdy(UV));
		vec2 off_screen = vec2(0.0);
		// 卡牌尺寸为 0（入场/消失动画）时雅可比退化，inverse 会出 NaN
		if (abs(determinant(jac_local)) > 1e-12) {
			off_screen = jac_screen * inverse(jac_local) * (vec2(nx, ny) * 2.0 * distort_strength / rect_px);
		}
		vec4 base = texture(screen_tex, SCREEN_UV + off_screen);
		if (base.a > 0.0001) {
			base.rgb /= base.a; // 预乘 → 直通
		}
		vec3 rgb = base.rgb;
		float a = base.a;

		// ② 烟雾铺在卡面上
		vec3 smoke_col = mix(smoke_dark.rgb, smoke_light.rgb, smoke);
		float sa = smoke * smoke_alpha;
		rgb = mix(rgb, smoke_col, sa);
		a = a + sa * (1.0 - a);

		// ③ 数字全息：扫描线（软边带，抗欠采样）
		float sphase = uv.y * scan_density - t * scan_speed;
		float sdelta = fwidth(sphase);
		// 原带宽只有 ~0.4 屏幕像素（亚像素），加宽到至少 1 像素后再按比例降亮度，
		// 否则选中态会突然变粗变亮。
		float shalf = max(0.07, sdelta);
		float scan = 1.0 - smoothstep(shalf - sdelta, shalf + sdelta, band_dist(sphase));
		scan *= (0.07 / shalf) * aa_fade(sdelta, 2.6);

		// 竖直上升数据流线条（稀疏克制，减少对卡面文字的遮挡）
		float xp = uv.x * stream_columns;
		float xdelta = fwidth(xp);
		float col = floor(xp);
		// 第二分量必须随列变化：写死常数会让 p3.x==p3.z 退化，成片列哈希偏低
		float cr = hash21(vec2(col, col * 0.37 + 7.0));
		float active = step(0.wwww, cr);
		float yphase = uv.y * (3.0 + cr * 6.0) + t * stream_speed * (0.5 + cr) + cr * 13.0;
		float ydelta = fwidth(yphase);
		float streak = smoothstep(0.86 - ydelta, 1.0, fract(yphase)) * active;
		float xf = fract(xp);
		float bar = smoothstep(0.0, 0.14 + xdelta, xf) * (1.0 - smoothstep(0.86 - xdelta, 1.0, xf));
		float flicker = 0.6 + 0.4 * sin(t * 11.0 + cr * 40.0);
		float stream = streak * bar * flicker * aa_fade(max(xdelta, ydelta), 2.2);

		// 零星闪烁量子方块（显著降低出现密度，缩到亚像素时淡出）
		vec2 grid = vec2(uv.x * block_density, uv.y * block_density * 1.4);
		vec2 gid = floor(grid);
		float br = hash21(gid + 3.7);
		float block = step(0.982, br) * step(0.55, fract(t * (0.35 + br * 1.4) + br * 9.0));
		block *= aa_fade(max(fwidth(grid.x), fwidth(grid.y)), 2.2);

		float scan_a = scan * scan_alpha;
		float stream_a = stream * stream_alpha;
		float block_a = block * block_alpha;
		float holo_a = clamp(scan_a + stream_a + block_a, 0.0, 1.0);
		vec3 holo = vec3(0.0);
		if (holo_a > 0.0001) {
			holo = (holo_color.rgb * (scan_a + stream_a) + vec3(0.92, 0.88, 1.0) * block_a) / holo_a;
		}
		rgb = mix(rgb, holo, holo_a);
		a = a + holo_a * (1.0 - a);

		// ④ 描边：细线随信号不稳定地闪（edge_width 为 0 时 smoothstep 退化，兜一下）
		float edge = 1.0 - smoothstep(0.0, max(edge_width, 0.001), abs(sdf));
		edge *= 0.55 + 0.45 * sin(t * 3.0 + uv.y * 24.0);
		float ek = edge * 0.85;
		rgb = mix(rgb, edge_color.rgb, ek);
		a = a + ek * (1.0 - a);

		COLOR = vec4(rgb * tint.rgb, a * tint.a);
	}
}
