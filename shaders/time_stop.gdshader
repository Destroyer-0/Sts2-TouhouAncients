shader_type canvas_item;
render_mode blend_mix, unshaded;

// 时停全屏滤镜：光圈扫过的区域部分去色（时间已冻结），波前一圈反色。
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_nearest;
uniform vec2 ring_center = vec2(0.5, 0.5);
uniform float aspect = 1.7777778;
uniform float ring_radius = 0.0;
uniform float ring_width = 0.05;
uniform float recover = 0.0;
uniform float desaturate = 0.75;
uniform vec3 stopped_tint = vec3(0.88, 0.91, 0.98);

void fragment() {
    vec3 src = texture(screen_tex, SCREEN_UV).rgb;
    float grey = dot(src, vec3(0.2126, 0.7152, 0.0722));

    // 以屏幕高为单位算距离，x 乘宽高比修正圆度
    vec2 offset = SCREEN_UV - ring_center;
    offset.x *= aspect;
    float dist = length(offset);

    // 环内：已停，部分去色并轻微偏冷灰（保留少量原色）
    float stopped = 1.0 - smoothstep(ring_radius - ring_width, ring_radius + ring_width, dist);
    vec3 frozen = mix(src, vec3(grey), desaturate) * stopped_tint;
    vec3 col = mix(src, frozen, stopped);

    // 波前：反色
    float band = 1.0 - smoothstep(0.0, ring_width, abs(dist - ring_radius));
    col = mix(col, vec3(1.0) - src, band);

    col = mix(col, src, clamp(recover, 0.0, 1.0));
    COLOR = vec4(clamp(col, 0.0, 1.0), 1.0);
}
