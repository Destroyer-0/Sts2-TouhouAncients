shader_type canvas_item;
render_mode unshaded;

// 屏幕边缘数据损坏风块状花屏（Datamosh / Macroblocking）：
// 仅在屏幕四周边缘与四角按两层方块网格激活，中央保持透明不挡操作。
uniform sampler2D screen_tex : hint_screen_texture, repeat_disable, filter_nearest;

uniform float intensity : hint_range(0.0, 1.0) = 0.0;
uniform float glitch_step = 0.0;
uniform float aspect_ratio = 1.777778;
uniform float edge_depth : hint_range(0.05, 0.45) = 0.24;

float hash12(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

void fragment() {
	float active_i = clamp(intensity, 0.0, 1.0);

	// 粗宏块 + 细子块两层近似方形网格，使边缘呈现参差阶梯状方块边界
	vec2 coarse_grid = vec2(max(1.0, floor(11.0 * aspect_ratio + 0.5)), 11.0);
	vec2 c_id = floor(SCREEN_UV * coarse_grid);
	vec2 c_center = (c_id + 0.5) / coarse_grid;
	float c_edge_d = min(min(c_center.x, 1.0 - c_center.x), min(c_center.y, 1.0 - c_center.y));
	float c_corner = length((c_center - 0.5) * 2.0);
	float c_rnd = hash12(c_id + vec2(glitch_step * 7.31, glitch_step * 3.17));
	float c_reach = edge_depth * active_i * (0.62 + 0.58 * smoothstep(0.55, 1.35, c_corner));
	float coarse_hit = step(c_edge_d, c_reach * (0.30 + 0.95 * c_rnd)) * step(0.12, active_i);

	vec2 fine_grid = coarse_grid * 2.0;
	vec2 f_id = floor(SCREEN_UV * fine_grid);
	vec2 f_center = (f_id + 0.5) / fine_grid;
	float f_edge_d = min(min(f_center.x, 1.0 - f_center.x), min(f_center.y, 1.0 - f_center.y));
	float f_corner = length((f_center - 0.5) * 2.0);
	float f_rnd = hash12(f_id + vec2(glitch_step * 11.73 + 41.0, glitch_step * 5.89));
	float f_reach = edge_depth * 1.18 * active_i * (0.50 + 0.70 * smoothstep(0.58, 1.38, f_corner));
	float fine_hit = step(f_edge_d, f_reach * (0.22 + 0.88 * f_rnd)) * step(0.50, f_rnd) * step(0.12, active_i);

	float corrupted = max(coarse_hit, fine_hit);

	// 根据命中的层级选取当前块坐标与块内局部 UV
	bool use_fine = fine_hit > 0.5 && coarse_hit < 0.5;
	vec2 block_id = use_fine ? f_id : c_id;
	vec2 block_grid = use_fine ? fine_grid : coarse_grid;
	vec2 local_uv = fract(SCREEN_UV * block_grid);

	float type_rnd = hash12(block_id + vec2(glitch_step * 19.3, 13.7));
	float shift_x = (hash12(block_id + vec2(glitch_step * 5.1, 29.4)) * 2.0 - 1.0) * 0.055 * active_i;
	float shift_y = (hash12(block_id + vec2(71.2, glitch_step * 4.7)) * 2.0 - 1.0) * 0.032 * active_i;
	vec2 disp_uv = clamp(SCREEN_UV + vec2(shift_x, shift_y), vec2(0.001), vec2(0.999));

	// 1) 块状错位 + 轻微 R/B 通道分离
	vec2 chroma = vec2(0.0055 * active_i, 0.0);
	float r_ch = textureLod(screen_tex, clamp(disp_uv + chroma, vec2(0.001), vec2(0.999)), 0.0).r;
	float g_ch = textureLod(screen_tex, disp_uv, 0.0).g;
	float b_ch = textureLod(screen_tex, clamp(disp_uv - chroma, vec2(0.001), vec2(0.999)), 0.0).b;
	vec3 disp_col = vec3(r_ch, g_ch, b_ch) * 0.88;

	// 2) 宏块 RGB 竖条伪影（模拟视频解码损坏的红绿蓝竖条块）
	float stripe_idx = floor(local_uv.x * 4.0);
	vec3 stripe_tint = stripe_idx < 0.5
		? vec3(0.75, 0.14, 0.22)
		: (stripe_idx < 1.5
			? vec3(0.14, 0.72, 0.28)
			: (stripe_idx < 2.5 ? vec3(0.16, 0.30, 0.85) : vec3(0.08, 0.06, 0.14)));
	float stripe_band = step(0.45, local_uv.y) * 0.55 + 0.45;
	vec3 macro_col = mix(disp_col * 0.55, stripe_tint * 0.65, 0.58 * stripe_band);

	// 3) 块状丢包挖黑（带极微弱暗灰/暗蓝底噪，避免死平）
	vec3 dropout_col = vec3(0.015, 0.015, 0.025) + disp_col * 0.08 * step(0.82, type_rnd);

	// 三类损坏按比例分配：约 38% 挖黑、约 22% RGB 竖条宏块、约 40% 错位复制块
	vec3 out_rgb = type_rnd < 0.38
		? dropout_col
		: (type_rnd < 0.60 ? macro_col : disp_col);

	// 未命中块完全透明，保留原始屏幕中央画面
	COLOR = vec4(clamp(out_rgb, 0.0, 1.0), corrupted);
}
