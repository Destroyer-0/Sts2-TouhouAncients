shader_type canvas_item;
render_mode blend_mix;

varying vec4 vertex_color;
varying float flap_phase;

void vertex() {
	vertex_color = COLOR;
	flap_phase = INSTANCE_CUSTOM.x * 6.2831853 + INSTANCE_CUSTOM.y * 12.0;
}

void fragment() {
	// 仅对翅膀区域施加轻微上下拍动，保持躯干稳定
	float wing = smoothstep(0.06, 0.44, abs(UV.x - 0.5));
	float flap = sin(TIME * 16.0 + flap_phase) * 0.14 * wing;
	vec2 sample_uv = vec2(UV.x, UV.y + flap);
	float in_bounds = step(0.0, sample_uv.y) * step(sample_uv.y, 1.0);

	// bat.png 为纯黑剪影，仅取 alpha 通道并由粒子 ColorRamp 着色
	float a = texture(TEXTURE, clamp(sample_uv, vec2(0.0), vec2(1.0))).a * in_bounds;
	COLOR = vec4(vertex_color.rgb, vertex_color.a * a);
}
