shader_type canvas_item;
render_mode blend_mix, unshaded;

uniform float elapsed = 0.0;

const vec3 RAINBOW[7] = vec3[7](
	vec3(1.0, 0.18, 0.31), vec3(1.0, 0.49, 0.10), vec3(1.0, 0.87, 0.16),
	vec3(0.26, 0.90, 0.42), vec3(0.09, 0.82, 0.97), vec3(0.30, 0.39, 1.0),
	vec3(0.79, 0.27, 1.0)
);

void fragment() {
	vec2 p = UV * 2.0 - 1.0;
	float r = length(p);
	float a = atan(p.x, -p.y);
	float appear = smoothstep(0.0, 0.15, elapsed);
	float burst = 1.0 - pow(1.0 - smoothstep(0.25, 0.72, elapsed), 2.0);
	float size = 0.05 + 0.43 * appear + 0.48 * burst;
	float angle = abs(mod(a + PI / 5.0, TAU / 5.0) - PI / 5.0);
	vec2 q = r * vec2(cos(angle), sin(angle));
	float star_r = q.x + 2.45 * q.y;
	float aa = max(fwidth(star_r) * 0.5, 0.001);

	// 从中心向外打开，星角在扩散时撕成宽窄不同的彩色碎片。
	float star = 1.0 - smoothstep(size - aa, size + aa, star_r);
	float opening = smoothstep(0.06, 0.92, burst);
	star *= smoothstep(0.88 * opening, 0.88 * opening + 0.01, r + 0.035);
	star *= 1.0 - smoothstep(0.54, 0.9, burst);
	float stripe = dot(p, vec2(0.91, 0.415)) / size;
	int band = clamp(int(floor(3.5 + 4.0 * stripe)), 0, 6);

	float sector = (a / TAU + 0.5) * 19.0;
	float id = floor(sector);
	float offset = fract(id * 0.618);
	float tip = (0.42 + 0.54 * burst) * (0.78 + 0.22 * offset);
	float tail = (0.14 + 0.65 * burst) * (0.70 + 0.3 * offset);
	float u = (r - tail) / (tip - tail);
	float w = abs(fract(sector) - 0.5) * 2.0;
	float shard = 1.0 - smoothstep(0.94, 1.0, w * 1.35 + abs(u * 2.0 - 1.0));
	shard *= smoothstep(0.1, 0.39, burst) * (1.0 - smoothstep(0.64, 1.0, burst));
	vec3 ink = star > shard ? RAINBOW[band] : RAINBOW[int(mod(id * 3.0, 7.0))];
	COLOR = vec4(ink, max(star, shard) * appear * COLOR.a);
}
