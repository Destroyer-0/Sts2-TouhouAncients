shader_type canvas_item;
render_mode blend_mix, unshaded;

// 纯狐宇宙背景流动光泽着色器：天穹星云流光 + 星光微芒闪烁 + 星球外缘辉光 + 海面微波倒影 + 二阶段狂气紫红/粉过渡。

uniform float overall_intensity : hint_range(0.0, 2.0) = 1.0;

// 构图分区基准（按 junko.png 850x451 实测 UV）
uniform float horizon_y : hint_range(0.0, 1.0) = 0.692;
uniform vec2 planet_center = vec2(0.500, 0.426);
uniform float planet_radius : hint_range(0.05, 0.4) = 0.151;

// 天穹流动星光
uniform float sheen_strength : hint_range(0.0, 1.2) = 0.38;
uniform float flow_speed : hint_range(0.0, 1.0) = 0.24;
uniform float nebula_scale : hint_range(1.0, 8.0) = 2.8;
uniform vec4 sheen_color_cyan : source_color = vec4(0.45, 0.80, 1.0, 1.0);
uniform vec4 sheen_color_violet : source_color = vec4(0.86, 0.48, 1.0, 1.0);
uniform vec4 sheen_color_pearl : source_color = vec4(0.96, 0.94, 1.0, 1.0);

// 星点闪烁与星球外缘光晕
uniform float star_twinkle_strength : hint_range(0.0, 1.5) = 0.65;
uniform float twinkle_speed : hint_range(0.2, 6.0) = 2.4;
uniform float planet_glow_strength : hint_range(0.0, 1.2) = 0.36;

// 下方海面波纹与倒影碎光
uniform float water_ripple_strength : hint_range(0.0, 0.02) = 0.0055;
uniform float water_ripple_speed : hint_range(0.0, 5.0) = 1.6;
uniform float water_glint_strength : hint_range(0.0, 1.2) = 0.55;

// 二阶段狂气紫红/粉色基调（0=一阶段原色，1=二阶段狂气）
uniform float phase_two_mix : hint_range(0.0, 1.0) = 0.0;
uniform float phase_two_color_strength : hint_range(0.0, 1.0) = 0.82;
uniform vec4 phase_two_shadow_tint : source_color = vec4(0.28, 0.03, 0.22, 1.0);
uniform vec4 phase_two_mid_tint : source_color = vec4(0.96, 0.22, 0.66, 1.0);
uniform vec4 phase_two_high_tint : source_color = vec4(1.0, 0.72, 0.90, 1.0);
uniform vec4 phase_two_sheen_a : source_color = vec4(1.0, 0.20, 0.62, 1.0);
uniform vec4 phase_two_sheen_b : source_color = vec4(0.84, 0.14, 1.0, 1.0);
uniform float phase_two_distort_strength : hint_range(0.0, 0.015) = 0.0022;

// 静海狂化（随本机玩家绀珠悯悼层数下降 0→1 渐强，仅作用于海平线下方）
uniform float sea_madness : hint_range(0.0, 1.0) = 0.0;
uniform float sea_wave_phase = 0.0;
uniform float use_external_sea_phase = 0.0;
uniform vec4 sea_mad_dark_tint : source_color = vec4(0.32, 0.02, 0.20, 1.0);
uniform vec4 sea_mad_mid_tint : source_color = vec4(0.86, 0.08, 0.42, 1.0);
uniform vec4 sea_mad_glint_tint : source_color = vec4(1.0, 0.30, 0.62, 1.0);
uniform float sea_mad_color_strength : hint_range(0.0, 1.0) = 0.85;
uniform float sea_mad_ripple_boost : hint_range(0.0, 2.0) = 0.95;
uniform float sea_mad_freq_boost : hint_range(0.0, 1.5) = 0.65;

varying vec4 v_modulate;

void vertex() {
	// 透传节点 modulate，兼容 TouhouAncientBackground.FadeTo
	v_modulate = COLOR;
}

