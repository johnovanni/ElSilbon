shader_type spatial;
// An upright painted card that turns to face the player, sways a little and fades into the night.
render_mode unshaded, cull_disabled, fog_disabled, shadows_disabled;

uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_disable;
uniform float aspect = 1.0;
global uniform vec3 haze : source_color;
global uniform float view_distance;
global uniform float moonlight;
global uniform float headlight;
varying float far;
varying float lit;
varying float shade;

// The motorcycle's lamp: a cone straight ahead, up to 150 meters.
float beam(vec3 at, mat4 view) {
	vec3 v = (view * vec4(at, 1.0)).xyz;
	float ahead = max(0.5, -v.z);
	return headlight * step(0.5, -v.z) * (1.0 - smoothstep(0.16, 0.42, abs(v.x) / ahead)) * smoothstep(1.0, 7.0, ahead) * (1.0 - smoothstep(25.0, 150.0, ahead));
}

void vertex() {
	vec3 foot = MODEL_MATRIX[3].xyz;
	vec3 to_eye = CAMERA_POSITION_WORLD - foot;
	to_eye.y = 0.0;
	far = length(to_eye);
	vec3 right = normalize(cross(vec3(0.0, 1.0, 0.0), to_eye));
	float tall = INSTANCE_CUSTOM.x;
	float sway = sin(TIME * 0.8 + foot.x * 0.7 + foot.z) * 0.025 * (1.0 - UV.y) * tall;
	vec3 at = foot + right * (VERTEX.x * tall * aspect * INSTANCE_CUSTOM.y + sway) + vec3(0.0, VERTEX.y * tall, 0.0);
	lit = beam(at, VIEW_MATRIX);
	POSITION = PROJECTION_MATRIX * VIEW_MATRIX * vec4(at, 1.0);
	shade = INSTANCE_CUSTOM.z * mix(1.0, 0.45, UV.y * UV.y);
}

void fragment() {
	vec4 paint = texture(picture, UV);
	if (paint.a < 0.4) discard;
	float mist = smoothstep(0.12, 1.0, far / view_distance);
	ALBEDO = moonlight * mix(paint.rgb * shade, haze, mist) + paint.rgb * vec3(1.0, 0.84, 0.56) * lit * 1.5;
}
