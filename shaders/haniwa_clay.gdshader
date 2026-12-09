shader_type canvas_item;
render_mode unshaded;

// 0.0 = 底部一滩陶土，1.0 = 完整原图；两端在两种模式下状态完全一致
uniform float progress : hint_range(0.0, 1.0) = 1.0;
// 0 = 凝聚（湿泥涌起塑形，适合 0→1），1 = 瓦解（干陶龟裂崩碎，适合 1→0）
uniform int mode : hint_enum("Coalesce", "Shatter") = 0;
uniform float opacity : hint_range(0.0, 1.0) = 1.0;

uniform vec4 clay_light : source_color = vec4(0.84, 0.58, 0.39, 1.0);
uniform vec4 clay_mid : source_color = vec4(0.66, 0.39, 0.25, 1.0);
uniform vec4 clay_dark : source_color = vec4(0.32, 0.17, 0.11, 1.0);

uniform float ground_y : hint_range(0.5, 1.0) = 0.94;
uniform float puddle_width : hint_range(0.1, 0.6) = 0.36;
uniform float puddle_height : hint_range(0.03, 0.25) = 0.10;

uniform float coalesce_swirl : hint_range(0.0, 0.15) = 0.045;
uniform float coalesce_stretch : hint_range(0.0, 1.0) = 0.55;

uniform float shard_density : hint_range(4.0, 24.0) = 11.0;
uniform float crack_width : hint_range(0.01, 0.15) = 0.045;
uniform float shatter_spread : hint_range(0.0, 0.4) = 0.14;
uniform float shatter_gravity : hint_range(0.0, 0.8) = 0.42;
uniform float shatter_spin : hint_range(0.0, 3.0) = 1.1;

uniform float seed : hint_range(0.0, 100.0) = 1.0;

// fragment 的 COLOR 已乘贴图，需从 vertex 保留节点自身的 modulate
varying vec4 v_modulate;

void vertex() {
	v_modulate = COLOR;
}

float hash12(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

vec2 hash22(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973));
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.xx + p3.yz) * p3.zy);
}

