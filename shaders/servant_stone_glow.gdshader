shader_type canvas_item;
render_mode blend_add, unshaded;

uniform float glow_intensity : hint_range(0.0, 2.5) = 0.95;
uniform float glow_falloff : hint_range(1.0, 12.0) = 3.8;
uniform float pulse_amount : hint_range(0.0, 0.4) = 0.12;
uniform float pulse_speed : hint_range(0.0, 12.0) = 5.0;

void fragment() {
	vec2 uv = UV * 2.0 - 1.0;
	// Glow 尺寸为 Stone(92) 四周外扩 22px 后的 136，按比例对齐晶体 SDF。
	vec2 p = uv * vec2(2.38, 1.64) * (136.0 / 92.0);
	vec2 a = abs(p);
	float edge = max(a.x, a.x * 0.55 + a.y) - 1.0;

	float outside = max(edge, 0.0);
	float tight = exp(-outside * (glow_falloff * 2.6));
	float wide = exp(-outside * glow_falloff);
	float bounds = 1.0 - smoothstep(0.68, 1.0, max(abs(uv.x), abs(uv.y)));
	float pulse = 1.0 + sin(TIME * pulse_speed) * pulse_amount;

	vec3 tint = mix(COLOR.rgb, vec3(1.0), tight * 0.35);
	vec3 glow = tint * (tight * 0.45 + wide * 0.55) * glow_intensity * pulse * bounds;
	COLOR = vec4(glow, COLOR.a);
}
