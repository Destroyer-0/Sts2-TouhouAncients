shader_type canvas_item;
render_mode blend_mix;

// 四叶草贴图本身是绿色，只用它的 alpha 做形状，颜色交给粒子的 color_ramp（金色 → 浅绿）
varying vec4 vertex_color;

void vertex() {
	vertex_color = COLOR;
}

void fragment() {
	vec4 tex = texture(TEXTURE, UV);
	COLOR = vec4(vertex_color.rgb, vertex_color.a * tex.a);
}
