shader_type canvas_item;
render_mode blend_mix, unshaded;

// 纯狐海面角色倒影着色器：海平线下方采样离屏角色缓冲，按左右脚底轴镜像并叠加水波、染色、淡出与二阶段血红扰动。

// 透明度与淡出参数
uniform float reflection_opacity : hint_range(0.0, 1.0) = 0.42;
uniform float fade_start : hint_range(0.0, 1.0) = 0.02;
uniform float fade_end : hint_range(0.05, 1.0) = 0.85;
uniform float fade_power : hint_range(0.3, 3.0) = 1.25;
uniform float edge_softness : hint_range(0.0, 0.08) = 0.015;

// 构图与镜像轴微调
uniform float horizon_y : hint_range(0.0, 1.0) = 0.692;
uniform float vertical_scale : hint_range(0.3, 1.5) = 0.78;
uniform float player_axis_offset : hint_range(-0.2, 0.2) = 0.0;
uniform float enemy_axis_offset : hint_range(-0.2, 0.2) = 0.0;

// 水波与海水染色
uniform float ripple_strength : hint_range(0.0, 0.03) = 0.0075;
uniform float ripple_speed : hint_range(0.0, 5.0) = 1.6;
uniform float ripple_frequency : hint_range(10.0, 140.0) = 54.0;
uniform vec4 reflection_tint : source_color = vec4(0.76, 0.72, 1.0, 1.0);
uniform float shimmer_boost : hint_range(0.0, 1.0) = 0.25;

// 二阶段血红倒影与轻微扰动（0=一阶段，1=二阶段）
uniform float phase_two_mix : hint_range(0.0, 1.0) = 0.0;
uniform vec4 phase_two_blood_dark : source_color = vec4(0.34, 0.01, 0.04, 1.0);
uniform vec4 phase_two_blood_tint : source_color = vec4(0.96, 0.07, 0.14, 1.0);
uniform vec4 phase_two_blood_highlight : source_color = vec4(1.0, 0.36, 0.40, 1.0);
uniform float phase_two_blood_strength : hint_range(0.0, 1.0) = 0.92;
uniform float phase_two_distort_strength : hint_range(0.0, 0.03) = 0.010;
uniform float phase_two_distort_speed : hint_range(0.0, 8.0) = 3.2;
uniform float phase_two_opacity_boost : hint_range(0.5, 2.0) = 1.25;

// 静海狂化同步（随本机玩家绀珠悯悼层数下降 0→1 渐强）
uniform float sea_madness : hint_range(0.0, 1.0) = 0.0;
uniform float sea_wave_phase = 0.0;
uniform float use_external_sea_phase = 0.0;

// 运行时由 JunkoSeaReflectionController 自动写入
uniform sampler2D reflection_tex : filter_linear, repeat_disable;
uniform float has_reflection = 0.0;
uniform float left_axis_y = 0.692;
uniform float right_axis_y = 0.660;
uniform float split_x = 0.50;

varying vec4 v_modulate;

