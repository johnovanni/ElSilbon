shader_type spatial;
// Brushed ground or road, fading into the night. Wheel ruts are drawn when asked for.
render_mode unshaded, fog_disabled, shadows_disabled, cull_disabled;

uniform sampler2D picture : source_color, filter_linear_mipmap_anisotropic, repeat_enable;
uniform float tile = 6.0;
uniform float brightness = 1.0;
uniform float ruts = 0.0;
uniform float rut_light = 0.62;
global uniform vec3 haze : source_color;
global uniform float view_distance;
global uniform float moonlight;
global uniform float headlight;
varying vec3 at;
varying vec3 seen;

void vertex() {
	at = (MODEL_MATRIX * vec4(VERTEX, 1.0)).xyz;
	seen = (MODELVIEW_MATRIX * vec4(VERTEX, 1.0)).xyz;
}

void fragment() {
	// On a road, UV.x runs across it from 0 to 1 and UV.y along it in meters.
	vec2 uv = ruts > 0.0 ? vec2(UV.x * ruts / tile, UV.y / tile) : at.xz / tile;
	vec3 paint = texture(picture, uv).rgb * brightness;
	if (ruts > 0.0) {
		float side = abs(abs(UV.x - 0.5) - 0.19);
		paint *= mix(rut_light, 1.0, smoothstep(0.02, 0.05, side));
		float edge = min(UV.x, 1.0 - UV.x) + (texture(picture, uv * 0.7).g - 0.3) * 0.12;
		if (edge < 0.03) discard;
	}
	float mist = smoothstep(0.12, 1.0, distance(at, CAMERA_POSITION_WORLD) / view_distance);
	ALBEDO = moonlight * mix(paint, haze, mist);
	// The motorcycle's lamp.
	float ahead = max(0.5, -seen.z);
	float lit = headlight * step(0.5, -seen.z) * (1.0 - smoothstep(0.16, 0.42, abs(seen.x) / ahead)) * smoothstep(1.0, 7.0, ahead) * (1.0 - smoothstep(25.0, 150.0, ahead));
	ALBEDO += paint * vec3(1.0, 0.8, 0.48) * lit * 2.6;
}
