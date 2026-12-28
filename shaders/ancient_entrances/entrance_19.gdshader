shader_type canvas_item;
render_mode unshaded;

uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform float aspect_ratio = 1.777778;
uniform sampler2D paper_noise : filter_linear, repeat_disable;
uniform sampler2D room : hint_screen_texture, filter_linear, repeat_disable;

// 镜像平铺，避免非无缝纹理在墨边留下直线。
float grain(vec2 p) {
    return texture(paper_noise, abs(fract(p * 0.5) * 2.0 - 1.0)).r - 0.5;
}

vec3 parchment(vec2 p, vec2 wash, vec2 fiber, float speck, float margin) {
    float tooth = grain(p * vec2(32.0, 85.0));
    float age = 0.5 * wash.x + 0.32 * wash.y + 0.21 * fiber.y + 0.13 * speck;
    float worn = 1.0 - smoothstep(0.0, 0.16, margin + 0.065 * age);
    float foxing = smoothstep(0.27, 0.42, age + 0.47 * speck + 0.22 * tooth);
    vec3 paper = vec3(0.94, 0.855, 0.683);
    paper -= vec3(0.15, 0.22, 0.26) * (age + worn * 0.76 + foxing * 0.57);
    return paper + tooth * 0.105 + speck * 0.055;
}

// 两端的木轴、铜箍和绕轴纸面共用一段圆柱光照。
vec3 roller(float x, float end, vec3 paper) {
    float nz = sqrt(max(0.0, 1.0 - x * x));
    float light = max(0.0, 0.84 * nz - 0.54 * x);
    float gloss = pow(max(0.0, 0.96 * nz - 0.28 * x), 18.0);
    float brass = 1.0 - smoothstep(0.003, 0.005, abs(end - 0.032));
    brass += 1.0 - smoothstep(0.001, 0.0025, abs(end - 0.019));
    vec3 wood = mix(vec3(0.33, 0.15, 0.075), vec3(0.89, 0.62, 0.25), brass);
    vec3 color = mix(wood, paper, smoothstep(0.044, 0.046, end));
    return color * (0.39 + 0.65 * light) + gloss * mix(0.21, 0.055, smoothstep(0.04, 0.05, end));
}

// 分开记录落墨浓度和纸面浸润范围，避免显画时只剩一圈黑边。
vec2 stain(vec2 p, vec2 bleed, vec2 center, float start, float size) {
    if (progress <= start) return vec2(0.0);
    center.x *= aspect_ratio;
    float age = progress - start;
    float touch = 1.0 - exp(-65.0 * age);
    float soak = 1.0 - exp(-4.2 * age);
    float radius = size * (0.102 * touch + 0.49 * soak);
    vec2 offset = p - center + bleed * (0.31 * touch + 0.69 * soak);
    vec2 d = offset / max(radius, 0.001);
    d.y += (size - 1.0) * d.x * 1.6;
    float r = length(d);
    float pool = 1.0 - smoothstep(0.29, 0.42, r);
    float dilute = 1.0 - smoothstep(0.43, 0.76, r);
    float water = 1.0 - smoothstep(0.81, 1.02, r);
    float tide = 1.0 - smoothstep(0.0, 0.055, abs(r - 0.89));
    float pigment = pool * 0.52 + dilute * 0.33 + water * 0.15 + tide * 0.065;

    // 细小墨点留在落笔处，随后被洇开的主墨渍吸收。
    vec2 flick = vec2(cos(start * 35.0), sin(start * 35.0)) * size;
    vec2 dot_pos = p - center + bleed * 0.055;
    float a = length(dot_pos - 0.16 * flick);
    float b = length(dot_pos - 0.204 * flick + 0.026 * flick.yx);
    float c = length(dot_pos + 0.14 * flick.yx);
    pigment = max(pigment, 0.90 * (1.0 - smoothstep(0.012, 0.022, a)));
    pigment = max(pigment, 0.71 * (1.0 - smoothstep(0.004, 0.010, b)));
    pigment = max(pigment, 0.82 * (1.0 - smoothstep(0.007, 0.014, c)));
    return touch * vec2(pigment, 1.0 - smoothstep(0.20, 1.1, r));
}

