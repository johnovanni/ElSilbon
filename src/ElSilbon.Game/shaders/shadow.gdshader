shader_type spatial;
// A soft dark patch on the ground, under a dog.
render_mode unshaded, blend_mix, cull_disabled, fog_disabled, depth_draw_never, shadows_disabled;
global uniform float view_distance;
varying float far;

void vertex() { far = distance((MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz, CAMERA_POSITION_WORLD); }

void fragment() {
	float r = length(UV - 0.5) * 2.0;
	ALBEDO = vec3(0.01, 0.015, 0.04);
	ALPHA = (1.0 - smoothstep(0.35, 1.0, r)) * 0.6 * (1.0 - smoothstep(0.2, 0.6, far / view_distance));
}
