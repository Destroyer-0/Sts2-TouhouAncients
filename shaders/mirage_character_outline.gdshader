shader_type canvas_item;
render_mode blend_mix, unshaded;

// 角色外轮廓白色描边 + 接管全息影像统一着色器（挂于临时 CanvasGroup 节点）：
// - holo_mix = 0：保留角色本体原色，并在外轮廓周围绘制清晰亮白描边（无 Spine 部件接缝内部描边）
// - holo_mix 0→1：平滑切换为与「虔诚雕刻师」同款的亮青碧/冰白 + 霓虹品红全息影像材质

uniform sampler2D screen_src : hint_screen_texture, repeat_disable, filter_linear;

// 白色外描边参数（蜃楼背景滤镜生效时）
uniform vec4 outline_color : source_color = vec4(0.96, 0.98, 1.0, 1.0);
uniform vec4 outer_glow_color : source_color = vec4(0.62, 0.78, 1.0, 1.0);
uniform float outline_px : hint_range(0.0, 8.0) = 2.4;
uniform float outline_alpha : hint_range(0.0, 1.0) = 0.0;

// 接管全息影像参数（与 mirage_sculptor_holo.gdshader 同款色系与质感）
uniform float holo_mix : hint_range(0.0, 1.0) = 0.0;
uniform float effect_scale = 1.0;
uniform vec3 shadow_tint : source_color = vec3(0.04, 0.14, 0.22);
uniform vec3 mid_tint : source_color = vec3(0.18, 0.86, 0.78);
uniform vec3 highlight_tint : source_color = vec3(0.84, 1.0, 0.96);
uniform vec3 accent_tint : source_color = vec3(1.0, 0.34, 0.78);

