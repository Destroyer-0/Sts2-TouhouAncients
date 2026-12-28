shader_type canvas_item;
render_mode blend_mix, unshaded;

uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_linear;
uniform vec2 ring_center = vec2(0.5, 0.5);
uniform float aspect = 1.7777778;
// 0 → 1 扩散至全屏，1 → 2 收回，圈外从原色切换为去色。
uniform float wave_phase : hint_range(0.0, 2.0) = 0.0;
uniform float ring_width = 0.05;
uniform float distortion = 0.22;
uniform float recover = 0.0;
uniform float desaturate = 0.75;
uniform vec3 stopped_tint = vec3(0.88, 0.91, 0.98);

void fragment() {
    vec3 src = texture(screen_tex, SCREEN_UV).rgb;
    float grey = dot(src, vec3(0.2126, 0.7152, 0.0722));

    vec3 frozen = mix(src, vec3(grey), desaturate) * stopped_tint;
    vec3 col = wave_phase < 1.0 ? src : frozen;

    // 最远角也越过软边后才开始回收，避免切换底色时四角闪烁。
    vec2 metric = vec2(aspect, 1.0);
    vec2 far_corner = max(ring_center, vec2(1.0) - ring_center);
    float radius = (length(far_corner * metric) + ring_width) * (1.0 - abs(wave_phase - 1.0));
    float dist = length((SCREEN_UV - ring_center) * metric);
    if (dist < radius) {
        // 从更靠近圆心的位置取样，令画面向外鼓起，波前处平滑接回原位置。
        float bulge = distortion * (1.0 - smoothstep(0.0, radius, dist));
        vec2 uv = mix(SCREEN_UV, ring_center, bulge);
        vec3 inverted = vec3(1.0) - texture(screen_tex, uv).rgb;
        float mask = 1.0 - smoothstep(radius - ring_width, radius, dist);
        col = mix(col, inverted, mask);
    }

    col = mix(col, src, clamp(recover, 0.0, 1.0));
    COLOR = vec4(clamp(col, 0.0, 1.0), 1.0);
}