float vnoise(vec2 p) {
	vec2 i = floor(p);
	vec2 f = fract(p);
	f = f * f * (3.0 - 2.0 * f);
	float a = hash12(i);
	float b = hash12(i + vec2(1.0, 0.0));
	float c = hash12(i + vec2(0.0, 1.0));
	float d = hash12(i + vec2(1.0, 1.0));
	return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

float fbm(vec2 p) {
	float v = 0.0;
	float amp = 0.5;
	for (int i = 0; i < 4; i++) {
		v += amp * vnoise(p);
		p = p * 2.03 + vec2(17.1, 31.7);
		amp *= 0.5;
	}
	return v;
}

mat2 rot2d(float a) {
	float c = cos(a);
	float s = sin(a);
	return mat2(vec2(c, s), vec2(-s, c));
}

vec3 shade_clay(vec2 uv, float luma_hint, float wetness) {
	vec2 p = uv * 18.0 + vec2(seed * 3.1, seed * 1.7);
	float broad = fbm(p * 0.45);
	float grain = vnoise(uv * 85.0 + seed * 5.3);

	// 差分求伪法线受光，让素陶表面有颗粒与起伏立体感
	float h0 = fbm(p);
	float hx = fbm(p + vec2(0.18, 0.0));
	float hy = fbm(p + vec2(0.0, 0.18));
	float bump_lit = clamp(0.5 + (h0 - hx) * 1.6 + (h0 - hy) * 1.9, 0.0, 1.0);

	float tone = clamp(mix(broad * 0.55 + bump_lit * 0.45, luma_hint, 0.35), 0.0, 1.0);
	tone += (grain - 0.5) * 0.16;

	vec3 col = mix(clay_dark.rgb, clay_mid.rgb, smoothstep(0.12, 0.58, tone));
	col = mix(col, clay_light.rgb, smoothstep(0.52, 0.92, tone));

	// 湿泥略压深色并在凸起处给柔和高光
	col *= mix(1.0, 0.86, wetness);
	float sheen = smoothstep(0.68, 0.94, bump_lit) * wetness * 0.24;
	col += clay_light.rgb * sheen;
	return clamp(col, 0.0, 1.0);
}

vec4 eval_puddle(vec2 uv, float fill, float swell, float wetness) {
	if (fill <= 0.001) {
		return vec4(0.0);
	}

	float w = puddle_width * mix(0.28, 1.0, pow(fill, 0.45));
	float h = puddle_height * mix(0.18, 1.0, pow(fill, 0.55)) * (1.0 + swell * 0.80);

	float dx = (uv.x - 0.5) / max(w, 0.001);
	float edge_wobble = (fbm(vec2(uv.x * 10.0 + seed * 2.3, 4.7)) - 0.5) * 0.22;
	float dx_w = dx + edge_wobble;

	float base_curve = (1.0 - min(dx_w * dx_w, 1.0)) * h * 0.18;
	float base_y = ground_y + base_curve;

	float dome = pow(max(0.0, 1.0 - dx_w * dx_w), 0.72);
	float lump = 0.74 + 0.44 * fbm(vec2(uv.x * 15.0 + seed * 1.9, 2.5));
	float peak = exp(-dx * dx * 4.2) * swell * 0.55;
	float top_y = base_y - h * (dome * lump + peak);

	float a_top = smoothstep(top_y - 0.008, top_y + 0.009, uv.y);
	float a_bot = 1.0 - smoothstep(base_y - 0.009, base_y + 0.008, uv.y);
	float a_side = 1.0 - smoothstep(0.86, 1.04, abs(dx_w));
	float mound_a = a_top * a_bot * a_side;

	// 主土堆两侧点缀零星泥块，增强“一滩陶土”的散落感
	float clod_a = 0.0;
	for (int i = 0; i < 4; i++) {
		float fi = float(i);
		float side = (mod(fi, 2.0) < 0.5) ? -1.0 : 1.0;
		float r1 = hash12(vec2(fi + 1.3, seed * 7.1));
		float r2 = hash12(vec2(fi + 5.7, seed * 3.9));
		vec2 cpos = vec2(
			0.5 + side * w * (0.86 + 0.34 * r1),
			ground_y - h * (0.04 + 0.14 * r2)
		);
		vec2 cr = vec2(w * (0.09 + 0.07 * r2), h * (0.14 + 0.10 * r1));
		float d_clod = length((uv - cpos) / max(cr, vec2(0.003)));
		clod_a = max(clod_a, 1.0 - smoothstep(0.65, 1.05, d_clod));
	}

	float alpha = clamp(max(mound_a, clod_a), 0.0, 1.0) * smoothstep(0.0, 0.08, fill);
	if (alpha <= 0.001) {
		return vec4(0.0);
	}

	float rel_h = clamp((base_y - uv.y) / max(base_y - top_y, 0.002), 0.0, 1.0);
	float dome_lit = clamp(0.45 + rel_h * 0.42 - dx * 0.25, 0.0, 1.0);
	vec3 col = shade_clay(uv, dome_lit, wetness);

	// 接地面压暗环境遮蔽
	float ao = mix(0.55, 1.0, smoothstep(0.0, 0.26, rel_h));
	col *= ao;

	return vec4(col, alpha);
}

// 底部碎块略早下坠，使 y -> y + dy 保持单调拉伸，既拉出清晰碎裂缝隙又便于两步反推候选格
vec2 shatter_macro_drift(vec2 p0, float d) {
	float base_start = 0.20 + 0.14 * (1.0 - clamp(p0.y, 0.0, 1.0));
	float ft = clamp((d - base_start) / 0.54, 0.0, 1.0);
	return vec2(
		(p0.x - 0.5) * shatter_spread * ft,
		shatter_gravity * ft * ft
	);
}

void fragment() {
	float p = clamp(progress, 0.0, 1.0);
	vec4 result = vec4(0.0);

	if (p >= 0.9995) {
		result = texture(TEXTURE, UV);
	} else if (p <= 0.0005) {
		result = eval_puddle(UV, 1.0, 0.0, 0.0);
	} else if (mode == 0) {
		float t = p;
		float rise_e = smoothstep(0.04, 0.78, t);
		float rise_curve = 1.0 - pow(1.0 - rise_e, 2.1);

		float scale_y = mix(0.24, 1.0, rise_curve);
		float scale_x = mix(1.24, 1.0, rise_curve);

		float swirl_w = sin(clamp(t / 0.88, 0.0, 1.0) * 3.14159265) * (1.0 - smoothstep(0.76, 0.98, t));
		vec2 flow_p = UV * 7.5 + vec2(seed * 2.1, t * 2.8);
		vec2 flow = vec2(fbm(flow_p) - 0.5, fbm(flow_p + vec2(11.3, 5.7)) - 0.5);

		vec2 body_uv;
		body_uv.x = 0.5 + (UV.x - 0.5) / scale_x + flow.x * coalesce_swirl * swirl_w;
		body_uv.y = ground_y - (ground_y - UV.y) / scale_y + flow.y * coalesce_swirl * 0.65 * swirl_w;

		// 上升前沿附带黏稠下拉感，模拟陶泥向上塑形
		float front_y = mix(ground_y + 0.05, -0.14, smoothstep(0.02, 0.82, t));
		float tendril = (fbm(vec2(UV.x * 8.5 + seed * 1.4, UV.y * 3.2 + t * 2.4)) - 0.5) * 0.18;
		float front_line = front_y + tendril * (1.0 - smoothstep(0.78, 0.96, t));

		float near_front = (1.0 - smoothstep(0.0, 0.24, abs(UV.y - front_line))) * swirl_w;
		body_uv.y += near_front * coalesce_stretch * 0.08 * (0.4 + flow.y);

		// 越界置透明，避免贴图边缘被拉伸拖尾
		vec4 src = (body_uv.x >= 0.0 && body_uv.x <= 1.0 && body_uv.y >= 0.0 && body_uv.y <= 1.0)
			? texture(TEXTURE, body_uv)
			: vec4(0.0);

		float reveal = smoothstep(front_line - 0.032, front_line + 0.052, UV.y) * smoothstep(0.0, 0.08, t);
		float body_a = src.a * reveal;

		// 由下至上从素陶显影回原图色彩，稍滞后于轮廓涌起
		float paint_y = mix(ground_y + 0.14, -0.26, smoothstep(0.22, 0.98, t));
		float paint_n = (fbm(UV * 10.0 + seed * 2.7) - 0.5) * 0.16 * (1.0 - smoothstep(0.88, 1.0, t));
		float clay_mix = 1.0 - smoothstep(paint_y - 0.06, paint_y + 0.14, UV.y + paint_n);
		clay_mix *= (1.0 - smoothstep(0.95, 1.0, t));

		float luma = dot(src.rgb, vec3(0.299, 0.587, 0.114));
		float wet_rim = (1.0 - smoothstep(0.0, 0.14, abs(UV.y - front_line))) * (1.0 - smoothstep(0.82, 0.98, t));
		vec3 clay_col = shade_clay(body_uv, luma, 0.35 + wet_rim * 0.55);
		vec3 body_rgb = mix(src.rgb, clay_col, clay_mix);

		// 涌起过程中从底部土堆向上吸附的零星泥点
		float drop_a = 0.0;
		if (t > 0.06 && t < 0.78) {
			float drop_env = sin(clamp((t - 0.06) / 0.72, 0.0, 1.0) * 3.14159265);
			vec2 dp = vec2((UV.x - 0.5) * 14.0, (UV.y + t * 0.85) * 14.0);
			vec2 dcell = floor(dp);
			vec2 dfrac = fract(dp) - 0.5;
			float dr = hash12(dcell + seed * 9.3);
			float in_span = (1.0 - smoothstep(puddle_width * 0.25, puddle_width * 0.95, abs(UV.x - 0.5)))
				* smoothstep(front_line - 0.04, front_line + 0.14, UV.y)
				* (1.0 - smoothstep(ground_y - 0.08, ground_y + 0.02, UV.y));
			if (dr > 0.78) {
				vec2 off = (hash22(dcell + seed * 4.1) - 0.5) * 0.45;
				float rad = 0.10 + 0.10 * fract(dr * 19.3);
				drop_a = (1.0 - smoothstep(rad * 0.35, rad, length(dfrac - off))) * drop_env * in_span;
			}
		}

		float body_all_a = clamp(body_a + drop_a * (1.0 - body_a), 0.0, 1.0);
		vec3 drop_col = shade_clay(UV, 0.55, 0.65);
		vec3 body_all_rgb = body_all_a > 0.001
			? (body_rgb * body_a + drop_col * drop_a * (1.0 - body_a)) / body_all_a
			: vec3(0.0);

		float puddle_fill = 1.0 - smoothstep(0.12, 0.72, t);
		float puddle_swell = sin(clamp(t / 0.46, 0.0, 1.0) * 3.14159265);
		float puddle_wet = sin(clamp(t / 0.72, 0.0, 1.0) * 3.14159265) * 0.65;
		vec4 puddle = eval_puddle(UV, puddle_fill, puddle_swell, puddle_wet);

		// 底部土堆叠在主体前方，表现埴轮从陶土中拔地而出
		float out_a = puddle.a + body_all_a * (1.0 - puddle.a);
		vec3 out_rgb = out_a > 0.001
			? (puddle.rgb * puddle.a + body_all_rgb * body_all_a * (1.0 - puddle.a)) / out_a
			: vec3(0.0);
		result = vec4(out_rgb, out_a);
	} else {
		float d = 1.0 - p;

		// 两步不动点反推：把当前屏幕像素映射回碎块坠落前的原始区域
		vec2 p_est = UV;
		p_est = UV - shatter_macro_drift(p_est, d);
		p_est = UV - shatter_macro_drift(p_est, d);
		vec2 base_cell = floor(p_est * shard_density);

		vec4 shard_out = vec4(0.0);
		float best_z = -10.0;

		if (d < 0.96) {
			for (int oy = -1; oy <= 1; oy++) {
				for (int ox = -1; ox <= 1; ox++) {
					vec2 cid = base_cell + vec2(float(ox), float(oy));
					vec2 cell_seed = cid + 0.15 + 0.70 * hash22(cid + seed * 13.7);
					vec2 cell_center = cell_seed / shard_density;

					vec2 r12 = hash22(cid + vec2(7.3, 19.1) + seed * 5.1);
					vec2 r34 = hash22(cid + vec2(31.7, 11.9) + seed * 8.3);

					float s_start = 0.20 + 0.14 * (1.0 - clamp(cell_center.y, 0.0, 1.0)) + (r12.x - 0.5) * 0.12;
					float s_ft = clamp((d - s_start) / 0.50, 0.0, 1.0);

					// 随机偏离限在半格以内，确保 3x3 搜索窗绝不裁切碎块
					vec2 disp = shatter_macro_drift(cell_center, d);
					disp += (vec2(r12.y, r34.x) - 0.5) * (0.72 / shard_density) * s_ft;
					float ang = (r34.y * 2.0 - 1.0) * shatter_spin * s_ft;

					vec2 rel = UV - (cell_center + disp);
					vec2 rel_c = rel * shard_density;
					if (dot(rel_c, rel_c) > 1.55) {
						continue;
					}

					vec2 orig_uv = cell_center + rot2d(-ang) * rel;
					if (orig_uv.x < 0.0 || orig_uv.x > 1.0 || orig_uv.y < 0.0 || orig_uv.y > 1.0) {
						continue;
					}

					// 轻微噪声扭曲 Voronoi 判定空间，使裂纹呈自然锯齿陶瓷断口且无接缝漏洞
					vec2 j_warp = (vec2(
						fbm(orig_uv * 16.0 + seed * 1.3),
						fbm(orig_uv * 16.0 + seed * 1.3 + vec2(19.3, 7.1))
					) - 0.5) * 0.022;
					vec2 w_pos = (orig_uv + j_warp) * shard_density;

					float min_edge = 10.0;
					vec2 edge_dir = vec2(0.0);
					bool inside = true;
					for (int ny = -1; ny <= 1; ny++) {
						for (int nx = -1; nx <= 1; nx++) {
							if (nx == 0 && ny == 0) {
								continue;
							}
							vec2 nid = cid + vec2(float(nx), float(ny));
							vec2 n_seed = nid + 0.15 + 0.70 * hash22(nid + seed * 13.7);
							vec2 diff = n_seed - cell_seed;
							float dist_ab = length(diff);
							vec2 dir = diff / max(dist_ab, 0.0001);
							float ed = dot(0.5 * (cell_seed + n_seed) - w_pos, dir);
							if (ed < min_edge) {
								min_edge = ed;
								edge_dir = dir;
							}
							if (ed < 0.0) {
								inside = false;
							}
						}
					}

					if (!inside) {
						continue;
					}

					// 非一致循环分支内用 textureLod 避免碎块接缝处出现 mipmap 导数伪影
					vec4 tex_s = textureLod(TEXTURE, orig_uv, 0.0);
					if (tex_s.a <= 0.02) {
						continue;
					}

					// 坠落后期碎块边缘风化侵蚀并在落入土堆前消融
					float erode_n = fbm(orig_uv * 28.0 + seed * 4.7);
					float erode = smoothstep(0.42, 0.96, s_ft) * (0.35 + 0.55 * erode_n);
					float crack_appear = smoothstep(0.04, 0.24, d + (r12.x - 0.5) * 0.07) * smoothstep(0.0, 0.04, d);
					float cw = crack_width * crack_appear;
					float open_gap = cw * smoothstep(0.0, 0.14, s_ft);

					// 碎块未脱离前保持实心，避免 progress 刚离开 1.0 时接缝闪出透明线
					float cut_active = smoothstep(0.0, 0.06, s_ft);
					float shard_edge = mix(1.0, smoothstep(open_gap + erode, open_gap + erode + 0.035, min_edge), cut_active);
					float ground_clip = mix(1.0, 1.0 - smoothstep(ground_y - 0.05, ground_y + 0.03, UV.y), smoothstep(0.02, 0.20, s_ft));
					float end_fade = 1.0 - smoothstep(0.84, 0.96, d);
					float s_alpha = tex_s.a * shard_edge * ground_clip * end_fade;

					if (s_alpha <= 0.005) {
						continue;
					}

					float z_key = r34.y + s_ft * 0.05;
					if (z_key > best_z) {
						best_z = z_key;

						float clay_t = smoothstep(0.0, 0.34, d + (1.0 - orig_uv.y) * 0.06 + (r12.x - 0.5) * 0.10)
							* smoothstep(0.0, 0.08, d);
						float luma = dot(tex_s.rgb, vec3(0.299, 0.587, 0.114));
						vec3 clay_c = shade_clay(orig_uv, luma, 0.0);
						clay_c *= mix(1.0, 0.86 + 0.28 * r34.y, s_ft);
						vec3 col = mix(tex_s.rgb, clay_c, clay_t);

						// 未完全裂开前在边界刻出深色龟裂纹，断口内侧加陶土亮暗倒角
						float cw_safe = max(cw, 0.0005);
						float crack_line = (1.0 - smoothstep(cw_safe * 0.35, cw_safe, min_edge))
							* smoothstep(0.0, 0.003, cw)
							* (1.0 - smoothstep(0.04, 0.18, s_ft));
						float bevel = (1.0 - smoothstep(cw, cw + 0.09, min_edge)) * crack_appear;
						float bevel_lit = dot(rot2d(ang) * edge_dir, normalize(vec2(-0.6, -0.8)));
						vec3 bevel_col = bevel_lit > 0.0 ? clay_light.rgb : clay_dark.rgb;
						col = mix(col, bevel_col, bevel * 0.45);
						col = mix(col, clay_dark.rgb * 0.42, crack_line * 0.88);

						shard_out = vec4(col, s_alpha);
					}
				}
			}
		}

		// 崩碎过程飘落的陶土细屑
		float dust_a = 0.0;
		if (d > 0.22 && d < 0.94) {
			float dust_env = sin(clamp((d - 0.22) / 0.72, 0.0, 1.0) * 3.14159265);
			vec2 dp = vec2(UV.x * 22.0, (UV.y - d * 0.65) * 22.0);
			vec2 dcell = floor(dp);
			vec2 dfrac = fract(dp) - 0.5;
			float dr = hash12(dcell + seed * 11.7);
			float span = (1.0 - smoothstep(puddle_width * 0.2, puddle_width * 1.25, abs(UV.x - 0.5)))
				* (1.0 - smoothstep(ground_y - 0.06, ground_y + 0.01, UV.y))
				* smoothstep(0.08, 0.30, UV.y);
			if (dr > 0.76) {
				vec2 off = (hash22(dcell + seed * 6.3) - 0.5) * 0.48;
				float rad = 0.09 + 0.10 * fract(dr * 13.7);
				dust_a = (1.0 - smoothstep(rad * 0.3, rad, length(dfrac - off))) * dust_env * span * 0.85;
			}
		}

		vec3 dust_col = shade_clay(UV, 0.52, 0.0);
		float body_a = clamp(shard_out.a + dust_a * (1.0 - shard_out.a), 0.0, 1.0);
		vec3 body_rgb = body_a > 0.001
			? (shard_out.rgb * shard_out.a + dust_col * dust_a * (1.0 - shard_out.a)) / body_a
			: vec3(0.0);

		float puddle_fill = smoothstep(0.30, 0.94, d);
		vec4 puddle = eval_puddle(UV, puddle_fill, 0.0, 0.0);

		float out_a = puddle.a + body_a * (1.0 - puddle.a);
		vec3 out_rgb = out_a > 0.001
			? (puddle.rgb * puddle.a + body_rgb * body_a * (1.0 - puddle.a)) / out_a
			: vec3(0.0);
		result = vec4(out_rgb, out_a);
	}

	COLOR = vec4(result.rgb, result.a * clamp(opacity, 0.0, 1.0)) * v_modulate;
}
