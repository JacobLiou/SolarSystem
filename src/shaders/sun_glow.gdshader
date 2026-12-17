shader_type canvas_item;
render_mode blend_add;

// 太阳:核心圆盘 + 三层径向光晕 + 脉动呼吸(叠加混合,光是加出来的)
// 核心输出 HDR(>1.0)值触发 WorldEnvironment 的 glow(需要 hdr_2d)
// 参数由 planets.json(sun 段)+ theme.json(sun 段)注入

uniform vec3 core_color : source_color = vec3(1.0, 0.812, 0.478);
uniform vec3 glow_color : source_color = vec3(1.0, 0.561, 0.235);
uniform float core_radius_px = 26.0;
uniform float glow_diameter_px = 340.0;
uniform float pulse_period_sec = 4.5;
uniform float pulse_amount = 0.09;
uniform float hdr_boost = 2.0;

void fragment() {
	// 距太阳中心的像素距离(quad 为 glow_diameter_px 见方)
	float dist = length(UV - 0.5) * glow_diameter_px;

	// 脉动:只作用于光晕,核心稳定
	float pulse = 1.0 + pulse_amount * sin(6.28318 * TIME / pulse_period_sec);

	// 核心:软边圆盘,超出核心半径即衰减
	float core = 1.0 - smoothstep(core_radius_px * 0.72, core_radius_px, dist);

	// 三层光晕:紧贴内晕 / 中层 / 外晕(指数衰减,叠加混合自然融合)
	float glow_inner = exp(-dist / (core_radius_px * 1.4));
	float glow_mid = exp(-dist / (core_radius_px * 3.2)) * 0.5;
	float glow_outer = exp(-dist / (core_radius_px * 6.5)) * 0.18;
	float glow = (glow_inner + glow_mid + glow_outer) * pulse;

	vec3 col = core_color * core * hdr_boost + glow_color * glow;
	COLOR = vec4(col, 1.0);
}
