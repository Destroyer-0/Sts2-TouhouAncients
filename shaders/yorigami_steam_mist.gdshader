shader_type canvas_item;
render_mode blend_mix, unshaded;

// 依神温泉背景 Visual6（steammist.png）专用氤氲蒸汽着色器：
// 将原贴图硬边剪影柔化为层次分明、缓慢升腾与漂移的温泉水汽，同时保留水面与泡汤剪影的清晰度。

uniform float steam_opacity : hint_range(0.0, 1.0) = 0.62;
uniform float tile_repeat_x : hint_range(1.0, 4.0) = 2.0;
uniform float pixel_size : hint_range(0.0, 4.0, 0.25) = 1.0;
uniform float edge_blur : hint_range(0.0, 24.0) = 1.5;
uniform float edge_sharpness : hint_range(0.0, 1.0) = 0.65;
uniform float alpha_steps : hint_range(0.0, 16.0, 1.0) = 4.0;
uniform float rise_speed : hint_range(0.0, 1.0) = 0.08;
uniform float drift_speed : hint_range(-0.5, 0.5) = 0.035;
uniform float warp_strength : hint_range(0.0, 0.12) = 0.036;
uniform float noise_scale : hint_range(1.0, 12.0) = 3.6;
uniform float wisp_contrast : hint_range(0.0, 1.0) = 0.78;
uniform float top_fade_end : hint_range(0.0, 1.0) = 0.34;
uniform float top_fade_start : hint_range(0.0, 1.0) = 0.72;
uniform float secondary_layer_mix : hint_range(0.0, 1.0) = 0.45;
uniform float bottom_density : hint_range(0.0, 0.6) = 0.24;
uniform vec4 steam_color_bottom : source_color = vec4(0.95, 0.97, 1.0, 1.0);
uniform vec4 steam_color_top : source_color = vec4(1.0, 0.96, 0.94, 1.0);

varying vec4 v_modulate;

void vertex() {
	// 在顶点阶段保留节点 modulate，避免 fragment 初始 COLOR 被原贴图透明区清零
	v_modulate = COLOR;
}

float hash(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

float value_noise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	float a = hash(i);
	float b = hash(i + vec2(1.0, 0.0));
	float c = hash(i + vec2(0.0, 1.0));
	float d = hash(i + vec2(1.0, 1.0));
	return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
	float v = 0.0;
	float a = 0.5;
	mat2 rot = mat2(vec2(0.8, -0.6), vec2(0.6, 0.8));
	for (int i = 0; i < 4; i++) {
		v += a * value_noise(p);
		p = rot * p * 2.02 + vec2(2.7, 4.3);
		a *= 0.5;
	}
	return v;
}

// 镜像坐标用于次层横移，规避 steammist.png 左右不无缝衔接的问题
float mirror_x(float x) {
	return 1.0 - abs(fract(x * 0.5) * 2.0 - 1.0);
}

float sample_mist_raw(sampler2D tex, vec2 uv, bool use_mirror) {
	float sx = use_mirror ? mirror_x(uv.x) : clamp(uv.x, 0.0, 1.0);
	float sy = clamp(uv.y, 0.0, 1.0);
	vec4 c = texture(tex, vec2(sx, sy));
	// 原贴图 alpha 为 0/1 硬边，rgb 携带自上而下的浓度渐变
	return c.a * c.r;
}

float sample_mist_soft(sampler2D tex, vec2 uv, vec2 radius, bool use_mirror) {
	if (radius.x <= 0.00001 && radius.y <= 0.00001) {
		return sample_mist_raw(tex, uv, use_mirror);
	}

	float acc = sample_mist_raw(tex, uv, use_mirror) * 0.20;

	// 内圈 6 点 + 外圈 10 点近似高斯羽化，消除原贴图硬锯齿边
	vec2 inner_r = radius * 0.48;
	for (int i = 0; i < 6; i++) {
		float ang = float(i) * 1.04719755;
		vec2 ofs = vec2(cos(ang), sin(ang)) * inner_r;
		acc += sample_mist_raw(tex, uv + ofs, use_mirror) * 0.07;
	}
	for (int i = 0; i < 10; i++) {
		float ang = float(i) * 0.62831853 + 0.31415927;
		vec2 ofs = vec2(cos(ang), sin(ang)) * radius;
		acc += sample_mist_raw(tex, uv + ofs, use_mirror) * 0.038;
	}
	return acc;
}

