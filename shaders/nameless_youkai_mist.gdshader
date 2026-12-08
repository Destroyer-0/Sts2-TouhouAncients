shader_type canvas_item;
render_mode unshaded;

// 挂在 CpuParticles2D 上的单粒子浮世绘水墨晕开着色器：
// COLOR.r = 粒子归一化生命进度 (0→1)，COLOR.g = 每颗粒子的独立随机种子 (0→1)。
uniform float max_alpha : hint_range(0.0, 1.0) = 0.78;
uniform vec4 tint_modulate = vec4(1.0);

float hash(vec2 p) {
	return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

float noise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	return mix(
		mix(hash(i), hash(i + vec2(1.0, 0.0)), f.x),
		mix(hash(i + vec2(0.0, 1.0)), hash(i + vec2(1.0, 1.0)), f.x),
		f.y
	);
}

float fbm(vec2 p) {
	float v = 0.0;
	float a = 0.5;
	mat2 rot = mat2(vec2(0.8, -0.6), vec2(0.6, 0.8));
	for (int i = 0; i < 4; i++) {
		v += a * noise(p);
		p = rot * p * 2.03 + vec2(3.4, 6.1);
		a *= 0.5;
	}
	return v;
}

vec2 ukiyo_spiral(vec2 p, vec2 center, float dir, float rot_t) {
	vec2 q = p - center;
	float r = length(q);
	float a = atan(q.y, q.x) + dir * log(max(0.025, r)) * 2.6 - rot_t * dir;
	return vec2(cos(a), sin(a)) * r;
}

void fragment() {
	float life = clamp(COLOR.r, 0.0, 1.0);
	float seed = COLOR.g;

	vec2 p = (UV - 0.5) * 1.45;
	vec2 radial_dir = normalize(p + vec2(0.0005, 0.0005));
	float dir = seed > 0.5 ? 1.0 : -1.0;

	// 单颗墨团在自身生命期内向外平滑旋开晕散
	float bloom = pow(life, 1.15);
	vec2 drift_p = p - radial_dir * bloom * 0.24;

	vec2 sp_a = ukiyo_spiral(drift_p, vec2(-0.24, 0.20), dir, life * 1.9 + seed * 6.283);
	vec2 sp_b = ukiyo_spiral(drift_p, vec2(0.24, -0.20), -dir, life * 1.7 + seed * 4.1);
	vec2 cloud_coord = mix(sp_a, sp_b, smoothstep(-0.30, 0.30, p.x));

	vec2 seed_ofs = vec2(seed * 9.7, seed * 5.3);
	float cloud_fbm = fbm(cloud_coord * 2.9 + seed_ofs + fbm(drift_p * 2.2 - radial_dir * life * 0.28));
	float curl_ridge = sin(length(cloud_coord) * 14.0 - atan(cloud_coord.y, cloud_coord.x) * 2.0 + cloud_fbm * 4.6) * 0.5 + 0.5;

	// 墨渍状不规则边缘场
	float scallop = sin(atan(p.y, p.x) * 5.0 + seed * 6.283 + life * 1.2) * 0.055;
	float scroll_field = length(p) + scallop + (cloud_fbm - 0.5) * 0.24 + (curl_ridge - 0.5) * 0.095;

	// 外缘由内向外舒展，矩形四边由 safe_bounds 隐形
	float outer_limit = mix(0.16, 0.58, smoothstep(0.0, 0.55, life)) + smoothstep(0.55, 1.0, life) * 0.08;
	float outer_mask = 1.0 - smoothstep(outer_limit - 0.06, outer_limit + 0.045, scroll_field);
	float safe_bounds = 1.0 - smoothstep(0.56, 0.70, length(p));

	// 后半段从中心向外晕开破洞
	float open_t = smoothstep(0.42, 1.0, life);
	float open_thresh = pow(open_t, 1.15) * 0.66;
	float raw_inner = smoothstep(open_thresh - 0.09, open_thresh + 0.04, scroll_field);
	float inner_mask = mix(1.0, raw_inner, smoothstep(0.0, 0.16, open_t));

	float mask = outer_mask * inner_mask * safe_bounds;

	// 浓墨勾边：外缘墨线 + 雾内旋涡墨线 + 晕开前沿墨线
	float appear = smoothstep(0.0, 0.22, life);
	float sumi_outer = exp(-pow((scroll_field - outer_limit) / 0.026, 2.0)) * inner_mask * safe_bounds * appear;
	float sumi_swirl = exp(-pow((curl_ridge - 0.52) / 0.050, 2.0)) * mask * 0.80;
	float sumi_open = exp(-pow((scroll_field - open_thresh) / 0.030, 2.0)) * outer_mask * safe_bounds * smoothstep(0.02, 0.18, open_t);
	float sumi_line = clamp(sumi_outer + sumi_swirl + sumi_open * 1.10, 0.0, 1.0);

	float open_rim = exp(-pow((scroll_field - open_thresh + 0.028) / 0.060, 2.0)) * outer_mask * safe_bounds * smoothstep(0.04, 0.20, open_t);

	vec3 col_deep = vec3(0.045, 0.028, 0.085);
	vec3 col_mid = vec3(0.15, 0.10, 0.24);
	vec3 col_highlight = vec3(0.28, 0.21, 0.40);
	vec3 col_sumi = vec3(0.012, 0.006, 0.022);
	vec3 col_rim = mix(vec3(0.42, 0.12, 0.24), vec3(0.15, 0.26, 0.54), cloud_fbm);

	float billow = smoothstep(0.18, 0.80, cloud_fbm * 0.72 + curl_ridge * 0.28);
	vec3 col = mix(col_deep, col_mid, billow);
	col = mix(col, col_highlight, smoothstep(0.54, 0.88, cloud_fbm * 0.65 + curl_ridge * 0.35) * 0.48);
	col = mix(col, col_rim, open_rim * 0.65);
	col = mix(col, col_sumi, sumi_line * 0.94);

	float end_fade = 1.0 - smoothstep(0.74, 1.0, life);
	float alpha = clamp(mask * 0.84 + sumi_line * 0.86 + open_rim * 0.45, 0.0, 1.0);
	alpha *= appear * end_fade * max_alpha;

	COLOR = vec4(clamp(col, 0.0, 1.0), clamp(alpha, 0.0, 1.0)) * tint_modulate;
}
