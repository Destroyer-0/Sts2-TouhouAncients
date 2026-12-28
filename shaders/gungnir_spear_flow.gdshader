shader_type canvas_item;
render_mode blend_premul_alpha, unshaded;

uniform float flow_speed : hint_range(0.0, 2.0) = 0.85;
uniform vec4 blood_color : source_color = vec4(1.0, 0.018, 0.065, 1.0);
uniform float formation : hint_range(0.0, 1.0) = 1.0;
uniform float launch : hint_range(0.0, 1.0) = 0.0;

varying vec4 tint;

void vertex() {
	tint = COLOR;
}

void fragment() {
	// 原图枪尖朝右上，沿枪轴推进，横向略微弯曲。
	float along = (UV.x - UV.y) * 0.5 + 0.5;
	float across = UV.x + UV.y - 1.0;
	float phase = along * 1.8 - TIME * flow_speed;
	phase += 0.055 * sin(across * 21.0 + along * 9.0 - TIME * 2.4);
	float wave = 0.5 + 0.5 * cos(TAU * phase);
	float crest = pow(wave, 16.0);
	float wake = pow(0.5 + 0.5 * cos(TAU * (phase + 0.12)), 3.0);

	// 低分辨率 mip 的透明度提供两层沿轮廓扩散的柔光。
	vec4 spear = texture(TEXTURE, UV);
	float inner = textureLod(TEXTURE, UV, 2.0).a;
	float outer = textureLod(TEXTURE, UV, 3.5).a;
	float halo = (inner * 0.65 + outer * 0.55) * (0.42 + wake * 0.5 + crest * 0.82);
	vec2 edge = min(UV, 1.0 - UV);
	halo *= smoothstep(0.0, 0.032, min(edge.x, edge.y));

	vec3 blood = blood_color.rgb * blood_color.a;
	vec3 body = spear.rgb + blood * (0.09 + wake * 0.42 + crest * 0.5);
	body += vec3(0.55, 0.32, 0.29) * crest * spear.r;

	// 沿枪轴凝成白热轮廓，再退回常驻流光。投掷时保持白热。
	float local_time = formation - 0.12 * along;
	float reveal = smoothstep(0.49, 0.71, local_time);
	float heat = max(launch, 1.0 - smoothstep(0.78, 1.0, formation));
	float alpha = mix(spear.a, smoothstep(0.0, 0.62, spear.a), heat);
	body = mix(body, vec3(1.3), heat);

	// 红光沿枪身向外扩散，保留镂空处的红色和枪尖的轮廓。
	vec2 axis = vec2(max(abs(along - 0.5) - 0.35, 0.0) * 11.0, (across - 0.024) * 7.5);
	float bloom = exp(-dot(axis, axis));
	float flare = (3.2 * inner + 2.1 * outer + 1.15 * bloom) * smoothstep(0.0, 0.04, min(edge.x, edge.y));
	vec3 glow = mix(blood * halo, vec3(1.0, 0.04, 0.095) * flare, heat);
	vec3 rgb = body * alpha + glow * (1.0 - alpha);
	COLOR = vec4(rgb * tint.rgb, alpha) * tint.a * reveal;
}
