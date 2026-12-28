shader_type canvas_item;
render_mode blend_add, unshaded;

uniform sampler2D mist : repeat_enable, filter_linear_mipmap;
uniform bool back = false;
uniform float elapsed = 0.0;

void fragment() {
	float t = elapsed * 1.65;
	vec2 p = UV * 2.0 - 1.0;
	// 两层沿同一条斜椭圆交接，角色位于中间。
	p.y = (p.y + p.x * 0.23 + 0.068 * sin(4.0 * p.x + t)) / 0.72;
	float front = smoothstep(-0.1, 0.1, p.y);
	float layer = back ? 1.0 - front : front;
	float r = length(p);
	float angle = atan(p.y, p.x) - t;
	vec2 orbit = r * vec2(cos(angle), sin(angle));
	float cloud = texture(mist, orbit * 0.87 + vec2(0.08 * t, 0.0)).r;
	float curl = texture(mist, orbit * 1.65 + vec2(cloud * 0.38, -t * 0.14)).r;
	float ridge = 0.69 + 0.05 * sin(angle * 3.0 + t) + 0.12 * (cloud - 0.5);
	float d = r - ridge + 0.11 * (curl - 0.5);
	float plume = 0.5 + 0.5 * cos(3.0 * angle - 0.6 * sin(angle * 5.0));
	float veil = exp(-d * d * 36.0) * smoothstep(0.27, 0.76, cloud * 0.45 + curl * 0.55);
	float thread = exp(-abs(d) * 54.0) + 0.5 * exp(-abs(d + 0.09 + 0.055 * sin(angle * 4.0)) * 85.0);
	vec3 spectrum = 0.54 + 0.46 * cos(angle + vec3(0.0, -2.094, 2.094) + d * 5.0);
	vec3 energy = spectrum * (veil * 1.45 + 0.52 * thread) + vec3(0.55 * veil * thread);
	float fade = layer * (0.32 + 0.68 * plume) * (1.0 - smoothstep(0.84, 0.99, r));
	COLOR = vec4(energy, fade * COLOR.a * smoothstep(0.29, 0.54, elapsed));
}
