shader_type canvas_item;
render_mode blend_mix, unshaded;

uniform float core_glow : hint_range(0.0, 1.0) = 0.42;
uniform float rim_glow : hint_range(0.0, 1.0) = 0.36;
uniform float pulse_amount : hint_range(0.0, 0.4) = 0.08;
uniform float pulse_speed : hint_range(0.0, 12.0) = 5.0;

void fragment() {
	vec2 p = (UV * 2.0 - 1.0) * vec2(2.38, 1.64);
	vec2 a = abs(p);
	float edge = max(a.x, a.x * 0.55 + a.y) - 1.0;
	float aa = max(fwidth(edge) * 0.55, 0.001);
	float mask = 1.0 - smoothstep(-aa, aa, edge);

	// 用三块平涂切面表现晶体。
	vec3 gem = COLOR.rgb;
	if (p.y < -0.34 - 0.19 * p.x) {
		gem = mix(gem, vec3(1.0), 0.34);
	} else if (p.x > 0.40 - 0.4 * p.y || p.y > 0.52 + 0.24 * p.x) {
		gem *= 0.74;
	}

	float pulse = 1.0 + sin(TIME * pulse_speed) * pulse_amount;
	float core = exp(-dot(p * vec2(1.05, 0.85), p * vec2(1.05, 0.85)) * 2.6);
	float rim = exp(min(edge, 0.0) * 11.0);
	gem = mix(gem, vec3(1.0), clamp((core * core_glow + rim * rim_glow) * pulse, 0.0, 0.78));
	gem += COLOR.rgb * (core * 0.25 + rim * 0.20) * pulse;
	COLOR = vec4(gem, mask * COLOR.a);
}
