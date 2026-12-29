shader_type spatial;
render_mode unshaded, fog_disabled, shadows_disabled, cull_disabled, depth_draw_never;
uniform sampler2D picture : source_color, filter_linear_mipmap, repeat_enable;
uniform vec3 moon_direction;
global uniform vec3 haze : source_color;
global uniform float moonlight;
global uniform float rain;
global uniform float flash;
varying vec3 at;

void vertex() { at = VERTEX; }

void fragment() {
	vec3 paint = texture(picture, UV).rgb * mix(0.62, 0.95, UV.y);
	// The far forest takes the color of the mist, so distant plants melt into it.
	paint = mix(paint, haze, smoothstep(0.885, 0.925, UV.y) * 0.8);
	float near_moon = max(0.0, dot(normalize(at), normalize(moon_direction)));
	paint += vec3(0.42, 0.52, 0.68) * pow(near_moon, 90.0) * 0.55 + vec3(0.2, 0.28, 0.42) * pow(near_moon, 14.0) * 0.35;
	// Rain clouds hide the moon and the stars, and lightning lights them from behind, more on one side.
	paint = mix(paint, haze * (0.42 + 0.25 * UV.y), rain * 0.85);
	paint += vec3(0.16, 0.19, 0.30) * flash * (0.45 + 0.55 * pow(0.5 + 0.5 * sin(UV.x * 6.28318 * 2.0 + 1.0), 2.0));
	ALBEDO = paint * moonlight;
}
