shader_type canvas_item;

varying vec4 v_modulate;

void vertex() {
	v_modulate = COLOR;
}

void fragment() {
	vec4 c = texture(TEXTURE, UV);
	float mx = max(c.r, max(c.g, c.b));
	float mn = min(c.r, min(c.g, c.b));
	float lum = dot(c.rgb, vec3(0.299, 0.587, 0.114));
	float sat = mx > 0.001 ? (mx - mn) / mx : 0.0;
	// 保留原图明暗层次，将绿黄箭矢重映射为高饱和品红色
	vec3 magenta = mix(vec3(0.62, 0.04, 0.42), vec3(1.0, 0.20, 0.76), clamp(lum * 1.25, 0.0, 1.0));
	vec3 tinted = mix(vec3(lum), magenta, clamp(sat * 0.85 + 0.4, 0.0, 1.0));
	tinted = mix(tinted, vec3(1.0, 0.74, 0.93), smoothstep(0.76, 1.0, lum) * 0.52);
	COLOR = vec4(tinted, c.a) * v_modulate;
}