float hash21(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

vec4 sample_group(vec2 suv) {
	vec4 s = textureLod(screen_src, clamp(suv, vec2(0.001), vec2(0.999)), 0.0);
	float a = s.a;
	vec3 rgb = a > 0.004 ? clamp(s.rgb / a, 0.0, 1.0) : vec3(0.0);
	return vec4(rgb, a);
}

// 仅在 CanvasGroup 清屏区域（UV ∈ [0,1]）内采样 alpha，防止越界误读外部不透明背景
float sample_alpha_in_bounds(vec2 base_suv, vec2 duv, vec2 base_uv, mat2 s2u, bool has_jac) {
	if (has_jac) {
		vec2 tap_uv = base_uv + s2u * duv;
		if (tap_uv.x < 0.0 || tap_uv.x > 1.0 || tap_uv.y < 0.0 || tap_uv.y > 1.0) {
			return 0.0;
		}
	}
	return textureLod(screen_src, clamp(base_suv + duv, vec2(0.001), vec2(0.999)), 0.0).a;
}

void fragment() {
	// 保留父级 Modulate，确保受击闪烁、死亡淡出等动画不受影响
	vec4 group_mod = COLOR;
	float sc = max(effect_scale, 0.2);
	float t = TIME;

	mat2 jac_screen = mat2(dFdx(SCREEN_UV), dFdy(SCREEN_UV));
	mat2 jac_uv = mat2(dFdx(UV), dFdy(UV));
	bool has_jac = abs(determinant(jac_screen)) > 1e-12;
	mat2 screen_to_uv = has_jac ? jac_uv * inverse(jac_screen) : mat2(0.0);

	// 全息状态下的轻微横向数字切片微抖（随 holo_mix 渐入）
	vec2 uv_body = SCREEN_UV;
	vec2 body_duv = vec2(0.0);
	if (holo_mix > 0.001) {
		float py = SCREEN_UV.y / max(SCREEN_PIXEL_SIZE.y, 1e-6);
		float band = floor(py / (6.0 * sc));
		float step_t = floor(t * 16.0);
		float glitch_gate = step(0.88, hash21(vec2(band, step_t)));
		float glitch_dir = hash21(vec2(band + 31.0, step_t * 1.7)) * 2.0 - 1.0;
		float glitch_px = glitch_gate * glitch_dir * 3.5 * sc * holo_mix;
		body_duv = vec2(glitch_px * SCREEN_PIXEL_SIZE.x, 0.0);
		if (has_jac) {
			vec2 shifted_uv = UV + screen_to_uv * body_duv;
			if (shifted_uv.x < 0.0 || shifted_uv.x > 1.0 || shifted_uv.y < 0.0 || shifted_uv.y > 1.0) {
				body_duv = vec2(0.0);
			}
		}
		uv_body = clamp(SCREEN_UV + body_duv, vec2(0.001), vec2(0.999));
	}

	vec4 base = sample_group(uv_body);
	vec3 body_rgb = base.rgb;
	float body_a = base.a;

	// 1. 全息材质（与虔诚雕刻师同款：亮青碧/冰白主色 + 水平扫描线 + 四邻域青白/品红边缘高光）
	if (holo_mix > 0.001 && body_a > 0.004) {
		float lum = dot(base.rgb, vec3(0.2126, 0.7152, 0.0722));
		vec3 holo = mix(shadow_tint, mid_tint, smoothstep(0.06, 0.52, lum));
		holo = mix(holo, highlight_tint, smoothstep(0.50, 0.92, lum));
		holo = mix(base.rgb * vec3(0.55, 1.15, 1.08), holo, 0.76);

		float py = SCREEN_UV.y / max(SCREEN_PIXEL_SIZE.y, 1e-6);
		float scanline = 0.5 + 0.5 * sin(py / max(1.8 * sc, 1.0) - t * 6.0);
		holo *= 0.88 + 0.16 * scanline;

		vec2 rpx = SCREEN_PIXEL_SIZE * (2.2 * sc);
		vec2 body_uv = has_jac ? UV + screen_to_uv * body_duv : UV;
		float a_min = min(
			min(
				sample_alpha_in_bounds(uv_body, vec2(rpx.x, 0.0), body_uv, screen_to_uv, has_jac),
				sample_alpha_in_bounds(uv_body, vec2(-rpx.x, 0.0), body_uv, screen_to_uv, has_jac)
			),
			min(
				sample_alpha_in_bounds(uv_body, vec2(0.0, rpx.y), body_uv, screen_to_uv, has_jac),
				sample_alpha_in_bounds(uv_body, vec2(0.0, -rpx.y), body_uv, screen_to_uv, has_jac)
			)
		);
		float rim = clamp((body_a - a_min) * 1.8, 0.0, 1.0);
		vec3 rim_col = mix(highlight_tint, accent_tint, 0.35 + 0.35 * sin(SCREEN_UV.y * 24.0 + t * 5.0));
		holo += rim_col * rim * 0.95;

		body_rgb = mix(body_rgb, clamp(holo, 0.0, 1.0), holo_mix);
		body_a *= mix(1.0, 0.90 + 0.10 * rim, holo_mix);
	}

	// 2. 白色外轮廓描边（全息激活时平滑让位给全息青品红轮廓，避免双层重边）
	float eff_outline_a = outline_alpha * (1.0 - holo_mix * 0.85);
	vec4 out_col = vec4(body_rgb, body_a);

	if (eff_outline_a > 0.001 && outline_px > 0.05) {
		vec2 px = SCREEN_PIXEL_SIZE;
		float max_near = 0.0;
		float max_far = 0.0;

		for (int i = 0; i < 12; i++) {
			float ang = float(i) * 0.52359878;
			vec2 dir = vec2(cos(ang), sin(ang));
			float a_mid = sample_alpha_in_bounds(SCREEN_UV, dir * px * (outline_px * 0.55), UV, screen_to_uv, has_jac);
			float a_out = sample_alpha_in_bounds(SCREEN_UV, dir * px * outline_px, UV, screen_to_uv, has_jac);
			float a_glow = sample_alpha_in_bounds(SCREEN_UV, dir * px * (outline_px * 1.9), UV, screen_to_uv, has_jac);
			max_near = max(max_near, max(a_mid, a_out));
			max_far = max(max_far, a_glow);
		}

		float core_ring = smoothstep(0.12, 0.65, max_near) * eff_outline_a;
		float soft_glow = smoothstep(0.10, 0.75, max_far) * 0.28 * eff_outline_a;
		float border_a = clamp(max(core_ring, soft_glow), 0.0, 1.0);
		vec3 border_rgb = mix(outer_glow_color.rgb, outline_color.rgb, clamp(core_ring / max(border_a, 0.001), 0.0, 1.0));

		float final_a = body_a + border_a * (1.0 - body_a);
		vec3 final_rgb = final_a > 0.001
			? (body_rgb * body_a + border_rgb * border_a * (1.0 - body_a)) / final_a
			: vec3(0.0);
		out_col = vec4(clamp(final_rgb, 0.0, 1.0), clamp(final_a, 0.0, 1.0));
	}

	COLOR = out_col * group_mod;
}
