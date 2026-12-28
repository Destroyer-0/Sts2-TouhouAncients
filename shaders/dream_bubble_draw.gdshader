shader_type canvas_item;
render_mode unshaded;

uniform sampler2D halo : source_color, filter_linear, repeat_disable;
varying float phase;
varying float rotation;
varying vec4 tint;

void vertex() {
    phase = INSTANCE_CUSTOM.x * 18.0;
    rotation = INSTANCE_CUSTOM.z * TAU;
    tint = COLOR;
    if (phase >= 2.0 && phase < 6.0) VERTEX *= 1.7;
}

vec4 fragments(vec2 p, float t) {
    float angle = mod(atan(p.y, p.x) + rotation, TAU);
    float sector = TAU / 8.0;
    float index = floor(angle / sector);
    float local = mod(angle, sector) - sector * 0.5;
    float weight = 0.5 + 0.5 * sin(index * 4.3 + rotation);
    float radius = 39.0 + t * (16.0 + weight * 28.0);
    float arc = (0.1 + 0.34 * weight) * (1.0 - t);
    float line = abs(length(p) - radius) - (0.8 + weight);
    float d = max(line, radius * (abs(local) - arc));
    vec2 spot = vec2(length(p) - radius - 6.0 - 14.0 * t, radius * (local - 0.26));
    d = min(d, length(spot) - (1.5 + 2.5 * weight) * (1.0 - t));
    return vec4(1.0, 0.72, 0.94, (1.0 - smoothstep(-0.8, 0.8, d)) * 0.9 * (1.0 - t));
}

void fragment() {
    vec2 p = (UV - 0.5) * 2.6;
    if (phase >= 16.0) {
        COLOR = fragments(p * 80.0, (phase - 16.0) * 0.5);
    } else {
        bool trail = phase >= 2.0 && phase < 6.0;
        if (trail) p *= 1.7;
        vec4 orb = texture(TEXTURE, clamp(p + 0.5, vec2(0.0), vec2(1.0)));
        vec4 glow = texture(halo, p / 2.6 + 0.5) * vec4(1.0, 0.25, 0.78, 0.34);
        if (trail) {
            float dot_size = 0.22 * (1.0 - smoothstep(4.0, 6.0, phase));
            float d = length(p - vec2(0.0, 1.45)) - dot_size;
            orb = mix(orb, vec4(1.0, 0.89, 1.0, 1.0), 1.0 - smoothstep(-0.045, 0.045, d));
        }
        float behind = glow.a * (1.0 - orb.a);
        float alpha = orb.a + behind;
        vec3 rgb = (orb.rgb * orb.a + glow.rgb * behind) / max(alpha, 0.001);
        COLOR = vec4(rgb, alpha) * tint;
    }
}
