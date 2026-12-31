shader_type spatial;
// He faces the player always, leans slowly from side to side, and stays black until he is almost out of sight.
render_mode unshaded, cull_disabled, fog_disabled, shadows_disabled, depth_draw_always;
// How many times as tall as usual he is.
uniform float grown = 1.0;
// From 0 to 1, how far he bends back from a blow.
uniform float struck = 0.0;
// 1 for a shadow that only looks like him: as blue as the dark between the trees, and without a face.
uniform float shadow = 0.0;
uniform float strength = 1.0;
uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
global uniform vec3 haze : source_color;
global uniform float view_distance;
varying float far;

void vertex() {
	vec3 foot = MODEL_MATRIX[3].xyz;
	vec3 to_eye = CAMERA_POSITION_WORLD - foot;
	to_eye.y = 0.0;
	far = length(to_eye);
	vec3 right = normalize(cross(vec3(0.0, 1.0, 0.0), to_eye));
	float lean = sin(TIME * 1.1) * 0.05 * (1.0 - UV.y);
	// Bent back, he is less tall, and his head goes aside.
	float bend = struck * (1.0 - UV.y) * (1.0 - UV.y);
	vec3 at = foot + (right * (VERTEX.x + lean + 0.7 * bend) + vec3(0.0, VERTEX.y * (1.0 - 0.2 * struck), 0.0)) * grown;
	POSITION = PROJECTION_MATRIX * VIEW_MATRIX * vec4(at, 1.0);
}

void fragment() {
	vec4 paint = texture(picture, UV);
	float gone = smoothstep(0.8, 1.0, far / view_distance);
	vec3 body = mix(paint.rgb, haze * 0.16, shadow);
	ALBEDO = mix(body, haze, gone);
	ALPHA = paint.a * strength * mix(1.0, 0.9, shadow) * (1.0 - smoothstep(0.92, 1.0, far / view_distance));
}
