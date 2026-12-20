shader_type canvas_item;
render_mode blend_mix, unshaded;

// 蜃楼背景数字化滤镜（像素驱动版，仅作用于战斗背景）：
// 1) 基于背景原图的 Sobel 亮度+色度边缘提取 → 清晰青白发光线框轮廓
// 2) 背景原图亮度映射为深靛紫/电蓝/柔和冰蓝 + 局部矩形像素块微量化与表层电路纹理
// 3) 自下而上上升的数据光丝、像素颗粒与小型「0」「1」文本粒子（1~4 层克制稀疏，5~6 层增多）
// 4) 6 层改为低频稀疏的数字化方块错乱闪烁 + 细微切片故障 + 静态双色边缘虚影与清透光泽（无波浪摇晃、控亮不刺眼）

uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;

// 圆形扩散参数（UV 空间，center 为玩家脚底）
uniform vec2 ring_center = vec2(0.28, 0.72);
uniform float aspect = 1.7777778;
uniform float ring_radius = 2.5;
uniform float ring_edge_alpha : hint_range(0.0, 1.0) = 0.0;

// 1~6 层控制与全局淡出
uniform float effect_strength : hint_range(0.0, 1.0) = 0.22;
uniform float tint_strength : hint_range(0.0, 1.0) = 0.24;
uniform float pattern_density : hint_range(0.0, 1.0) = 0.18;
uniform float gloss_boost : hint_range(0.0, 1.0) = 0.0;
uniform float mirage_distort : hint_range(0.0, 1.0) = 0.0;
uniform float fade_alpha : hint_range(0.0, 1.0) = 1.0;

uniform float anim_speed : hint_range(0.0, 3.0) = 1.0;
uniform float bg_brightness : hint_range(0.5, 2.0) = 1.0;

// 数字化故障方块（中大块 / 小碎片 / 细横条切片）
uniform vec2 glitch_a_grid = vec2(20.0, 14.0);
uniform float glitch_a_freq : hint_range(0.0, 20.0) = 2.2;
uniform float glitch_a_ratio : hint_range(0.0, 0.5) = 0.032;
uniform vec2 glitch_a_offset = vec2(0.065, 0.030);

uniform vec2 glitch_b_grid = vec2(34.0, 24.0);
uniform float glitch_b_freq : hint_range(0.0, 20.0) = 3.1;
uniform float glitch_b_ratio : hint_range(0.0, 0.5) = 0.024;
uniform float glitch_b_offset_x : hint_range(0.0, 0.25) = 0.045;

uniform float strip_rows : hint_range(10.0, 240.0) = 86.0;
uniform float strip_freq : hint_range(0.0, 20.0) = 3.5;
uniform float strip_ratio : hint_range(0.0, 0.5) = 0.032;
uniform float strip_shift_px : hint_range(0.0, 80.0) = 18.0;

float hash11(float p) {
	p = fract(p * 0.1031);
	p *= p + 33.33;
	p *= p + p;
	return fract(p);
}

