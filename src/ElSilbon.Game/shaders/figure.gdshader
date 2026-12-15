shader_type spatial;
// A dog, or something to pick up: a painted card that faces the player. It keeps more of its color than the plants, so it is noticed.
render_mode unshaded, cull_disabled, fog_disabled, shadows_disabled;
uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform float mirror = 1.0;
global uniform vec3 haze : source_color;
global uniform float view_distance;
global uniform float moonlight;
varying float far;

void vertex() {
	vec3 foot = MODEL_MATRIX[3].xyz;
	vec3 to_eye = CAMERA_POSITION_WORLD - foot;
	to_eye.y = 0.0;
	far = length(to_eye);
	vec3 right = normalize(cross(vec3(0.0, 1.0, 0.0), to_eye));
	vec3 at = foot + right * VERTEX.x * mirror + vec3(0.0, VERTEX.y, 0.0);
	POSITION = PROJECTION_MATRIX * VIEW_MATRIX * vec4(at, 1.0);
}

void fragment() {
	vec4 paint = texture(picture, UV);
	if (paint.a < 0.4) discard;
	ALBEDO = mix(1.0, moonlight, 0.5) * mix(paint.rgb, haze, smoothstep(0.2, 1.0, far / view_distance));
}
