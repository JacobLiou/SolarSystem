shader_type canvas_item;
render_mode blend_add;

// 行星:核心圆盘 + 双层柔光(与行星颜色一致)
// 核心轻度过驱动(HDR)触发微泛光;参数由 planets.json + theme.json 注入

uniform vec3 core_color : source_color = vec3(0.8);
uniform float core_radius_px = 6.0;
uniform float glow_diameter_px = 48.0;
uniform float glow_intensity = 0.8;
uniform float hdr_boost = 1.6;

void fragment() {
	float dist = length(UV - 0.5) * glow_diameter_px;

	float core = 1.0 - smoothstep(core_radius_px * 0.75, core_radius_px, dist);
	float glow = exp(-dist / (core_radius_px * 1.6))
		+ 0.35 * exp(-dist / (core_radius_px * 3.0));

	vec3 col = core_color * (core * hdr_boost + glow * glow_intensity);
	COLOR = vec4(col, 1.0);
}