float hash21(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

float luma(vec3 c) {
	return dot(c, vec3(0.2126, 0.7152, 0.0722));
}

// 3x5 点阵程序化绘制小型 "0" / "1" 字形（cell_uv 在 [0,1] 内）
float binary_glyph(vec2 cell_uv, float is_one) {
	vec2 g = (cell_uv - vec2(0.30, 0.22)) / vec2(0.40, 0.56);
	if (g.x < 0.0 || g.x >= 1.0 || g.y < 0.0 || g.y >= 1.0) {
		return 0.0;
	}
	int cx = int(floor(g.x * 3.0));
	int cy = int(floor(g.y * 5.0));
	if (is_one > 0.5) {
		bool stem = (cx == 1);
		bool hook = (cy == 1 && cx == 0);
		bool foot = (cy == 4);
		return (stem || hook || foot) ? 1.0 : 0.0;
	} else {
		bool border = (cx == 0 || cx == 2 || cy == 0 || cy == 4);
		return border ? 1.0 : 0.0;
	}
}

// 单尺度 Sobel 边缘强度（兼顾亮度差与色相边界）
float sobel_edge(vec2 uv, vec2 px) {
	vec3 c00 = texture(screen_tex, clamp(uv + vec2(-px.x, -px.y), vec2(0.001), vec2(0.999))).rgb;
	vec3 c10 = texture(screen_tex, clamp(uv + vec2(0.0,   -px.y), vec2(0.001), vec2(0.999))).rgb;
	vec3 c20 = texture(screen_tex, clamp(uv + vec2(px.x,  -px.y), vec2(0.001), vec2(0.999))).rgb;
	vec3 c01 = texture(screen_tex, clamp(uv + vec2(-px.x, 0.0),   vec2(0.001), vec2(0.999))).rgb;
	vec3 c21 = texture(screen_tex, clamp(uv + vec2(px.x,  0.0),   vec2(0.001), vec2(0.999))).rgb;
	vec3 c02 = texture(screen_tex, clamp(uv + vec2(-px.x, px.y),  vec2(0.001), vec2(0.999))).rgb;
	vec3 c12 = texture(screen_tex, clamp(uv + vec2(0.0,   px.y),  vec2(0.001), vec2(0.999))).rgb;
	vec3 c22 = texture(screen_tex, clamp(uv + vec2(px.x,  px.y),  vec2(0.001), vec2(0.999))).rgb;

	vec3 gx = -c00 - 2.0 * c01 - c02 + c20 + 2.0 * c21 + c22;
	vec3 gy = -c00 - 2.0 * c10 - c20 + c02 + 2.0 * c12 + c22;
	float g_rgb = length(gx) + length(gy);
	float g_lum = abs(luma(gx)) + abs(luma(gy));
	return max(g_lum * 1.15, g_rgb * 0.55);
}

void fragment() {
	vec2 uv = SCREEN_UV;
	float t = TIME * anim_speed;

	// 圆形扩散遮罩（玩家脚底为圆心）
	vec2 dvec = uv - ring_center;
	dvec.x *= aspect;
	float dist = length(dvec);
	float angle_bin = floor(atan(dvec.y, dvec.x) * 32.0);
	float edge_jitter = (hash11(angle_bin + floor(t * 24.0) * 0.37) - 0.5) * 0.020 * ring_edge_alpha;
	float soft = 0.026;
	float inside_mask = 1.0 - smoothstep(ring_radius - soft + edge_jitter, ring_radius + soft + edge_jitter, dist);
	float wave_band = (1.0 - smoothstep(0.0, 0.050, abs(dist - ring_radius - edge_jitter))) * ring_edge_alpha;

	vec3 src = texture(screen_tex, uv).rgb;
	float blend_mask = inside_mask * fade_alpha;

	// 1. 低频稀疏数字化方块错乱闪烁 + 细微横向切片故障（无波浪摇晃，6 层最鲜明）
	// 1a. 中大尺寸矩形故障方块
	vec2 glitch_grid_a = vec2(max(glitch_a_grid.x, 1.0) * aspect, max(glitch_a_grid.y, 1.0));
	vec2 g_id_a = floor(uv * glitch_grid_a);
	float g_tick_a = floor(t * glitch_a_freq + hash21(g_id_a + vec2(1.9, 6.3)) * 0.65);
	float g_rnd_a = hash21(g_id_a + vec2(g_tick_a * 13.7, g_tick_a * 5.3));
	float g_on_a = step(1.0 - glitch_a_ratio * mirage_distort, g_rnd_a);
	vec2 g_off_a = vec2(
		(hash21(g_id_a + vec2(g_tick_a * 3.1, 19.4)) - 0.5) * glitch_a_offset.x,
		(hash21(g_id_a + vec2(41.2, g_tick_a * 2.7)) - 0.5) * glitch_a_offset.y
	) * g_on_a;

	// 1b. 偏小矩形碎片方块
	vec2 glitch_grid_b = vec2(max(glitch_b_grid.x, 1.0) * aspect, max(glitch_b_grid.y, 1.0));
	vec2 g_id_b = floor(uv * glitch_grid_b);
	float g_tick_b = floor(t * glitch_b_freq + hash21(g_id_b + vec2(11.1, 3.7)) * 0.8);
	float g_rnd_b = hash21(g_id_b + vec2(g_tick_b * 7.9, g_tick_b * 17.3));
	float g_on_b = step(1.0 - glitch_b_ratio * mirage_distort, g_rnd_b);
	vec2 g_off_b = vec2(
		(hash21(g_id_b + vec2(g_tick_b * 5.9, 2.3)) - 0.5) * glitch_b_offset_x,
		0.0
	) * g_on_b;

	float block_glitch_hit = max(g_on_a, g_on_b);
	float glitch_color_seed = g_on_a > 0.5 ? g_rnd_a : g_rnd_b;

	// 1c. 偶发低频细横条数字切片错位
	float strip_id = floor(uv.y * strip_rows);
	float strip_tick = floor(t * strip_freq);
	float strip_rnd = hash11(strip_id + strip_tick * 0.31);
	float strip_gate = step(1.0 - strip_ratio * mirage_distort, strip_rnd);
	float strip_shift = strip_gate * (hash11(strip_id * 4.3 + strip_tick * 1.1) - 0.5)
		* strip_shift_px * mirage_distort * SCREEN_PIXEL_SIZE.x;

	// 1d. 局部静止微量化数字块（与原背景贴合）
	vec2 block_grid = vec2(56.0 * aspect, 56.0);
	vec2 block_id = floor(uv * block_grid);
	float block_rnd = hash21(block_id + vec2(4.7, 13.3));
	float block_active = step(1.0 - (0.08 + 0.28 * pattern_density), block_rnd);
	float block_flicker = 0.60 + 0.40 * sin(t * (1.1 + block_rnd * 2.0) + block_rnd * 27.0);
	vec2 block_center = (block_id + 0.5) / block_grid;

	vec2 dig_uv = uv + g_off_a + g_off_b + vec2(strip_shift, 0.0);
	dig_uv = mix(dig_uv, block_center, block_active * (0.24 * effect_strength + 0.16 * mirage_distort));
	dig_uv = clamp(dig_uv, vec2(0.001), vec2(0.999));

	// 色差分离（故障方块与 6 层略宽）
	float chroma_px = (0.4 + 0.9 * effect_strength + 2.2 * mirage_distort + 3.0 * block_glitch_hit) * blend_mask;
	vec2 chroma_off = vec2(chroma_px * SCREEN_PIXEL_SIZE.x, 0.0);
	vec3 src_dig = vec3(
		texture(screen_tex, clamp(dig_uv + chroma_off, vec2(0.001), vec2(0.999))).r,
		texture(screen_tex, dig_uv).g,
		texture(screen_tex, clamp(dig_uv - chroma_off, vec2(0.001), vec2(0.999))).b
	);

	// 2. 背景像素边缘提取（双尺度 Sobel：清晰线框 + 柔和外晕）
	float e_fine = sobel_edge(dig_uv, SCREEN_PIXEL_SIZE * 1.35);
	float e_wide = sobel_edge(dig_uv, SCREEN_PIXEL_SIZE * 3.0);
	float wire_sharp = smoothstep(0.22, 0.72, e_fine);
	float wire_glow = smoothstep(0.18, 0.88, e_wide);

	// 3. 兼顾暗景可读性与低眩光的赛博靛紫/电蓝/冰蓝调色（抬升原版暗背景暗部，避免糊黑）
	float lum = luma(src_dig);
	float lum_lift = pow(max(lum, 0.0001), 0.78);
	float lum_curved = mix(lum_lift, smoothstep(0.03, 0.96, lum_lift), 0.25 + 0.35 * gloss_boost);

	vec3 c_shadow = vec3(0.09, 0.07, 0.25);
	vec3 c_indigo = vec3(0.22, 0.17, 0.56);
	vec3 c_violet = vec3(0.37, 0.31, 0.76);
	vec3 c_ice    = vec3(0.64, 0.74, 0.88);

	vec3 mapped = mix(c_shadow, c_indigo, smoothstep(0.02, 0.34, lum_curved));
	mapped = mix(mapped, c_violet, smoothstep(0.32, 0.70, lum_curved));
	mapped = mix(mapped, c_ice, smoothstep(0.68, 0.98, lum_curved));

	vec3 tinted_src = pow(max(src_dig, vec3(0.0001)), vec3(0.86)) * vec3(0.84, 0.80, 1.16);
	mapped = mix(mapped, tinted_src, 0.22);
	vec3 col = mix(src_dig, mapped, tint_strength);

	// 4. 6 层低频方块错乱闪烁着色 + 克制的静态双色边缘重影
	if (mirage_distort > 0.01) {
		// 静态微小错位的青/紫红线框重影（不摇晃，带来微妙不真实层叠感）
		vec2 ghost_off_a = vec2(6.0 * SCREEN_PIXEL_SIZE.x, -3.0 * SCREEN_PIXEL_SIZE.y) * mirage_distort;
		vec2 ghost_off_b = vec2(-5.0 * SCREEN_PIXEL_SIZE.x, -2.0 * SCREEN_PIXEL_SIZE.y) * mirage_distort;
		float ge_a = smoothstep(0.24, 0.75, sobel_edge(dig_uv + ghost_off_a, SCREEN_PIXEL_SIZE * 1.4));
		float ge_b = smoothstep(0.24, 0.75, sobel_edge(dig_uv + ghost_off_b, SCREEN_PIXEL_SIZE * 1.4));
		col += vec3(0.30, 0.66, 0.86) * ge_a * 0.22 * mirage_distort;
		col += vec3(0.68, 0.30, 0.78) * ge_b * 0.18 * mirage_distort;

		// 被随机触发的故障方块：轻度青/紫红偏色闪烁 + 清晰细边，不抢眼但一眼可见
		if (block_glitch_hit > 0.5) {
			vec2 gf = g_on_a > 0.5 ? fract(uv * glitch_grid_a) : fract(uv * glitch_grid_b);
			float g_border = max(
				1.0 - smoothstep(0.0, 0.055, min(gf.x, 1.0 - gf.x)),
				1.0 - smoothstep(0.0, 0.075, min(gf.y, 1.0 - gf.y))
			);
			vec3 g_tint = fract(glitch_color_seed * 7.3) > 0.45
				? vec3(0.36, 0.76, 0.92)
				: vec3(0.76, 0.34, 0.88);
			col = mix(col, col * 0.75 + g_tint * 0.28, 0.42);
			col += g_tint * g_border * 0.28;
		}
	}

	// 5. 依附于背景表面与边缘的矩形数字电路纹
	vec2 bf = fract(uv * block_grid);
	vec2 d_bf = max(fwidth(uv * block_grid), vec2(0.004));
	float b_edge_x = 1.0 - smoothstep(0.0, d_bf.x * 1.4 + 0.04, min(bf.x, 1.0 - bf.x));
	float b_edge_y = 1.0 - smoothstep(0.0, d_bf.y * 1.4 + 0.04, min(bf.y, 1.0 - bf.y));
	float block_frame = max(b_edge_x, b_edge_y);

	vec2 fine_grid = uv * vec2(18.0 * aspect, 18.0);
	vec2 ff = abs(fract(fine_grid - 0.5) - 0.5);
	vec2 d_ff = max(fwidth(fine_grid), vec2(0.002));
	float arch_line = max(
		1.0 - smoothstep(0.006, 0.006 + d_ff.x * 1.5, ff.x),
		1.0 - smoothstep(0.006, 0.006 + d_ff.y * 1.5, ff.y)
	);
	float surface_weight = clamp(0.18 + lum * 0.52 + wire_glow * 0.50, 0.0, 1.0);

	vec3 circuit_col = mix(vec3(0.36, 0.44, 0.84), vec3(0.58, 0.74, 0.88), lum);
	col += circuit_col * arch_line * surface_weight * (0.04 + 0.09 * effect_strength);
	col += mix(vec3(0.34, 0.28, 0.78), vec3(0.58, 0.72, 0.88), fract(block_rnd * 5.7))
		* (block_frame * 0.16 + 0.04) * block_active * block_flicker * surface_weight * effect_strength;

	// 6. 原图边缘青白线框（清晰锐利但压住过曝）
	vec3 wire_halo_col = vec3(0.30, 0.36, 0.80);
	vec3 wire_core_col = mix(vec3(0.62, 0.74, 0.88), vec3(0.84, 0.90, 0.96), 0.30 + 0.70 * gloss_boost);
	col += wire_halo_col * wire_glow * (0.08 + 0.15 * effect_strength);
	col += wire_core_col * wire_sharp * (0.18 + 0.30 * effect_strength + 0.18 * gloss_boost);

	// 7. 上升数字化粒子系统（幂次密度曲线：1~4 层明显稀疏，5~6 层逐步丰满）
	float p_density = pow(clamp(pattern_density, 0.0, 1.0), 1.85);

	// 7a. 上升数据光丝
	float stream_cols = 76.0 * aspect * 0.56;
	float sx = uv.x * stream_cols;
	float sid = floor(sx);
	float sr = hash11(sid * 1.73 + 19.0);
	float s_active = step(1.0 - (0.04 + 0.34 * p_density), sr);
	float s_bar = smoothstep(0.15, 0.45, fract(sx)) * (1.0 - smoothstep(0.55, 0.85, fract(sx)));
	float s_speed = 0.14 + sr * 0.28;
	float s_phase = fract(uv.y * (1.6 + sr * 2.4) + t * s_speed + sr * 13.7);
	float s_streak = smoothstep(0.0, 0.045, s_phase) * (1.0 - smoothstep(0.045, 0.34, s_phase));
	float s_flicker = 0.65 + 0.35 * sin(t * (2.5 + sr * 4.5) + sid);
	vec3 s_col = sr > 0.84 ? vec3(0.62, 0.80, 0.90)
		: (sr > 0.65 ? vec3(0.54, 0.42, 0.84) : vec3(0.38, 0.66, 0.86));
	col += s_col * s_active * s_bar * s_streak * s_flicker * (0.09 + 0.16 * effect_strength);

	// 7b. 上升方形数字像素颗粒（远近两层）
	vec2 p1_uv = vec2(uv.x * 46.0 * aspect, uv.y * 46.0 + t * 4.0);
	vec2 p1_id = floor(p1_uv);
	vec2 p1_f = fract(p1_uv);
	float p1_r = hash21(p1_id + vec2(7.1, 23.4));
	float p1_on = step(1.0 - (0.008 + 0.088 * p_density), p1_r);
	float p1_box = step(0.28, p1_f.x) * step(p1_f.x, 0.72) * step(0.22, p1_f.y) * step(p1_f.y, 0.78);
	float p1_twinkle = 0.5 + 0.5 * sin(t * (3.0 + p1_r * 5.0) + p1_r * 40.0);

	vec2 p2_uv = vec2(uv.x * 24.0 * aspect, uv.y * 24.0 + t * 2.3);
	vec2 p2_id = floor(p2_uv);
	vec2 p2_f = fract(p2_uv);
	float p2_r = hash21(p2_id + vec2(51.3, 11.9));
	float p2_on = step(1.0 - (0.005 + 0.052 * p_density), p2_r);
	float p2_box = step(0.32, p2_f.x) * step(p2_f.x, 0.68) * step(0.28, p2_f.y) * step(p2_f.y, 0.72);
	float p2_twinkle = 0.55 + 0.45 * sin(t * (2.2 + p2_r * 4.0) + p2_r * 25.0);

	vec3 mote_col1 = mix(vec3(0.46, 0.72, 0.88), vec3(0.76, 0.84, 0.92), fract(p1_r * 7.3));
	vec3 mote_col2 = mix(vec3(0.56, 0.44, 0.86), vec3(0.64, 0.80, 0.90), fract(p2_r * 4.1));
	col += mote_col1 * p1_on * p1_box * p1_twinkle * (0.20 + 0.24 * effect_strength);
	col += mote_col2 * p2_on * p2_box * p2_twinkle * (0.16 + 0.20 * effect_strength);

	// 7c. 上升小型「0」「1」二进制文本粒子（两层不同尺寸与速度）
	vec2 b1_uv = vec2(uv.x * 38.0 * aspect, uv.y * 38.0 + t * 3.0);
	vec2 b1_id = floor(b1_uv);
	vec2 b1_f = fract(b1_uv);
	float b1_r = hash21(b1_id + vec2(31.7, 83.2));
	float b1_on = step(1.0 - (0.006 + 0.060 * p_density), b1_r);
	float b1_bit = step(0.5, hash21(b1_id + vec2(floor(t * 1.4 + b1_r * 8.0) * 0.37, 2.1)));
	float b1_glyph = b1_on > 0.5 ? binary_glyph(b1_f, b1_bit) : 0.0;
	float b1_twinkle = 0.55 + 0.45 * sin(t * (2.4 + b1_r * 4.2) + b1_r * 33.0);

	vec2 b2_uv = vec2(uv.x * 54.0 * aspect, uv.y * 54.0 + t * 4.6);
	vec2 b2_id = floor(b2_uv);
	vec2 b2_f = fract(b2_uv);
	float b2_r = hash21(b2_id + vec2(67.4, 19.8));
	float b2_on = step(1.0 - (0.005 + 0.050 * p_density), b2_r);
	float b2_bit = step(0.5, hash21(b2_id + vec2(floor(t * 1.8 + b2_r * 11.0) * 0.29, 5.7)));
	float b2_glyph = b2_on > 0.5 ? binary_glyph(b2_f, b2_bit) : 0.0;
	float b2_twinkle = 0.50 + 0.50 * sin(t * (3.1 + b2_r * 4.5) + b2_r * 19.0);

	vec3 bin_col1 = mix(vec3(0.48, 0.76, 0.90), vec3(0.78, 0.86, 0.92), fract(b1_r * 5.9));
	vec3 bin_col2 = mix(vec3(0.62, 0.48, 0.88), vec3(0.58, 0.80, 0.90), fract(b2_r * 3.7));
	col += bin_col1 * b1_glyph * b1_twinkle * (0.24 + 0.26 * effect_strength);
	col += bin_col2 * b2_glyph * b2_twinkle * (0.18 + 0.22 * effect_strength);

	// 细微全息扫描线
	float scan_line = 0.5 + 0.5 * sin((uv.y / max(SCREEN_PIXEL_SIZE.y, 1e-5)) * 1.1 + t * 2.8);
	col *= 1.0 - (0.03 + 0.045 * effect_strength) * scan_line;

	// 8. 5→6 克制的清透玻璃光泽（暗部沉稳，高光与边缘显丝绸感微泽）
	if (gloss_boost > 0.001) {
		float diag = fract(uv.x * 0.55 - uv.y * 0.42 - t * 0.15);
		float sheen = exp(-pow((diag - 0.5) * 9.5, 2.0));
		float spec_mask = clamp(0.20 + lum_curved * 0.50 + wire_sharp * 0.65, 0.0, 1.0);
		vec3 glass_col = mix(vec3(0.48, 0.72, 0.90), vec3(0.76, 0.58, 0.90), 0.5 + 0.5 * sin(uv.x * 4.5 + t * 1.2));
		col += glass_col * sheen * spec_mask * 0.15 * gloss_boost;
		float lacquer = smoothstep(0.45, 0.92, lum_curved) * (0.07 + 0.10 * block_frame);
		col += vec3(0.62, 0.78, 0.90) * lacquer * gloss_boost;
	}

	// 9. 背景整体亮度调节 + 高光软压缩（拐点 0.58），暗部清晰可读且高光不刺眼
	col *= bg_brightness * mix(1.0, 0.94, smoothstep(0.42, 1.0, effect_strength));
	vec3 excess = max(col - vec3(0.58), vec3(0.0));
	col = col / (vec3(1.0) + excess * 1.25);

	// 圆形扩散前沿青白扫掠光环
	vec3 wave_col = mix(vec3(0.42, 0.76, 0.92), vec3(0.84, 0.92, 0.96), smoothstep(0.3, 1.0, wave_band));
	vec3 out_col = mix(src, col, blend_mask);
	out_col += wave_col * wave_band * 0.68 * fade_alpha;

	COLOR = vec4(clamp(out_col, 0.0, 1.0), 1.0);
}
