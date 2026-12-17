shader_type spatial;
// The river at night: dark, drawn in long strokes that move with it, with the moon broken up on them. UV.x runs across it from 0 to 1, UV.y along it in meters.
render_mode unshaded, fog_disabled, shadows_disabled, cull_disabled;

uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform float wide = 14.0;
global uniform vec3 haze : source_color;
global uniform float view_distance;
global uniform float moonlight;
varying vec3 at;

void vertex() {
	at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	float across = UV.x * wide;
	// The middle runs faster than the edges.
	float runs = TIME * 0.55;
	float bank = min(UV.x, 1.0 - UV.x) * wide;
	// The brushed ground, stretched long, is the water's strokes. Its green goes from 0.012 to 0.056.
	float near_one = smoothstep(0.012, 0.05, texture(picture, vec2((UV.y - runs) / 26.0, across / 7.0)).g);
	float other = smoothstep(0.012, 0.05, texture(picture, vec2((UV.y - runs * 1.6) / 17.0 + 0.37, across / 4.3 + 0.4)).g);
	if (bank + (near_one - 0.5) * 0.9 < 0.4) discard;
	float wave = near_one * 0.55 + other * 0.45;
	vec3 paint = mix(vec3(0.010, 0.026, 0.085), vec3(0.055, 0.135, 0.30), smoothstep(0.1, 0.75, wave));
	// Seen flat, water gives back the sky.
	float flatly = 1.0 - clamp(abs(normalize(CAMERA_POSITION_WORLD - at).y) * 4.0, 0.0, 1.0);
	paint = mix(paint, vec3(0.11, 0.21, 0.42), 0.35 * flatly);
	float glint = smoothstep(0.62, 0.86, wave);
	paint += vec3(0.30, 0.38, 0.50) * glint * (0.45 + 0.55 * flatly);
	// A wet dark edge of mud.
	paint = mix(vec3(0.05, 0.045, 0.06), paint, smoothstep(0.35, 1.3, bank));
	float mist = smoothstep(0.12, 1.0, distance(at, CAMERA_POSITION_WORLD) / view_distance);
	ALBEDO = moonlight * mix(paint, haze, mist);
}
