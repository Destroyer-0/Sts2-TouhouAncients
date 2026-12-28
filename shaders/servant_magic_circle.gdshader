shader_type canvas_item;
render_mode blend_add, unshaded;

float segment(vec2 p, vec2 a, vec2 b) {
	vec2 v = b - a;
	return length(p - a - v * clamp(dot(p - a, v) / dot(v, v), 0.0, 1.0));
}

vec2 fold(float angle, float r, float n) {
	float step_angle = TAU / n;
	float a = mod(angle + step_angle * 0.5, step_angle) - step_angle * 0.5;
	return r * vec2(cos(a), abs(sin(a)));
}

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	float r = length(p);
	float a = atan(p.y, p.x);
	vec2 q = fold(a, r, 7.0);
	float rings = min(abs(r - 0.89), abs(r - 0.855));
	rings = min(rings, min(abs(r - 0.705), abs(r - 0.68)));
	rings = min(rings, min(abs(r - 0.345), abs(r - 0.305)));

	// 七芒星的交叉弦与七颗宝石对应的圆印。
	float star = segment(q, vec2(0.68, 0.0), vec2(-0.1513, 0.663));
	star = min(star, abs(length(q - vec2(0.55, 0.0)) - 0.115));
	star = min(star, abs(length(q - vec2(0.55, 0.0)) - 0.064));
	vec2 v = fold(a + PI / 7.0, r, 7.0);
	star = min(star, segment(v, vec2(0.68, 0.0), vec2(-0.1513, 0.663)));
	vec2 glyph = fold(a, r, 28.0);
	float marks = abs(abs(glyph.x - 0.78) + glyph.y * 1.45 - 0.05);
	marks = min(marks, segment(glyph, vec2(0.76, 0.0), vec2(0.80, 0.0)));
	vec2 tick = fold(a, r, 84.0);
	marks = min(marks, segment(tick, vec2(0.892, 0.0), vec2(0.921, 0.0)));
	float d = min(rings, min(star, marks));
	float line = 1.0 - smoothstep(0.002, 0.004 + 0.62 * fwidth(d), d);
	vec3 glow = vec3(0.49, 0.07, 1.0) * (0.68 * exp(-58.0 * d) + 0.24 * exp(-9.0 * abs(r - 0.7)));
	glow += vec3(0.72, 0.32, 1.0) * line + vec3(0.45, 0.24, 0.45) * exp(-145.0 * rings);
	COLOR = vec4(glow, COLOR.a);
}
