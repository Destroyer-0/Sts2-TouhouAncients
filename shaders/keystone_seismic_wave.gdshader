shader_type canvas_item;
render_mode blend_mix;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_linear;
uniform sampler2D noise_streak_tex : repeat_enable, filter_linear;
uniform sampler2D noise_cloud_tex : repeat_enable, filter_linear;

uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform float distortion_strength = 0.015;
uniform float wave_intensity = 1.0;

// 单道非对称地震波：前缘陡峭、尾迹稍宽
vec2 seismic_ring(float r_noisy, float front_r, float front_width, float trail_width) {
	float diff = r_noisy - front_r;
	float body = diff >= 0.0
		? exp(-pow(diff / front_width, 2.0))
		: exp(-pow(-diff / trail_width, 1.55));
	float crest = exp(-pow(diff / (front_width * 0.72), 2.0));
	return vec2(body, crest);
}

void fragment() {
	// 矩形本身已按透视压扁，单位圆即贴地椭圆
	vec2 p = UV * 2.0 - 1.0;
	p.y *= (p.y < 0.0) ? 1.15 : 0.92;
	float r = length(p);

	float outer_fade = 1.0 - smoothstep(0.76, 0.98, r);
	if (outer_fade <= 0.001 || progress <= 0.001 || progress >= 0.999) {
		COLOR = vec4(0.0);
	} else {
		vec2 dir = (r > 0.0001) ? (p / r) : vec2(0.0, 1.0);

		// 极坐标整数周期采样原版无缝手绘噪波，避免 ±π 接缝并保留原版拉丝/烟块笔触
		float angle_u = atan(p.y, p.x) / 6.2831853 + 0.5;
		float n_streak = texture(noise_streak_tex, vec2(r * 2.2 - progress * 1.45, angle_u * 4.0)).r;
		float n_cloud = texture(noise_cloud_tex, vec2(angle_u * 6.0, r * 2.6 - progress * 0.9)).r;
		float r_noisy = r + (n_streak - 0.5) * 0.058 + (n_cloud - 0.5) * 0.032;

		// 主震波
		float ease1 = 1.0 - pow(1.0 - progress, 2.35);
		float r1 = mix(0.03, 0.94, ease1);
		float fade1 = smoothstep(0.0, 0.05, progress) * (1.0 - smoothstep(0.66, 1.0, progress));
		vec2 w1 = seismic_ring(r_noisy, r1, 0.028, 0.12) * fade1;

		// 次级余震波
		float p2 = clamp((progress - 0.10) / 0.86, 0.0, 1.0);
		float r2 = mix(0.02, 0.80, 1.0 - pow(1.0 - p2, 2.15));
		float fade2 = smoothstep(0.0, 0.08, p2) * (1.0 - smoothstep(0.60, 1.0, p2));
		vec2 w2 = seismic_ring(r_noisy, r2, 0.021, 0.088) * fade2 * 0.82;

		// 第三道尾波
		float p3 = clamp((progress - 0.22) / 0.78, 0.0, 1.0);
		float r3 = mix(0.02, 0.64, 1.0 - pow(1.0 - p3, 2.0));
		float fade3 = smoothstep(0.0, 0.10, p3) * (1.0 - smoothstep(0.55, 1.0, p3));
		vec2 w3 = seismic_ring(r_noisy, r3, 0.017, 0.068) * fade3 * 0.58;

		float wave_body = clamp(w1.x + w2.x + w3.x, 0.0, 1.0);
		float wave_crest = clamp(w1.y + w2.y * 0.85 + w3.y * 0.65, 0.0, 1.0);

		// 原版风格窄阈值硬边溶解：随进度抬高阈值，让烟尘按手绘块面碎裂消散
		float brush_val = n_streak * 0.55 + n_cloud * 0.45;
		float erosion = mix(0.14, 0.78, smoothstep(0.28, 1.0, progress));
		float eroded_body = smoothstep(erosion, erosion + 0.12, wave_body * (0.55 + 0.85 * brush_val));
		float eroded_crest = smoothstep(erosion * 0.8, erosion * 0.8 + 0.10, wave_crest * (0.65 + 0.65 * n_streak));

		// 地面像素径向震颤折射
		float dist_mask = (w1.y + w2.y * 0.65 + w3.y * 0.35) * outer_fade;
		vec2 screen_offset = vec2(dir.x * 0.55, dir.y * 1.25 - 0.35) * distortion_strength * dist_mask;
		vec4 bg = textureLod(screen_texture, SCREEN_UV + screen_offset, 0.0);

		// 原版三段厚涂色阶：暗褐硬底边 -> 暖沙岩主体 -> 亮米白波脊
		vec3 shadow_col = vec3(0.36, 0.27, 0.18);
		vec3 mid_col = vec3(0.86, 0.72, 0.48);
		vec3 crest_col = vec3(1.0, 0.96, 0.84);
		float tone = clamp(eroded_body * 0.55 + eroded_crest * 0.65, 0.0, 1.0);
		vec3 wave_col = mix(shadow_col, mid_col, smoothstep(0.18, 0.42, tone));
		wave_col = mix(wave_col, crest_col, smoothstep(0.62, 0.84, tone));

		float visible_wave = clamp(max(eroded_body * 0.78, eroded_crest * 0.92) * wave_intensity, 0.0, 0.92) * outer_fade;
		float shadow_amt = clamp((wave_body - eroded_crest * 0.8) * n_cloud, 0.0, 1.0) * 0.38 * outer_fade;

		vec3 ground_with_trough = mix(bg.rgb, bg.rgb * vec3(0.54, 0.46, 0.36), shadow_amt);
		vec3 final_rgb = mix(ground_with_trough, wave_col, visible_wave);
		float effect_alpha = clamp(max(max(visible_wave, shadow_amt), dist_mask * 3.5), 0.0, 1.0) * outer_fade;

		COLOR = vec4(final_rgb, effect_alpha);
	}
}
