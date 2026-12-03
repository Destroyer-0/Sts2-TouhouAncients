shader_type canvas_item;
render_mode blend_add;

// 稀有金光：沿卡面圆角边向内衰减的金色光晕。
// 圆角用 SDF 在像素空间算（直接拿 UV 算会把圆角拉成椭圆），外轮廓仍由场景的 card_mask 硬裁。
uniform vec4 glow_color : source_color = vec4(0.95, 0.68, 0.16, 1.0);
uniform vec4 core_color : source_color = vec4(1.0, 0.94, 0.72, 1.0);
uniform float glow_width : hint_range(0.02, 0.6) = 0.16;
uniform float core_width : hint_range(0.0, 0.2) = 0.025;
uniform float intensity : hint_range(0.0, 2.0) = 0.85;
uniform float pulse_speed : hint_range(0.1, 4.0) = 0.9;
uniform float pulse_amount : hint_range(0.0, 1.0) = 0.12;
uniform float corner_radius : hint_range(0.0, 0.15) = 0.055;
// 卡面像素尺寸（NCard 默认 300x422），只用于把 UV 换成等比坐标。
uniform vec2 card_px = vec2(300.0, 422.0);

// 顶点色必须透传，否则卡牌淡出/变灰时 overlay 原地满色
varying vec4 vertex_color;

float rounded_rect_sdf(vec2 p, vec2 half_size, float radius) {
	vec2 d = abs(p) - half_size + vec2(radius);
	return length(max(d, vec2(0.0))) + min(max(d.x, d.y), 0.0) - radius;
}

void vertex() {
	vertex_color = COLOR;
}

void fragment() {
	vec2 p = (UV - 0.5) * card_px;
	float sdf = rounded_rect_sdf(p, card_px * 0.5, corner_radius * card_px.y);
	// 边内距离按卡高归一化，四周衰减速度才一致
	float edge_dist = max(-sdf, 0.0) / card_px.y;

	float glow = 1.0 - smoothstep(0.0, glow_width, edge_dist);
	glow *= glow;
	float core = 1.0 - smoothstep(0.0, core_width, edge_dist);

	float pulse = 1.0 + pulse_amount * sin(TIME * pulse_speed);
	float alpha = clamp((glow * 0.75 + core) * intensity * pulse, 0.0, 1.0) * vertex_color.a;

	vec3 col = mix(glow_color.rgb, core_color.rgb, core);
	// blend_add 不做 alpha 混合，rgb 必须自己预乘 alpha，否则 alpha=0 处也会加亮
	COLOR = vec4(col * vertex_color.rgb * alpha, alpha);
}