void fragment() {
    vec2 p = UV * vec2(aspect_ratio, 1.0);
    vec2 wash = vec2(grain(p * 0.44), grain(p.yx * 0.57 + 0.36));
    vec2 fiber = vec2(grain(p * 2.9), grain(p.yx * 3.7 + 0.24));
    float speck = grain(p * 14.5);
    vec2 bleed = wash * 0.31 + fiber * 0.065 + speck * 0.009;
    vec2 ink = stain(p, bleed, vec2(0.50, 0.33), 0.12, 1.12);
    ink += stain(p, bleed, vec2(0.71, 0.63), 0.18, 0.94);
    ink += stain(p, bleed, vec2(0.24, 0.65), 0.235, 1.03);
    ink += stain(p, bleed, vec2(0.83, 0.24), 0.29, 0.82);
    ink += stain(p, bleed, vec2(0.14, 0.22), 0.34, 0.76);
    ink = min(ink, vec2(1.0));

    float unfold = 1.0 - pow(1.0 - clamp(progress / 0.24, 0.0, 1.0), 3.0);
    float release = smoothstep(0.58, 0.92, progress);
    float side = min(p.x, aspect_ratio - p.x);
    float end = min(p.y, 1.0 - p.y);
    float radius = mix(0.041, 0.032, unfold);
    float axis = mix(aspect_ratio * 0.26, 0.042, unfold) - 0.09 * release;
    float dist = side - axis;
    float margin = end - 0.045 + fiber.x * 0.005 + speck * 0.003;
    vec3 paper = parchment(p, wash, fiber, speck, margin);
    float border = abs(end - 0.069);
    float rule = 1.0 - smoothstep(0.001, 0.0025, border);
    rule += 1.0 - smoothstep(0.0005, 0.0016, abs(end - 0.076));
    paper *= 1.0 - 0.36 * rule;
    float shadow = 0.57 + 0.43 * smoothstep(0.0, 0.085, dist - radius);

    float develop = smoothstep(0.335, 0.59, progress - 0.085 * (1.0 - ink.y));
    float density = ink.x * (1.0 - develop) * (1.0 + 0.15 * fiber.x + 0.08 * speck);
    vec3 sheet = mix(paper, vec3(0.055, 0.060, 0.077), clamp(density, 0.0, 1.0));

    // 先让原画亮度成为纸上的墨色，再随纸面退去透出实景。
    vec3 scene = textureLod(room, SCREEN_UV, 0.0).rgb;
    float value = dot(scene, vec3(0.299, 0.587, 0.114));
    vec3 painting = mix(vec3(0.055, 0.062, 0.085), paper, smoothstep(0.02, 0.96, value));
    float reveal = smoothstep(0.02, 0.73, ink.y) * develop;
    sheet = mix(sheet, painting, reveal) * shadow;
    vec3 backing = vec3(0.145, 0.085, 0.065) * (0.72 + end + wash.x * 0.3);
    float on_paper = step(0.0, dist) * smoothstep(-0.001, 0.001, margin);
    vec3 color = mix(backing, sheet, on_paper);
    float restore = smoothstep(0.62, 0.98, progress + 0.115 * ink.y + 0.055 * wash.x);
    float alpha = mix(1.0 - release, 1.0 - restore, on_paper);

    float r = radius * (1.0 + 0.15 * (1.0 - smoothstep(0.042, 0.045, end)));
    float roll = 1.0 - smoothstep(r - 0.001, r + 0.001, abs(dist));
    float x = (p.x < aspect_ratio * 0.5 ? dist : -dist) / r;
    color = mix(color, roller(x, end, paper), roll);
    COLOR = vec4(color, mix(alpha, 1.0, roll) * (1.0 - smoothstep(0.94, 1.0, progress)));
}