void fragment() {
	vec2 uv = UV;
	if (pixel_size > 0.0) {
		// 将采样与噪声统一吸附到与背景美术一致的像素栅格（1.0 = 1:1 对齐礁石像素）
		vec2 pixel_grid = vec2(tile_repeat_x / max(TEXTURE_PIXEL_SIZE.x, 1e-6), 1.0 / max(TEXTURE_PIXEL_SIZE.y, 1e-6)) / pixel_size;
		uv = (floor(uv * pixel_grid) + 0.5) / pixel_grid;
	}
	float base_aspect = TEXTURE_PIXEL_SIZE.y / max(TEXTURE_PIXEL_SIZE.x, 1e-6);
	vec2 p = vec2(uv.x * base_aspect * tile_repeat_x, uv.y) * noise_scale;

	// 双层域扭曲噪声：+TIME 沿 UV.y 向上升腾，并附带缓慢侧风漂移
	vec2 flow_a = vec2(-TIME * drift_speed, TIME * rise_speed);
	vec2 flow_b = vec2(TIME * drift_speed * 0.65, TIME * rise_speed * 1.55);
	float n_large = fbm(p + flow_a);
	float n_detail = fbm(p * 1.85 + vec2(n_large * 1.4, n_large * 1.1) + flow_b + vec2(3.1, -1.7));
	float n_cloud = n_large * 0.58 + n_detail * 0.42;

	// 越靠近上部雾梢摆动与卷曲越明显，底部稳贴水面
	float upper_factor = smoothstep(1.0, 0.42, uv.y);
	float sway = sin(TIME * 0.28 + uv.y * 2.6) * 0.008 * upper_factor;
	vec2 warp = vec2(
		(n_large - 0.5) * warp_strength + sway,
		(n_detail - 0.5) * warp_strength * 1.35
	) * (0.45 + 0.95 * upper_factor);

	// 在整宽连续平铺坐标上做镜像采样，中线处左右对称衔接且羽化跨缝连续
	vec2 uv_tiled = vec2(uv.x * tile_repeat_x, uv.y);
	vec2 blur_uv = TEXTURE_PIXEL_SIZE * edge_blur;
	float primary = sample_mist_soft(TEXTURE, uv_tiled + warp, blur_uv, true);

	// 次层镜像雾气慢速错位横移，拉出前后水汽层次
	vec2 uv_sec = vec2(
		uv_tiled.x * 0.92 + 0.37 - TIME * drift_speed * 0.16,
		uv.y + 0.04
	) + warp * 1.25;
	float secondary = sample_mist_soft(TEXTURE, uv_sec, blur_uv * 1.35, true);

	float shape = clamp(
		primary * (1.0 - secondary_layer_mix * 0.30) + secondary * secondary_layer_mix * 0.58,
		0.0,
		1.0
	);

	// 用噪声侵蚀顶部云缘，并按 edge_sharpness 控制像素云团轮廓清晰度
	float edge_half = mix(0.28, 0.05, edge_sharpness);
	float edge_center = mix(0.32, 0.36, edge_sharpness);
	float soft_shape = smoothstep(
		edge_center - edge_half,
		edge_center + edge_half,
		shape + (n_cloud - 0.5) * 0.28 * upper_factor
	);

	// 拉开雾团疏密层次，避免在中景水面与泡汤剪影前铺成一片死白
	float half_span = (1.0 - wisp_contrast * 0.68) * 0.5;
	float wisp = smoothstep(0.5 - half_span, 0.5 + half_span, n_cloud);

	float fade_lo = min(top_fade_end, top_fade_start - 0.01);
	float v_fade = smoothstep(fade_lo, top_fade_start, uv.y);
	float bottom_boost = smoothstep(0.76, 0.99, uv.y) * bottom_density * (0.55 + 0.45 * n_large);
	float breathe = 0.94 + 0.06 * sin(TIME * 0.65 + uv_tiled.x * 3.14159);

	float density = soft_shape * (0.08 + 0.94 * wisp) * v_fade;
	density = clamp((density + soft_shape * bottom_boost) * breathe, 0.0, 1.0);

	// 透明度色阶量化，营造像素画多层半透明云块的阶梯质感
	if (alpha_steps >= 2.0) {
		density = floor(density * alpha_steps) / alpha_steps;
	}

	float col_t = smoothstep(0.88, 0.45, uv.y);
	vec3 steam_rgb = mix(steam_color_bottom.rgb, steam_color_top.rgb, col_t);
	float out_alpha = clamp(density * steam_opacity, 0.0, 1.0);

	COLOR = vec4(steam_rgb, out_alpha) * v_modulate;
}
