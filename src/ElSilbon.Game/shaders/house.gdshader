shader_type spatial;
// One side of a house. The color of its corners says how much moonlight it gets. Lamplight in it is as bright on every side, and shines a little through the mist.
render_mode unshaded, cull_disabled, fog_disabled, shadows_disabled;
uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
global uniform vec3 haze : source_color;
global uniform float view_distance;
varying float far;

void vertex() { far = distance((MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz, CAMERA_POSITION_WORLD); }

void fragment() {
	vec4 paint = texture(picture, UV);
	if (paint.a < 0.4) discard;
	float light = smoothstep(0.75, 0.95, paint.r) * (1.0 - smoothstep(0.1, 0.35, paint.b));
	float mist = smoothstep(0.12, 1.0, far / view_distance) * mix(1.0, 0.6, light);
	ALBEDO = mix(paint.rgb * mix(COLOR.r, 1.0, light), haze, mist);
}
