shader_type spatial;
render_mode unshaded, blend_mix, fog_disabled, depth_draw_never, shadows_disabled, cull_disabled;
global uniform vec3 haze : source_color;
global uniform float moonlight;
varying float near_fade;
varying float k;

void vertex() {
	vec3 foot = MODEL_MATRIX[3].xyz;
	k = INSTANCE_CUSTOM.x;
	foot.x += sin(TIME * 0.05 + k * 6.28) * 6.0;
	vec3 to_eye = CAMERA_POSITION_WORLD - foot;
	to_eye.y = 0.0;
	float d = length(to_eye);
	vec3 right = normalize(cross(vec3(0.0, 1.0, 0.0), to_eye));
	vec3 at = foot + right * VERTEX.x * 34.0 + vec3(0.0, VERTEX.y * 5.0, 0.0);
	POSITION = PROJECTION_MATRIX * VIEW_MATRIX * vec4(at, 1.0);
	near_fade = smoothstep(8.0, 25.0, d);
}

void fragment() {
	vec2 p = (UV - 0.5) * 2.0;
	float body = max(0.0, 1.0 - dot(p, p));
	ALBEDO = (haze * 1.25 + vec3(0.01, 0.015, 0.03)) * moonlight;
	ALPHA = body * body * 0.20 * near_fade;
}
