shader_type canvas_item;
render_mode blend_mix, unshaded;

// 虔诚雕刻师数字化全息着色器（挂于 CanvasGroup）：
// 1) 从下至上数字化扫描入场（scan_progress 0→1，带亮青品红扫描前沿）
// 2) 青碧冰青 + 霓虹品红差分色调 + 轮廓高光（确保在 5 层深蓝紫蜃楼背景上依然清晰）
// 3) 像素块颗粒化溶解消失（dissolve_progress 0→1）

uniform sampler2D screen_src : hint_screen_texture, repeat_disable, filter_linear;

// 节点在屏幕 UV 下的上下边界（bottom > top）
uniform float bounds_top_uv = 0.25;
uniform float bounds_bottom_uv = 0.80;

uniform float scan_progress : hint_range(0.0, 1.2) = 1.2;
uniform float dissolve_progress : hint_range(0.0, 1.0) = 0.0;
uniform float effect_scale = 1.0;

// 差分色系：背景为深靛蓝紫，雕刻师改用高对比亮青碧/冰白 + 霓虹品红边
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
	vec3 rgb = a > 0.005 ? clamp(s.rgb / a, 0.0, 1.0) : vec3(0.0);
	return vec4(rgb, a);
}

void fragment() {
	float sc = max(effect_scale, 0.2);
	float t = TIME;

	// 归一化高度：0=脚底，1=头顶
	float span = max(bounds_bottom_uv - bounds_top_uv, 0.001);
	float h = clamp((bounds_bottom_uv - SCREEN_UV.y) / span, 0.0, 1.0);

	// 轻微横向数字切片抖动（扫描线前沿与溶解期略强）
	float py = SCREEN_UV.y / max(SCREEN_PIXEL_SIZE.y, 1e-6);
	float band = floor(py / (6.0 * sc));
	float step_t = floor(t * 16.0);
	float glitch_gate = step(0.86 - dissolve_progress * 0.35, hash21(vec2(band, step_t)));
	float glitch_dir = hash21(vec2(band + 31.0, step_t * 1.7)) * 2.0 - 1.0;
	float glitch_px = glitch_gate * glitch_dir * (3.5 + 10.0 * dissolve_progress) * sc;
	vec2 uv_s = SCREEN_UV + vec2(glitch_px * SCREEN_PIXEL_SIZE.x, 0.0);

	vec4 base = sample_group(uv_s);
	if (base.a < 0.004) {
		discard;
	}

	// 1. 从下至上数字化扫描显现（列级阶梯偏移模拟像素扫入）
	float col_px = max(6.0 * sc, 2.0);
	float col_id = floor(SCREEN_UV.x / (SCREEN_PIXEL_SIZE.x * col_px));
	float col_jit = (hash21(vec2(col_id, 9.3)) - 0.5) * 0.065;
	float scan_edge = scan_progress + col_jit;
	float reveal = 1.0 - smoothstep(scan_edge - 0.025, scan_edge + 0.015, h);
	if (reveal <= 0.002) {
		discard;
	}

	// 扫描前沿发光带（仅扫描进行中亮起）
	float scanning_active = 1.0 - smoothstep(1.02, 1.15, scan_progress);
	float scan_beam = (1.0 - smoothstep(0.0, 0.075, abs(h - scan_edge))) * scanning_active;

	// 2. 像素块溶解（方形像素格按噪声逐块闪亮并瓦解）
	float cell_px = max(7.0 * sc, 3.0);
	vec2 cell_id = floor(SCREEN_UV / (SCREEN_PIXEL_SIZE * cell_px));
	float cell_rnd = hash21(cell_id + vec2(13.7, 29.1));
	// 略带从边缘与下方开始散开的倾向，视觉更立体
	float dissolve_key = cell_rnd * 0.82 + h * 0.18;
	float dissolve_edge = 0.0;
	if (dissolve_progress > 0.001) {
		float thresh = dissolve_progress * 1.12;
		if (dissolve_key < thresh - 0.08) {
			discard;
		}
		dissolve_edge = 1.0 - smoothstep(0.0, 0.11, dissolve_key - (thresh - 0.08));
	}

	// 3. 数字化差分着色（保留骨骼明暗层次，同时和深蓝紫背景拉开色相与亮度）
	float lum = dot(base.rgb, vec3(0.2126, 0.7152, 0.0722));
	vec3 holo = mix(shadow_tint, mid_tint, smoothstep(0.06, 0.52, lum));
	holo = mix(holo, highlight_tint, smoothstep(0.50, 0.92, lum));
	// 混回少量原图细节避免剪影扁平
	holo = mix(base.rgb * vec3(0.55, 1.15, 1.08), holo, 0.76);

	// 全息水平扫描线 + 细微像素格纹
	float scanline = 0.5 + 0.5 * sin(py / max(1.8 * sc, 1.0) - t * 6.0);
	holo *= 0.88 + 0.16 * scanline;

	// 四邻域采样外轮廓：在 5 层背景上提供清晰高亮描边
	vec2 px = SCREEN_PIXEL_SIZE * (2.2 * sc);
	float a_min = min(
		min(sample_group(uv_s + vec2(px.x, 0.0)).a, sample_group(uv_s - vec2(px.x, 0.0)).a),
		min(sample_group(uv_s + vec2(0.0, px.y)).a, sample_group(uv_s - vec2(0.0, px.y)).a)
	);
	float rim = clamp((base.a - a_min) * 1.8, 0.0, 1.0);
	vec3 rim_col = mix(highlight_tint, accent_tint, 0.35 + 0.35 * sin(h * 12.0 - t * 5.0));
	holo += rim_col * rim * 0.95;

	// 扫描前沿与溶解像素燃边
	vec3 beam_col = mix(accent_tint, vec3(0.95, 1.0, 1.0), 0.62);
	holo += beam_col * scan_beam * 1.35;
	vec3 burn_col = mix(highlight_tint, accent_tint, hash21(cell_id + vec2(5.1, 2.3)));
	holo = mix(holo, burn_col * 1.45, clamp(dissolve_edge, 0.0, 1.0));

	float out_a = base.a * reveal * (0.90 + 0.10 * rim);
	COLOR = vec4(clamp(holo, 0.0, 1.0), clamp(out_a, 0.0, 1.0));
}
