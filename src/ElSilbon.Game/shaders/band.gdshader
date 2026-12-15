shader_type canvas_item;
uniform int edge;
uniform float light;
uniform float shown;
uniform float drift;
uniform float toward; // His bearing: 0 ahead, 1 or -1 behind, positive to the right.
uniform vec2 size = vec2(1920.0, 28.0);

void fragment() {
	float along = edge == 0 ? UV.x * size.x : UV.y * size.y;
	// The band runs from behind on the left, over the top, to behind on the right.
	float here = edge == 0 ? (UV.x - 0.5) * 0.667 : (edge == 2 ? 1.0 : -1.0) * (0.333 + UV.y * 0.667);
	float away = abs(here - toward);
	away = min(away, 2.0 - away);
	float focus = exp(-away * away / 0.05);
	float at = mod(along + drift, 40.0);
	vec3 stripe = at < 10.0 ? vec3(0.89, 0.34, 0.18) : at < 20.0 ? vec3(0.95, 0.71, 0.24) : at < 30.0 ? vec3(0.17, 0.6, 0.72) : vec3(0.3, 0.38, 0.85);
	float line = step(mod(at, 10.0), 4.0 + 3.0 * focus);
	vec3 ground = vec3(0.03, 0.05, 0.11);
	COLOR = vec4(mix(ground, stripe, line * light * (0.22 + 0.78 * focus)), shown);
}
