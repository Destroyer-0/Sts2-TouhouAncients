shader_type canvas_item;
render_mode blend_mix;

uniform sampler2D screen_texture : hint_screen_texture, repeat_disable, filter_linear;
uniform float progress : hint_range(0.0, 1.0) = 0.0;
uniform float seed_offset = 0.0;
uniform float cell_scale = 4.25;
uniform float distortion_strength = 0.018;
uniform float explode_distance = 0.16;

vec2 hash22(vec2 p) {
	p = vec2(dot(p, vec2(127.1, 311.7)), dot(p, vec2(269.5, 183.3)));
	return fract(sin(p + seed_offset) * 43758.5453123);
}

void fragment() {
	vec2 p = (UV - 0.5) * 2.0;
	float r = length(p);

	if (progress <= 0.001 || progress >= 0.999 || r >= 0.96) {
		COLOR = vec4(0.0);
	} else {
		float region_mask = 1.0 - smoothstep(0.42, 0.90, r);
		float crack_reach = mix(0.08, 0.90, 1.0 - pow(1.0 - clamp(progress / 0.14, 0.0, 1.0), 2.6));
		float inside_reach = 1.0 - smoothstep(crack_reach - 0.08, crack_reach + 0.05, r);

		float distort_env = (1.0 - smoothstep(0.22, 1.0, progress)) * region_mask;
		float crack_fade = 1.0 - smoothstep(0.25, 1.0, progress);
		float flash = 1.0 - smoothstep(0.02, 0.28, progress);

		// Voronoi 裂片分区：仅做连续画面错位折射，不掏空产生漂浮碎片
		vec2 gp = p * cell_scale;
		vec2 cell_i = floor(gp);
		vec2 cell_f = fract(gp);

		float d1 = 8.0;
		float d2 = 8.0;
		vec2 best_hash = vec2(0.0);

		for (int y = -1; y <= 1; y++) {
			for (int x = -1; x <= 1; x++) {
				vec2 nb = vec2(float(x), float(y));
				vec2 nid = cell_i + nb;
				vec2 h = hash22(nid);
				vec2 pt = nb + 0.14 + h * 0.72;
				float d = length(pt - cell_f);
				if (d < d1) {
					d2 = d1;
					d1 = d;
					best_hash = h;
				} else if (d < d2) {
					d2 = d;
				}
			}
		}

		float voronoi_edge = d2 - d1;

		float ang = atan(p.y, p.x);
		float spoke_count = floor(4.0 + fract(sin(seed_offset * 12.9898) * 43758.5453) * 2.0);
		float jitter = sin(r * 19.0 + seed_offset * 2.3) * 0.065 + sin(r * 37.0 - seed_offset) * 0.032;
		float spoke_phase = abs(fract((ang + jitter + seed_offset * 0.17) / 6.2831853 * spoke_count) - 0.5) * 2.0;
		// 按角间距和碎片尺寸补偿，避免裂纹减少后线条变粗。
		float radial_crack = spoke_phase * max(r, 0.08) * 1.45 * (8.0 / spoke_count);

		float crack_metric = min(voronoi_edge * 0.85 * (7.0 / cell_scale), radial_crack);
		float line_width = mix(0.024, 0.048, flash) * (0.65 + 0.55 * (1.0 - smoothstep(0.0, 0.85, r)));
		float crack_line = (1.0 - smoothstep(0.0, line_width, crack_metric)) * inside_reach * region_mask;
		float crack_glow = (1.0 - smoothstep(0.0, line_width * 2.8, crack_metric)) * inside_reach * region_mask;

		// 短促的局部径向冲击波折射环
		float ring_t = clamp(progress / 0.30, 0.0, 1.0);
		float ring_r = mix(0.05, 0.86, 1.0 - pow(1.0 - ring_t, 2.2));
		float ring_fade = (1.0 - ring_t) * step(progress, 0.32);
		float ring_mask = exp(-pow((r - ring_r) / 0.07, 2.0)) * ring_fade * region_mask;

		vec2 radial_dir = (r > 0.0001) ? (p / r) : vec2(1.0, 0.0);
		vec2 facet_off = ((best_hash - 0.5) * 2.0 * 0.65 + radial_dir * 0.35) * distortion_strength * distort_env * inside_reach;
		vec2 ring_off = radial_dir * ring_mask * distortion_strength * 0.9;
		vec2 sample_uv = clamp(SCREEN_UV + facet_off + ring_off, vec2(0.001), vec2(0.999));

		// 沿裂纹边缘与冲击波施加轻微 RGB 色散
		float chroma = (0.0024 * distort_env + 0.0036 * crack_glow * flash) * region_mask;
		float cr = textureLod(screen_texture, clamp(sample_uv + radial_dir * chroma, vec2(0.001), vec2(0.999)), 0.0).r;
		float cg = textureLod(screen_texture, sample_uv, 0.0).g;
		float cb = textureLod(screen_texture, clamp(sample_uv - radial_dir * chroma, vec2(0.001), vec2(0.999)), 0.0).b;
		vec3 col = vec3(cr, cg, cb);

		// 绯红至白炽的细锐开裂闪光
		vec3 glow_col = vec3(1.0, 0.16, 0.30);
		vec3 core_col = mix(vec3(1.0, 0.42, 0.52), vec3(1.0, 0.96, 0.98), 0.35 + 0.65 * flash);
		col += glow_col * (crack_glow * 0.42 * crack_fade + ring_mask * 0.36);
		col = mix(col, core_col, crack_line * (0.45 + 0.55 * flash) * crack_fade);

		float alpha = clamp(max(max(distort_env * inside_reach * 1.15, crack_glow * crack_fade), ring_mask * 0.85), 0.0, 1.0);
		COLOR = vec4(col, alpha);
	}
}
