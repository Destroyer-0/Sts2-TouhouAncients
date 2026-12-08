shader_type canvas_item;
render_mode unshaded;

// 挂在 CanvasGroup 上，通过 hint_screen_texture 对角色合成结果做：
// 1) 双层水平扫描线切片错位（Slice Glitch）
// 2) 横向暗影残影（Horizontal Ghosting）
// 3) RGB 色差分离（Chromatic Aberration）与暗影压暗
uniform sampler2D screen_src : hint_screen_texture, repeat_disable, filter_linear;

uniform float glitch_strength : hint_range(0.0, 1.0) = 0.0;
uniform float shadow_amount : hint_range(0.0, 1.0) = 0.0;
uniform float ghost_amount : hint_range(0.0, 1.0) = 0.0;
uniform float rgb_split : hint_range(0.0, 1.0) = 0.0;
uniform float glitch_step = 0.0;
// 随玩家当前缩放等比调整切片高度、错位像素、残影间距与色差宽度
uniform float effect_scale = 1.0;
uniform float rgb_darken : hint_range(0.0, 1.0) = 0.6;
uniform vec4 tint_modulate = vec4(1.0);

uniform float max_shift_px = 42.0;
uniform float ghost_offset_px = 26.0;
uniform float rgb_offset_px = 6.0;

float hash12(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

// CanvasGroup 回读纹理为预乘 alpha，采样后还原直通色并钳位避免边缘发白
vec4 sample_group(vec2 suv) {
	vec4 s = textureLod(screen_src, clamp(suv, vec2(0.001), vec2(0.999)), 0.0);
	float a = s.a;
	vec3 rgb = a > 0.005 ? clamp(s.rgb / a, 0.0, 1.0) : vec3(0.0);
	return vec4(rgb, a);
}

void fragment() {
	float sc = max(effect_scale, 0.15);
	float py = SCREEN_UV.y / max(SCREEN_PIXEL_SIZE.y, 1e-6);

	// 细横丝切片（发梢/衣摆尖刺错位）+ 宽条带撕裂 + 微抖动，均按玩家缩放比例同步缩放
	float fine_band = floor(py / (4.5 * sc));
	float fine_rnd = hash12(vec2(fine_band, glitch_step * 1.37));
	float fine_gate = smoothstep(0.46 - glitch_strength * 0.34, 0.90, hash12(vec2(fine_band * 0.73 + 13.0, glitch_step * 2.11)));
	float fine_shift = (fine_rnd * 2.0 - 1.0) * fine_gate * max_shift_px * sc;

	float med_band = floor(py / (15.0 * sc));
	float med_rnd = hash12(vec2(med_band + 51.0, glitch_step * 0.91));
	float med_gate = step(0.66 - glitch_strength * 0.34, hash12(vec2(med_band + 97.0, glitch_step * 1.73)));
	float med_shift = (med_rnd * 2.0 - 1.0) * med_gate * max_shift_px * 1.25 * sc;

	float micro_band = floor(py / (2.5 * sc));
	float micro_shift = (hash12(vec2(micro_band, glitch_step * 3.17)) * 2.0 - 1.0) * 5.0 * sc;

	float shift_px = (fine_shift + med_shift + micro_shift) * glitch_strength;
	vec2 disp = vec2(shift_px * SCREEN_PIXEL_SIZE.x, 0.0);

	// 错位幅度越大的条带，RGB 色差越明显
	float shift_ratio = clamp(abs(shift_px) / max(max_shift_px * sc, 1.0), 0.0, 1.0);
	float split_px = rgb_offset_px * sc * rgb_split * (0.35 + 0.85 * shift_ratio);
	vec2 chroma = vec2(split_px * SCREEN_PIXEL_SIZE.x, 0.0);

	vec4 s_r = sample_group(SCREEN_UV + disp + chroma);
	vec4 s_g = sample_group(SCREEN_UV + disp);
	vec4 s_b = sample_group(SCREEN_UV + disp - chroma);

	float main_a = clamp(max(s_g.a, max(s_r.a, s_b.a) * (0.6 + 0.4 * rgb_split)), 0.0, 1.0);
	vec3 main_rgb = vec3(
		mix(s_g.r, s_r.r, clamp(s_r.a + rgb_split * 0.5, 0.0, 1.0)),
		s_g.g,
		mix(s_g.b, s_b.b, clamp(s_b.a + rgb_split * 0.5, 0.0, 1.0))
	);

	// 变身残影整体压暗（约 rgb * 0.6），故障为 0 时平滑回到原亮度以免衔接跳变
	main_rgb *= mix(1.0, rgb_darken, smoothstep(0.0, 0.35, glitch_strength));

	// 变身峰值处把边缘打散为横向暗丝，并整体压向墨黑剪影
	float streak_noise = hash12(vec2(floor(py / (3.5 * sc)), floor(SCREEN_UV.x * 18.0) + glitch_step * 4.3));
	float peak_erode = 1.0 - smoothstep(0.68, 1.0, shadow_amount) * step(0.62, streak_noise) * 0.42;
	main_a *= peak_erode;
	vec3 ink_col = vec3(0.04, 0.025, 0.07);
	main_rgb = mix(main_rgb, ink_col, shadow_amount * 0.88);

	// 左右两层横向错位残影（同步压暗，衬在主剪影背后）
	float ghost_band_jit = (hash12(vec2(fine_band + 29.0, glitch_step * 1.93)) * 2.0 - 1.0) * 14.0 * sc * glitch_strength;
	float ghost_px = ghost_offset_px * sc;
	vec2 ghost_uv_l = SCREEN_UV + vec2((shift_px * 1.55 - ghost_px + ghost_band_jit) * SCREEN_PIXEL_SIZE.x, 0.0);
	vec2 ghost_uv_r = SCREEN_UV + vec2((shift_px * 1.55 + ghost_px * 0.85 - ghost_band_jit) * SCREEN_PIXEL_SIZE.x, 0.0);
	vec4 g_l = sample_group(ghost_uv_l);
	vec4 g_r = sample_group(ghost_uv_r);

	float gl_a = g_l.a * ghost_amount * 0.52;
	float gr_a = g_r.a * ghost_amount * 0.48;
	vec3 gl_rgb = mix(g_l.rgb * 0.24, vec3(0.07, 0.10, 0.22), 0.72) * rgb_darken;
	vec3 gr_rgb = mix(g_r.rgb * 0.24, vec3(0.20, 0.05, 0.11), 0.72) * rgb_darken;

	float ghost_a = clamp(gl_a + gr_a * (1.0 - gl_a), 0.0, 1.0);
	vec3 ghost_rgb = ghost_a > 0.001
		? (gl_rgb * gl_a + gr_rgb * gr_a * (1.0 - gl_a)) / ghost_a
		: vec3(0.0);

	// 主剪影叠在残影之上（标准 alpha over）
	float out_a = main_a + ghost_a * (1.0 - main_a);
	vec3 out_rgb = out_a > 0.001
		? (main_rgb * main_a + ghost_rgb * ghost_a * (1.0 - main_a)) / out_a
		: vec3(0.0);

	COLOR = vec4(clamp(out_rgb, 0.0, 1.0), clamp(out_a, 0.0, 1.0)) * tint_modulate;
}
