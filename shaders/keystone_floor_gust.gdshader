shader_type canvas_item;
render_mode blend_mix;

uniform float erosion : hint_range(0.0, 1.0) = 0.05;
uniform float erosion_offset = 0.22;
uniform vec4 dark_color : source_color = vec4(0.62, 0.50, 0.34, 1.0);
uniform vec4 bright_color : source_color = vec4(1.0, 0.95, 0.82, 1.0);
uniform float alpha_scale = 0.78;

void fragment() {
	// heavy_blunt_hit_floor_smoke.png 为黑底灰度溶解图，用 R 通道做硬边阈值裁剪
	float r = texture(TEXTURE, UV).r;
	float threshold = max(0.03, erosion);
	float mask = smoothstep(threshold, threshold + erosion_offset, r);
	vec3 col = mix(dark_color.rgb, bright_color.rgb, smoothstep(0.42, 0.92, r));
	COLOR = vec4(col, mask * alpha_scale * COLOR.a);
}