float hash21(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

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

float fbm(vec2 p) {
	float v = 0.0;
	float a = 0.5;
	mat2 rot = mat2(vec2(0.8, -0.6), vec2(0.6, 0.8));
	for (int i = 0; i < 4; i++) {
		v += a * value_noise(p);
		p = rot * p * 2.03 + vec2(3.1, 1.7);
		a *= 0.5;
	}
	return v;
}

float luma(vec3 c) {
	return dot(c, vec3(0.2126, 0.7152, 0.0722));
}

// 采样天穹丝绸流光场（双层域扭曲 + 斜向星光扫掠带）
void eval_cosmic_sheen(vec2 p_uv, float aspect, float t_flow, vec3 col_a, vec3 col_b, vec3 col_pearl, out float sheen_val, out vec3 sheen_col) {
	vec2 p = vec2(p_uv.x * aspect, p_uv.y) * nebula_scale;
	float n_a = fbm(p + vec2(-t_flow * 0.55, t_flow * 0.22));
	float n_b = fbm(p * 1.60 + vec2(n_a * 1.45, -n_a * 1.15) + vec2(t_flow * 0.38, -t_flow * 0.28));
	float warp = n_a * 0.55 + n_b * 0.45;

	// 顺着原画星云左下→右上的斜向构图流淌
	float phase_a = p_uv.x * 1.20 - p_uv.y * 0.85 - t_flow * 0.72 + warp * 1.35;
	float phase_b = p_uv.x * 0.75 + p_uv.y * 1.05 - t_flow * 0.46 - n_b * 1.15;
	float band_a = smoothstep(0.20, 0.96, 0.5 + 0.5 * sin(phase_a * 6.28318));
	float band_b = smoothstep(0.32, 0.98, 0.5 + 0.5 * sin(phase_b * 6.28318));

	sheen_val = clamp(band_a * 0.78 + band_b * 0.42, 0.0, 1.0) * (0.62 + 0.38 * warp);

	vec3 base_tint = mix(col_a, col_b, smoothstep(0.25, 0.75, n_b));
	sheen_col = mix(base_tint, col_pearl, smoothstep(0.55, 0.95, band_a) * 0.50);
}

// 随流光漂移的细碎星芒层（增强远观时的“星光流动感”）
float eval_flowing_sparkles(vec2 p_uv, float aspect, float t_flow, float t_twinkle) {
	vec2 drift_uv = vec2(p_uv.x * aspect, p_uv.y) + vec2(-t_flow * 0.14, t_flow * 0.05);
	vec2 grid = drift_uv * 22.0;
	vec2 cell = floor(grid);
	vec2 f = fract(grid) - 0.5;

	float seed = hash21(cell + vec2(17.3, 41.9));
	if (seed < 0.72) {
		return 0.0;
	}
	vec2 jitter = vec2(hash21(cell + vec2(3.1, 1.9)), hash21(cell + vec2(9.7, 5.3))) - vec2(0.5);
	vec2 d = f - jitter * 0.55;
	float dist = length(d);

	// 柔圆星核 + 细微十字星芒
	float core = exp(-dist * dist * 55.0);
	float cross_h = exp(-abs(d.y) * 28.0 - abs(d.x) * 7.0);
	float cross_v = exp(-abs(d.x) * 28.0 - abs(d.y) * 7.0);
	float shape = core + (cross_h + cross_v) * 0.28;

	float pulse = 0.5 + 0.5 * sin(t_twinkle * (0.8 + seed * 1.4) + seed * 62.8318);
	return shape * pow(max(pulse, 0.0001), 2.4);
}

void fragment() {
	vec2 uv = UV;
	float aspect = TEXTURE_PIXEL_SIZE.y / max(TEXTURE_PIXEL_SIZE.x, 1e-6);
	float t_flow = TIME * flow_speed;
	float p2 = clamp(phase_two_mix, 0.0, 1.0);

	float sky_mask = 1.0 - smoothstep(horizon_y - 0.012, horizon_y + 0.008, uv.y);
	float water_mask = smoothstep(horizon_y - 0.004, horizon_y + 0.012, uv.y);

	// 星球圆盘与外扩环缘遮罩（外扩至暗空处，避免被原图近白边缘吞掉）
	vec2 pd = (uv - planet_center) * vec2(aspect, 1.0);
	float p_dist = length(pd);
	float planet_interior = 1.0 - smoothstep(planet_radius - 0.016, planet_radius + 0.006, p_dist);
	float rim_d = (p_dist - planet_radius * 1.05) / 0.062;
	float planet_rim = exp(-(rim_d * rim_d)) * (1.0 - planet_interior * 0.65) * sky_mask;

	// 海面横向水波：近大远小，海平线处归零并限幅防天空渗色；随 sea_madness 加密并由外部积分相位加速
	float sm = clamp(sea_madness, 0.0, 1.0);
	float depth = clamp((uv.y - horizon_y) / max(1.0 - horizon_y, 0.001), 0.0, 1.0);
	float sea_t = use_external_sea_phase > 0.5 ? sea_wave_phase : TIME;
	float t_water = sea_t * water_ripple_speed;
	float freq_mul = 1.0 + sm * sea_mad_freq_boost;
	float wave_n = value_noise(vec2(uv.x * 8.0 * freq_mul, depth * 11.0 * freq_mul - t_water * 0.30));
	float wave_y = uv.y * mix(84.0, 26.0, depth) * freq_mul;
	float w1 = sin(wave_y - t_water * 2.1 + uv.x * 12.0 + wave_n * 3.6);
	float w2 = sin(wave_y * 1.60 + t_water * 1.4 - uv.x * 8.0);
	float w3 = sin(wave_y * 2.35 - t_water * 3.3 - uv.x * 18.0 + wave_n * 2.5);
	float ripple_amp = (1.0 + sm * sea_mad_ripple_boost);
	float ripple_env = (0.14 + 0.86 * depth) * water_mask * ripple_amp * overall_intensity;

	vec2 sample_uv = uv;
	sample_uv.x += (w1 * 0.65 + w2 * 0.35 + w3 * 0.30 * sm) * water_ripple_strength * ripple_env;
	sample_uv.y += (w2 + w3 * 0.35 * sm) * water_ripple_strength * 0.20 * depth * water_mask * ripple_amp * overall_intensity;

	// 二阶段轻微空间扰动（振幅随 phase_two_mix 渐入，不改动时间相位防过渡跳变）
	if (p2 > 0.001 && phase_two_distort_strength > 0.00001) {
		float dt = TIME * 1.15;
		vec2 dp = vec2(uv.x * aspect, uv.y) * 4.2;
		float dn1 = value_noise(dp + vec2(dt * 0.45, -dt * 0.32)) - 0.5;
		float dn2 = value_noise(dp * 1.9 + vec2(-dt * 0.38, dt * 0.52) + vec2(4.7, 2.3)) - 0.5;
		float distort_env = p2 * phase_two_distort_strength * (1.0 - planet_interior * 0.65);
		sample_uv += vec2(dn1, dn2 * 0.75) * distort_env;
	}

	sample_uv.x = clamp(sample_uv.x, 0.001, 0.999);
	sample_uv.y = uv.y >= horizon_y
		? clamp(sample_uv.y, horizon_y + 0.001, 0.999)
		: clamp(sample_uv.y, 0.001, 0.999);

	vec4 base_tex = texture(TEXTURE, sample_uv);
	vec3 col = base_tex.rgb;
	float lum = luma(col);

	// 二阶段保明度紫红/粉色重映射（保留星云与地球层次，同时压深海面衬托血红倒影）
	if (p2 > 0.001) {
		float lum_c = smoothstep(0.02, 0.98, lum);
		vec3 mad_grade = mix(phase_two_shadow_tint.rgb, phase_two_mid_tint.rgb, smoothstep(0.04, 0.52, lum_c));
		mad_grade = mix(mad_grade, phase_two_high_tint.rgb, smoothstep(0.50, 0.96, lum_c));
		// 混入少量保细节紫粉偏色，避免地球陆地/云团失真
		vec3 detail_tinted = col * vec3(1.16, 0.52, 0.92);
		vec3 mad_col = mix(mad_grade, detail_tinted, 0.24 + planet_interior * 0.26);
		// 海面略微转向深酒红紫，增强血红倒影对比度
		mad_col *= mix(vec3(1.0), vec3(0.90, 0.52, 0.72), water_mask * 0.50);
		col = mix(col, mad_col, p2 * phase_two_color_strength);
	}

	// 静海紫红加深（随绀珠悯悼层数下降增强，仅作用于海平线下方）
	if (sm > 0.001 && water_mask > 0.001) {
		float w_lum = luma(col);
		vec3 sea_grade = mix(sea_mad_dark_tint.rgb, sea_mad_mid_tint.rgb, smoothstep(0.05, 0.54, w_lum));
		sea_grade = mix(sea_grade, sea_mad_glint_tint.rgb, smoothstep(0.54, 0.95, w_lum));
		// 越往深水处紫红压迫感越浓，波峰略带猩紫闪烁
		float sea_depth_bias = 0.68 + 0.32 * depth;
		col = mix(col, sea_grade, water_mask * sm * sea_mad_color_strength * sea_depth_bias);
	}

	// 二阶段流光色板平滑切至狂气品红/妖紫
	vec3 active_col_a = mix(sheen_color_cyan.rgb, phase_two_sheen_a.rgb, p2);
	vec3 active_col_b = mix(sheen_color_violet.rgb, phase_two_sheen_b.rgb, p2);
	vec3 active_pearl = mix(sheen_color_pearl.rgb, phase_two_high_tint.rgb, p2 * 0.80);
	float mad_pulse = 1.0 + p2 * (0.18 + 0.10 * sin(TIME * 2.2));

	// 1. 天穹流动星光光泽（暗空微吃光、星云脊线明显提亮，保护地球纹理）
	float sky_sheen_val = 0.0;
	vec3 sky_sheen_col = vec3(0.0);
	eval_cosmic_sheen(uv, aspect, t_flow, active_col_a, active_col_b, active_pearl, sky_sheen_val, sky_sheen_col);

	float nebula_affinity = mix(0.32, 1.0, smoothstep(0.10, 0.65, lum));
	float planet_protect = 1.0 - planet_interior * 0.78;
	col += sky_sheen_col * sky_sheen_val * nebula_affinity * planet_protect * sky_mask * sheen_strength * mad_pulse * overall_intensity;

	// 2. 原图星点闪烁 + 随星云流光浮现的细碎星芒
	if (sky_mask > 0.01 && star_twinkle_strength > 0.001) {
		vec2 px = TEXTURE_PIXEL_SIZE * 2.0;
		float avg_lum = 0.25 * (
			luma(texture(TEXTURE, clamp(uv + vec2(px.x, 0.0), vec2(0.001), vec2(0.999))).rgb) +
			luma(texture(TEXTURE, clamp(uv - vec2(px.x, 0.0), vec2(0.001), vec2(0.999))).rgb) +
			luma(texture(TEXTURE, clamp(uv + vec2(0.0, px.y), vec2(0.001), vec2(0.999))).rgb) +
			luma(texture(TEXTURE, clamp(uv - vec2(0.0, px.y), vec2(0.001), vec2(0.999))).rgb)
		);
		float star_peak = smoothstep(0.05, 0.24, lum - avg_lum) * smoothstep(0.34, 0.80, lum);
		float star_seed = hash21(floor(uv * vec2(160.0, 86.0)));
		float twinkle = 0.5 + 0.5 * sin(TIME * twinkle_speed * (0.7 + star_seed * 1.1) + star_seed * 62.8318);
		twinkle = pow(max(twinkle, 0.0001), 1.8) * (0.60 + 0.65 * sky_sheen_val);
		vec3 star_col = mix(active_pearl, active_col_a, star_seed * 0.45);

		float flow_spark = eval_flowing_sparkles(uv, aspect, t_flow, TIME * twinkle_speed)
			* (0.35 + 0.65 * sky_sheen_val);
		float sky_no_planet = sky_mask * (1.0 - planet_interior);
		col += star_col * (star_peak * twinkle + flow_spark * 0.72)
			* sky_no_planet * star_twinkle_strength * overall_intensity;
	}

	// 3. 星球环缘流转光晕（外扩淡青/珠光，二阶段切为妖异粉紫呼吸晕）
	if (planet_rim > 0.001 && planet_glow_strength > 0.001) {
		float ang = atan(pd.y, pd.x);
		float orbit = 0.42 + 0.58 * (0.5 + 0.5 * sin(ang * 2.0 - TIME * 0.75 + sky_sheen_val * 2.2));
		float upper_left_bias = 0.74 + 0.26 * cos(ang + 2.25);
		float breathe = 0.82 + 0.18 * sin(TIME * 1.1);
		vec3 rim_col = mix(active_col_a, active_pearl, 0.40 + 0.40 * orbit);
		col += rim_col * planet_rim * orbit * upper_left_bias * breathe * planet_glow_strength * mad_pulse * overall_intensity;
	}

	// 4. 海面星光波纹倒影（镜像联动天穹流光 + 中心倒影光柱波峰碎闪）
	if (water_mask > 0.001 && water_glint_strength > 0.001) {
		vec2 refl_uv = vec2(sample_uv.x, clamp(2.0 * horizon_y - sample_uv.y, 0.0, 1.0));
		float refl_sheen = 0.0;
		vec3 refl_col = vec3(0.0);
		eval_cosmic_sheen(refl_uv, aspect, t_flow, active_col_a, active_col_b, active_pearl, refl_sheen, refl_col);

		float crest = smoothstep(0.22, 0.96, 0.5 + 0.5 * w1);
		float pillar_d = (uv.x - 0.50) * 3.8;
		float center_pillar = exp(-(pillar_d * pillar_d));
		float water_luma_mask = mix(0.28, 1.0, smoothstep(0.14, 0.65, lum));
		float glint = crest * (0.30 + 0.70 * center_pillar) * (0.45 + 0.55 * refl_sheen);
		vec3 glint_base = mix(refl_col, active_pearl, center_pillar * 0.50);
		glint_base = mix(glint_base, sea_mad_glint_tint.rgb, sm * 0.72);
		col += glint_base
			* water_luma_mask * glint * water_mask * water_glint_strength * (1.0 + sm * 0.35) * overall_intensity;
	}

	// 海平线柔和星辉薄雾
	float hor_d = (uv.y - horizon_y) / 0.022;
	float horizon_band = exp(-(hor_d * hor_d));
	col += mix(active_col_b, active_pearl, 0.55)
		* horizon_band * (0.40 + 0.60 * sky_sheen_val) * 0.12 * mad_pulse * overall_intensity;

	// 柔和高光压缩，避免地球与亮星云过曝
	vec3 excess = max(col - vec3(0.90), vec3(0.0));
	col = col / (vec3(1.0) + excess * 0.85);

	COLOR = vec4(clamp(col, 0.0, 1.0), base_tex.a) * v_modulate;
}
