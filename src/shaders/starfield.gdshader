shader_type canvas_item;

// 深空星域:程序化星星(固定种子)+ 微弱闪烁 + 渐变底色 + 轻微暗角
// 所有参数由 theme.json 注入(StarfieldController.ApplyTheme)

uniform vec3 bg_top : source_color = vec3(0.027, 0.043, 0.086);
uniform vec3 bg_bottom : source_color = vec3(0.008, 0.012, 0.039);
uniform vec3 star_color : source_color = vec3(0.812, 0.894, 1.0);
uniform vec3 bright_star_color : source_color = vec3(1.0, 0.973, 0.925);
uniform float cell_size_px = 44.0;
uniform float density = 0.32;
uniform float star_max_size_px = 1.8;
uniform float twinkle_speed = 1.1;
uniform float twinkle_amount = 0.4;
uniform float vignette_strength = 0.16;
uniform float seed = 42.0;

float hash12(vec2 p) {
	vec3 p3 = fract(vec3(p.xyx) * 0.1031);
	p3 += dot(p3, p3.yzx + 33.33);
	return fract((p3.x + p3.y) * p3.z);
}

// 一层星星:网格哈希定位 + 1/d 软光点 + 时间闪烁
vec3 star_layer(vec2 px, float cell, float max_size, float dens, float gain) {
	vec2 grid = px / cell;
	vec2 cell_id = floor(grid);
	vec2 f = fract(grid);
	float h = hash12(cell_id + seed);
	if (h <= 1.0 - dens) {
		return vec3(0.0);
	}
	vec2 star_pos = vec2(hash12(cell_id + 17.17), hash12(cell_id + 91.7));
	float d = length(f - star_pos) * cell;
	float h2 = hash12(cell_id + 47.3);
	float size = mix(0.4, max_size, h2 * h2);
	float tw = 1.0 - twinkle_amount * (0.5 + 0.5 * sin(TIME * twinkle_speed * (0.5 + h2) + h * 6.28318));
	float star = clamp(size / max(d, 0.001), 0.0, 1.0);
	vec3 tint = mix(star_color, bright_star_color, step(0.92, h2));
	return tint * star * tw * gain * (0.4 + 0.6 * h2);
}

void fragment() {
	vec2 px = SCREEN_UV / SCREEN_PIXEL_SIZE;

	// 深空渐变 + 暗角(中心略上移,构图重心)
	vec3 col = mix(bg_bottom, bg_top, SCREEN_UV.y);
	float vig = 1.0 - vignette_strength * smoothstep(0.35, 0.75, length(SCREEN_UV - vec2(0.5, 0.42)));
	col *= vig;

	// 双层星:细密底星 + 稀疏亮星
	col += star_layer(px, cell_size_px, star_max_size_px, density, 1.0);
	col += star_layer(px, cell_size_px * 2.6, star_max_size_px * 2.0, density * 0.25, 1.4);

	COLOR = vec4(col, 1.0);
}
