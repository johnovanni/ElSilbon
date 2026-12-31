shader_type spatial;
render_mode unshaded, fog_disabled, shadows_disabled, cull_disabled, depth_draw_never;
uniform sampler2D picture : source_color, filter_linear_mipmap, repeat_enable;
uniform vec3 moon_direction;
// Where lightning strikes. The sky is lit most there.
uniform vec3 bolt_direction = vec3(0.0, 0.0, -1.0);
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
	// Rain clouds hide the moon and the stars, and lightning lights them from behind, most where it strikes.
	paint = mix(paint, haze * (0.42 + 0.25 * UV.y), rain * 0.85);
	float near_bolt = max(0.0, dot(normalize(vec3(at.x, at.y * 0.6, at.z)), bolt_direction));
	float clouds = 0.72 + 0.56 * texture(picture, UV * vec2(1.0, 0.8) + vec2(0.37, 0.0)).b;
	ALBEDO = paint * moonlight + vec3(0.50, 0.58, 0.82) * flash * clouds * (0.16 + 0.84 * pow(near_bolt, 5.0));
}
