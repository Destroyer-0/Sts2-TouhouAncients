shader_type canvas_item;
render_mode blend_mix;

// 「阴谋」侵蚀卡图专用高对比数字化着色器（直接挂在 NCard 的 %Portrait / %AncientPortrait 上）：
// 由原版卡框自然裁剪（攻击 V 框 / 技能圆框 / 能力拱框 / 先古满画框 100% 严丝合缝），不碰任何文字与边框。

// 由脚本经 ImageHelper.GetAtlasUvRegion 注入，(uMin, vMin, uMax, vMax)，防止图集串图
instance uniform vec4 uv_region = vec4(0.0, 0.0, 1.0, 1.0);

uniform float digital_tint_mix : hint_range(0.0, 1.0) = 0.62;
uniform float digital_edge_strength : hint_range(0.0, 1.0) = 0.72;
uniform float digital_pixel_mix : hint_range(0.0, 1.0) = 0.40;
uniform float digital_block_density : hint_range(12.0, 96.0) = 36.0;
uniform float digital_contrast : hint_range(0.8, 2.4) = 1.45;
uniform float scanline_strength : hint_range(0.0, 0.35) = 0.12;

varying vec4 v_modulate;

float hash21(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

float luma(vec3 c) {
	return dot(c, vec3(0.2126, 0.7152, 0.0722));
}

void vertex() {
	v_modulate = COLOR;
}

void fragment() {
	vec2 half_px = TEXTURE_PIXEL_SIZE * 0.5;
	vec2 uv_min = uv_region.xy + half_px;
	vec2 uv_max = max(uv_region.zw - half_px, uv_min);
	vec2 uv_span = max(uv_region.zw - uv_region.xy, vec2(1e-5));
	vec2 local_uv = clamp((UV - uv_region.xy) / uv_span, vec2(0.0), vec2(1.0));

	// 1. 局部微像素块量化采样（仅在卡图 UV 内部进行，绝不越界串图）
	vec2 grid = vec2(digital_block_density, digital_block_density * 0.82);
	vec2 cell = floor(local_uv * grid);
	float rnd = hash21(cell + vec2(7.3, 19.1));
	float hit = step(0.55, rnd);
	vec2 center_local = (cell + 0.5) / grid;
	vec2 quant_local = mix(local_uv, center_local, hit * digital_pixel_mix);
	vec2 sample_uv = clamp(uv_region.xy + quant_local * uv_span, uv_min, uv_max);

	vec4 tex = texture(TEXTURE, sample_uv);
	vec3 src = tex.rgb;

	// 2. 高对比深靛 / 电蓝 / 冰青白数字化调色 + 轻度色阶量化
	float lum = luma(src);
	float lum_hi = clamp((lum - 0.5) * digital_contrast + 0.5, 0.0, 1.0);
	lum_hi = smoothstep(0.04, 0.94, lum_hi);
	float lum_step = mix(lum_hi, floor(lum_hi * 5.0 + 0.5) / 5.0, 0.42);

	vec3 c_shadow = vec3(0.03, 0.025, 0.14);
	vec3 c_indigo = vec3(0.14, 0.11, 0.52);
	vec3 c_violet = vec3(0.32, 0.30, 0.86);
	vec3 c_ice    = vec3(0.80, 0.95, 1.00);

	vec3 mapped = mix(c_shadow, c_indigo, smoothstep(0.02, 0.34, lum_step));
	mapped = mix(mapped, c_violet, smoothstep(0.32, 0.68, lum_step));
	mapped = mix(mapped, c_ice, smoothstep(0.66, 0.94, lum_step));

	vec3 boosted_src = clamp((src - 0.5) * mix(1.0, digital_contrast, 0.55) + 0.5, 0.0, 1.0);
	vec3 col = mix(boosted_src, mapped, digital_tint_mix);

	// 3. 卡图内 Sobel 轮廓提取（直接内联 TEXTURE 采样，Godot 4 禁止将内置 TEXTURE 传参）
	vec2 step_uv = uv_span / 190.0;
	vec3 c00 = texture(TEXTURE, clamp(sample_uv + vec2(-step_uv.x, -step_uv.y), uv_min, uv_max)).rgb;
	vec3 c10 = texture(TEXTURE, clamp(sample_uv + vec2(0.0,        -step_uv.y), uv_min, uv_max)).rgb;
	vec3 c20 = texture(TEXTURE, clamp(sample_uv + vec2(step_uv.x,  -step_uv.y), uv_min, uv_max)).rgb;
	vec3 c01 = texture(TEXTURE, clamp(sample_uv + vec2(-step_uv.x, 0.0),        uv_min, uv_max)).rgb;
	vec3 c21 = texture(TEXTURE, clamp(sample_uv + vec2(step_uv.x,  0.0),        uv_min, uv_max)).rgb;
	vec3 c02 = texture(TEXTURE, clamp(sample_uv + vec2(-step_uv.x, step_uv.y),  uv_min, uv_max)).rgb;
	vec3 c12 = texture(TEXTURE, clamp(sample_uv + vec2(0.0,        step_uv.y),  uv_min, uv_max)).rgb;
	vec3 c22 = texture(TEXTURE, clamp(sample_uv + vec2(step_uv.x,  step_uv.y),  uv_min, uv_max)).rgb;

	vec3 gx = -c00 - 2.0 * c01 - c02 + c20 + 2.0 * c21 + c22;
	vec3 gy = -c00 - 2.0 * c10 - c20 + c02 + 2.0 * c12 + c22;
	float edge_raw = max((abs(luma(gx)) + abs(luma(gy))) * 1.15, (length(gx) + length(gy)) * 0.55);
	float edge = smoothstep(0.18, 0.62, edge_raw);

	vec3 wire_col = mix(vec3(0.42, 0.86, 1.0), vec3(0.95, 0.99, 1.0), smoothstep(0.45, 1.0, edge));
	col += wire_col * edge * digital_edge_strength * 0.78;

	// 4. 细微全息扫描线（卡图分辨率太小时自动淡出）
	float phase = local_uv.y * 72.0 - TIME * 1.4;
	float aa = clamp((1.0 / max(fwidth(phase), 1e-5) - 1.5) / 2.0, 0.0, 1.0);
	float scan = 0.5 + 0.5 * sin(phase * 6.28318);
	col *= 1.0 - scanline_strength * scan * aa;

	COLOR = vec4(clamp(col, 0.0, 1.0), tex.a) * v_modulate;
}
