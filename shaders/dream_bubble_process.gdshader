shader_type particles;
render_mode disable_force, disable_velocity;

uniform vec2 field_size = vec2(1920.0, 1080.0);
uniform vec2 rise_range = vec2(0.68, 0.83);
uniform float squeeze_amount : hint_range(0.0, 0.5) = 0.24;
uniform float size_factor : hint_range(0.25, 2.0) = 1.0;

// sleep 序列的 18 帧，分别记录上浮位置和泡膜直径。
const vec2 FRAMES[18] = vec2[18](
    vec2(256, 0), vec2(237, 6), vec2(213, 7), vec2(209, 7), vec2(195, 9), vec2(189, 14.5),
    vec2(178, 35), vec2(161, 42.5), vec2(140, 53), vec2(126, 63), vec2(121, 65), vec2(110, 65.5),
    vec2(103, 72), vec2(96, 76), vec2(92, 80.5), vec2(84, 80.5), vec2(68, 97.5), vec2(52, 109)
);

float random_unit(uint seed) {
    seed = (seed ^ (seed >> 16u)) * 0x7feb352du;
    seed = (seed ^ (seed >> 15u)) * 0x846ca68bu;
    return float(seed ^ (seed >> 16u)) / 4294967296.0;
}

void start() {
    // 每次发射只抽取一次，确保上浮途中不会跳位。
    uint seed = RANDOM_SEED + NUMBER * 3u;
    CUSTOM.x = 0.0;
    CUSTOM.z = mix(0.08, 0.92, random_unit(seed));
    CUSTOM.w = mix(rise_range.x, rise_range.y, random_unit(seed + 1u));
    float hue = random_unit(seed + 2u) * TAU;
    COLOR = vec4(0.96 + 0.04 * sin(hue), 0.95, 0.97 + 0.03 * cos(hue), 1.0);
}

void process() {
    CUSTOM.x += DELTA / LIFETIME;
    float age = clamp(CUSTOM.x, 0.0, 1.0);
    float phase = 18.0 * age;
    int k = min(int(phase), 17);
    vec2 sample_frame = mix(FRAMES[k], FRAMES[min(k + 1, 17)], fract(phase));
    float lift = (256.0 - sample_frame.x) / (256.0 - 68.0);
    vec2 pos = vec2(CUSTOM.z, mix(1.05, 0.985 - CUSTOM.w, lift));
    TRANSFORM[3].xy = pos * field_size;

    float pulse = sin(phase * PI * 0.5);
    float squeeze = 1.0 + squeeze_amount * pulse;
    float diameter = mix(16.0, sample_frame.y, smoothstep(1.0, 6.0, phase));
    vec2 extent = diameter * (1.0 - 0.13 * pulse * pulse) * vec2(squeeze, 1.0 / squeeze);
    // 泡膜破开后用正方形覆盖碎片，避免残弧跟着气泡一起压扁。
    if (phase >= 16.0) extent = vec2(80.0);
    float pixel = min(field_size.y, field_size.x * 0.75) * size_factor * (5.3333335 / 10.4 / 256.0);
    vec2 scale = extent * pixel * (2.6 / 64.0);
    TRANSFORM[0].x = scale.x;
    TRANSFORM[1].y = scale.y;
    float alpha = age < 0.468 ? mix(1.0, 0.757, age / 0.468) : 0.757 * (1.0 - age) / 0.532;
    COLOR.a = sqrt(alpha);
    if (age >= 1.0) ACTIVE = false;
}
