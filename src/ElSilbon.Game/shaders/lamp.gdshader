shader_type spatial;
render_mode unshaded, blend_add, fog_disabled, depth_draw_never, shadows_disabled, cull_disabled;
uniform float size = 5.0;
// 1 for the flame of a torch, 0 for a small round light.
uniform float flame = 0.0;
uniform vec3 tint : source_color = vec3(1.0, 0.72, 0.32);
// From 0 to 1, how much it swells and fades, as slowly as somebody breathes.
uniform float breathes = 0.0;
global uniform float view_distance;
varying float strength;
varying float seed;

void vertex() {
	vec4 view = VIEW_MATRIX * vec4(MODEL_MATRIX[3].xyz, 1.0);
	seed = MODEL_MATRIX[3].x * 1.7 + MODEL_MATRIX[3].z;
	strength = 1.0 - smoothstep(0.5, 1.1, length(view.xyz) / view_distance);
	view.xy += VERTEX.xy * size;
	POSITION = PROJECTION_MATRIX * view;
}

void fragment() {
	float r = length(UV - 0.5) * 2.0;
	float core = 1.0 - smoothstep(0.03, 0.07, r);
	if (flame > 0.5) {
		// A drop, pointed above, that leans and flickers.
		vec2 p = (UV - 0.5) * size;
		float up = (0.14 - p.y) / 0.62;
		float wide = 0.30 * sqrt(max(0.0, up)) * max(0.0, 1.0 - up);
		float lean = 0.05 * up * (sin(TIME * 6.3 + seed) + 0.6 * sin(TIME * 10.7 + 2.0 * seed));
		core = up > 0.0 && up < 1.0 ? 1.0 - smoothstep(0.5 * wide, wide, abs(p.x + lean)) : 0.0;
		core *= 0.9 + 0.1 * sin(TIME * 8.0 + seed);
	}
	ALBEDO = tint * (1.0 - breathes * (0.5 + 0.5 * sin(TIME * 1.4 + seed))) * (core * 1.4 + pow(max(0.0, 1.0 - r), 3.0) * 0.55) * strength;
}
