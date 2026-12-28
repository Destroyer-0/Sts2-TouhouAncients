shader_type particles;
render_mode disable_force, disable_velocity;

// 每道螺旋由连续的短线段组成，剩余粒子是外围火星。
const uint SEGMENTS = 112u;
const uint STRANDS = 8u;

// 绕枪轴旋转，z 表示前后深度。枪尾先收紧，枪尖保留较大的回旋半径。
vec3 strand_point(float u, float strand, float age, vec3 variation) {
	float coil = 1.0 - smoothstep(0.17, 0.66, age - 0.15 * u + 0.15 * (variation.z - 0.5));
	float head = smoothstep(0.32 + 0.22 * variation.y, 0.91, u);
	float spread = 0.46 + 0.62 * smoothstep(0.0, 0.18 + 0.18 * variation.x, age);
	float bend = sin(u * 10.0 + TAU * variation.z - age * 4.0);
	float radius = (15.0 + 81.0 * head) * spread * coil * (0.59 + 0.55 * variation.z + 0.2 * bend);

	// 疏密和旋向各异，局部回卷的位置随时间沿枪身移动。
	float turns = u * (1.4 + 1.55 * variation.y) + 0.17 * bend;
	float speed = (0.72 + 0.84 * variation.x) * (mod(strand, 4.0) == 0.0 ? -1.0 : 1.0);
	float angle = TAU * (turns + variation.x - age * speed);
	float depth = cos(angle);
	float x = (u - 0.5) * (394.0 + 60.0 * coil) + radius * depth * (variation.x - 0.5) * 1.35;
	return vec3(x, radius * sin(angle), depth);
}

void start() {
	CUSTOM.x = 0.0;
	// 同一束的所有线段共享随机参数，保持接缝连续。
	uint id = INDEX < SEGMENTS * STRANDS ? INDEX / SEGMENTS : INDEX;
	CUSTOM.yzw = fract(sin(float(id + RANDOM_SEED % 1024u) * vec3(4.71, 2.37, 8.13)) * 1723.17);
}

void process() {
	CUSTOM.x += DELTA / LIFETIME;
	float age = CUSTOM.x;
	vec2 pos;
	vec2 tangent;
	float width;
	float intensity;
	float white;
	if (INDEX < SEGMENTS * STRANDS) {
		float strand = float(INDEX / SEGMENTS);
		float u = float(INDEX % SEGMENTS) / float(SEGMENTS);
		vec3 a = strand_point(u, strand, age, CUSTOM.yzw);
		vec3 b = strand_point(u + 1.0 / float(SEGMENTS), strand, age, CUSTOM.yzw);
		pos = (a.xy + b.xy) * 0.5;
		tangent = b.xy - a.xy;
		float front = smoothstep(-0.6, 0.95, (a.z + b.z) * 0.5);
		float taper = smoothstep(0.0, 0.14, min(u, 1.0 - u));
		float charge = smoothstep(0.04, 0.44, age);
		float ribbon = (0.52 + 0.48 * cos(strand * 2.3)) * front;
		width = 1.3 + taper * (0.9 + charge * (1.6 + 11.0 * ribbon));
		intensity = smoothstep(0.0, 0.14, age) * (1.0 - smoothstep(0.63, 0.88, age));
		intensity *= (0.48 + 0.78 * front) * taper;
		white = min(1.0, charge * smoothstep(0.08, 0.84, ribbon) + 0.28 * smoothstep(0.4, 0.66, age));
	} else {
		float angle = CUSTOM.y * TAU + 1.7 * age;
		float t = smoothstep(0.0, 0.66 + 0.3 * CUSTOM.z, age);
		vec2 target = vec2(375.0 * (CUSTOM.w - 0.5), 0.0);
		vec2 drift = vec2(105.0 * cos(angle), 155.0 * sin(angle)) * (0.5 + 0.5 * CUSTOM.z);
		pos = target + drift * (1.0 - t);
		tangent = normalize(drift) * (2.0 + 5.0 * sin(t * PI));
		width = 1.4 + 2.4 * CUSTOM.z;
		intensity = 0.55 * max(sin(t * PI), 0.0);
		white = t;
	}

	TRANSFORM[3].xy = pos;
	TRANSFORM[0].xy = tangent * (2.6 / 32.0);
	TRANSFORM[1].xy = normalize(vec2(-tangent.y, tangent.x)) * width / 32.0;
	COLOR = vec4(mix(vec3(1.0, 0.01, 0.09), vec3(1.0, 0.88, 0.96), white), intensity);
	if (age >= 1.0) ACTIVE = false;
}
