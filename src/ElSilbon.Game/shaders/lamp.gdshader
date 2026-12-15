shader_type spatial;
render_mode unshaded, blend_add, fog_disabled, depth_draw_never, shadows_disabled, cull_disabled;
uniform float size = 5.0;
global uniform float view_distance;
varying float strength;

void vertex() {
	vec4 view = VIEW_MATRIX * vec4(MODEL_MATRIX[3].xyz, 1.0);
	strength = 1.0 - smoothstep(0.5, 1.1, length(view.xyz) / view_distance);
	view.xy += VERTEX.xy * size;
	POSITION = PROJECTION_MATRIX * view;
}

void fragment() {
	float r = length(UV - 0.5) * 2.0;
	float core = 1.0 - smoothstep(0.03, 0.07, r);
	ALBEDO = vec3(1.0, 0.72, 0.32) * (core * 1.4 + pow(max(0.0, 1.0 - r), 3.0) * 0.55) * strength;
}
