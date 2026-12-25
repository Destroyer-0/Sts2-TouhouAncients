shader_type canvas_item;
render_mode blend_add;

uniform float flow_strength : hint_range(0.0, 1.0) = 1.0;
uniform vec2 grid_size = vec2(6.0, 6.0);

varying vec4 v_modulate;

void vertex() {
	v_modulate = COLOR;
}

void fragment() {
	// 按 6x6 图集单帧格内 UV 计算流光，严格钳位避免串帧
	vec2 cell = floor(UV * grid_size);
	vec2 local_uv = fract(UV * grid_size);
	vec2 cell_min = cell / grid_size + vec2(0.0008);
	vec2 cell_max = (cell + vec2(1.0)) / grid_size - vec2(0.0008);

	vec4 base_tex = texture(TEXTURE, UV);
	float lum = max(base_tex.r, max(base_tex.g, base_tex.b));

	// 保持白炽核心清晰稳定，流光主要作用于周遭绯红光晕
	float core = smoothstep(0.68, 0.98, lum);
	float aura_mask = (1.0 - core) * smoothstep(0.02, 0.35, lum);

	float t = TIME;
	vec2 shimmer_off = vec2(
		sin(local_uv.y * 18.0 - t * 3.8 + local_uv.x * 8.0),
		cos(local_uv.x * 16.0 - t * 4.4 - local_uv.y * 6.0)
	) * (0.0012 * aura_mask * flow_strength);
	vec4 flow_tex = texture(TEXTURE, clamp(UV + shimmer_off, cell_min, cell_max));

	// 沿枪尾到枪尖缓缓推进的双层流光波纹与柔光扫带
	float wave1 = 0.5 + 0.5 * sin(local_uv.x * 12.0 - t * 3.2 + local_uv.y * 5.0);
	float wave2 = 0.5 + 0.5 * sin(local_uv.x * 22.0 - t * 5.1 - local_uv.y * 9.0);
	float sweep_phase = fract(local_uv.x * 0.85 - t * 0.55);
	float sweep_band = exp(-pow((sweep_phase - 0.5) / 0.14, 2.0));

	float flow_boost = mix(0.88, 1.38, wave1 * 0.55 + wave2 * 0.45) + sweep_band * 0.42;
	vec3 aura_col = mix(base_tex.rgb, flow_tex.rgb, 0.55 * flow_strength);
	vec3 tinted_aura = aura_col * mix(1.0, flow_boost, flow_strength);
	tinted_aura += vec3(0.45, 0.06, 0.16) * sweep_band * aura_mask * flow_strength * 0.55;

	vec3 final_rgb = mix(tinted_aura, base_tex.rgb, core * 0.82);
	float final_a = max(base_tex.a, flow_tex.a * aura_mask * flow_strength);

	COLOR = vec4(final_rgb * v_modulate.rgb, final_a * v_modulate.a);
}