void vertex() {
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

void fragment() {
	if (has_reflection < 0.5 || reflection_opacity <= 0.001) {
		COLOR = vec4(0.0);
	} else {
		float sea_mask = smoothstep(horizon_y - edge_softness * 0.3, horizon_y + edge_softness, UV.y);
		if (sea_mask <= 0.001) {
			COLOR = vec4(0.0);
		} else {
			float sea_depth = clamp((UV.y - horizon_y) / max(1.0 - horizon_y, 0.001), 0.0, 1.0);
			vec2 suv = SCREEN_UV;
			float p2 = clamp(phase_two_mix, 0.0, 1.0);

			// 左右半区分别对齐玩家与纯狐脚底轴，中间平滑过渡
			float side_t = smoothstep(split_x - 0.08, split_x + 0.08, suv.x);
			float axis_y = mix(left_axis_y + player_axis_offset, right_axis_y + enemy_axis_offset, side_t);
			float dy = suv.y - axis_y;
			float foot_mask = smoothstep(0.0, 0.012, dy);

			float src_y = axis_y - dy / max(vertical_scale, 0.1);

			// 常规横向水波扰动（使用外部积分相位，随 sea_madness 同步加速且无相位跳变）
			float sm = clamp(sea_madness, 0.0, 1.0);
			float sea_t = use_external_sea_phase > 0.5 ? sea_wave_phase : TIME;
			float t = sea_t * ripple_speed;
			float freq_mul = 1.0 + sm * 0.55;
			float amp_mul = 1.0 + sm * 0.65;
			float depth_env = (0.18 + 0.82 * sea_depth) * amp_mul;
			float wave_n = value_noise(vec2(suv.x * 9.0 * freq_mul, sea_depth * 10.0 * freq_mul - t * 0.30));
			float wave_y = UV.y * mix(ripple_frequency * 1.45, ripple_frequency * 0.55, sea_depth) * freq_mul;
			float w1 = sin(wave_y - t * 2.1 + suv.x * 14.0 + wave_n * 3.5);
			float w2 = sin(wave_y * 1.65 + t * 1.4 - suv.x * 9.0);

			vec2 sample_uv = vec2(
				suv.x + (w1 * 0.65 + w2 * 0.35) * ripple_strength * depth_env,
				src_y + w2 * ripple_strength * 0.18 * depth_env
			);

			// 二阶段轻微不规则狂气扰动（细碎噪声颤动 + 高频横切片微偏）
			float shear_x = 0.0;
			if (p2 > 0.001 && phase_two_distort_strength > 0.00001) {
				float dt = sea_t * phase_two_distort_speed;
				float n_dist = value_noise(vec2(suv.x * 16.0 * freq_mul, sea_depth * 24.0 * freq_mul - dt * 0.55)) - 0.5;
				float jitter_band = sin(sea_depth * 62.0 * freq_mul - dt * 2.6 + n_dist * 6.0);
				float n_v = value_noise(vec2(suv.x * 12.0 + 7.3, sea_depth * 14.0 + dt * 0.42)) - 0.5;
				float dist_env = p2 * phase_two_distort_strength * (0.35 + 0.65 * sea_depth) * (1.0 + sm * 0.55);
				shear_x = (n_dist * 1.15 + jitter_band * 0.45) * dist_env;
				sample_uv.x += shear_x;
				sample_uv.y += n_v * dist_env * 0.45;
			}

			// 越界与轴下方显式裁零，避免 repeat_disable 边缘拉丝或重复倒映脚底以下区域
			float max_src_y = min(axis_y, 0.998);
			float in_bounds = step(0.002, sample_uv.x) * step(sample_uv.x, 0.998)
				* step(0.002, sample_uv.y) * step(sample_uv.y, max_src_y);

			vec2 clamped_uv = clamp(sample_uv, vec2(0.002), vec2(0.998));
			vec4 refl = texture(reflection_tex, clamped_uv);
			// 透明 SubViewport 输出预乘色，还原直通色后再染色可消除边缘暗边
			vec3 rgb = refl.a > 0.001 ? clamp(refl.rgb / refl.a, 0.0, 1.0) : vec3(0.0);

			// 二阶段轻微血丝重影微颤（提升倒影不安感）
			float ghost_alpha = 0.0;
			if (p2 > 0.001 && phase_two_distort_strength > 0.00001) {
				vec2 ghost_uv = clamp(sample_uv + vec2(-shear_x * 0.85, 0.0), vec2(0.002), vec2(0.998));
				ghost_alpha = texture(reflection_tex, ghost_uv).a * p2 * 0.35;
			}

			float f_lo = min(fade_start, fade_end - 0.01);
			float depth_fade = 1.0 - smoothstep(f_lo, fade_end, sea_depth);
			depth_fade = pow(max(depth_fade, 0.0001), fade_power);

			float crest = smoothstep(0.25, 0.95, 0.5 + 0.5 * w1);
			vec3 normal_rgb = rgb * reflection_tint.rgb * (1.0 + crest * shimmer_boost);

			vec3 out_rgb = normal_rgb;
			if (p2 > 0.001) {
				float r_lum = dot(rgb, vec3(0.299, 0.587, 0.114));
				vec3 blood_rgb = mix(phase_two_blood_dark.rgb, phase_two_blood_tint.rgb, smoothstep(0.06, 0.56, r_lum));
				blood_rgb = mix(blood_rgb, phase_two_blood_highlight.rgb, smoothstep(0.56, 0.96, r_lum));
				blood_rgb *= 1.0 + crest * (shimmer_boost + 0.18) + 0.08 * sin(TIME * 2.8);
				out_rgb = mix(normal_rgb, blood_rgb, p2 * phase_two_blood_strength);
			}

			float combined_alpha = max(refl.a, ghost_alpha);
			float opacity_scale = mix(1.0, phase_two_opacity_boost, p2);
			float out_alpha = combined_alpha * in_bounds * sea_mask * foot_mask * depth_fade * reflection_opacity * opacity_scale;

			COLOR = vec4(clamp(out_rgb, 0.0, 1.0), clamp(out_alpha, 0.0, 1.0)) * v_modulate;
		}
	}
}
