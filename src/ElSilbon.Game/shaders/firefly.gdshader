shader_type spatial;
// A soft glow that wanders and slowly brightens and dims, well under three times a second.
render_mode unshaded, blend_add, fog_disabled, depth_draw_never, shadows_disabled, cull_disabled;
varying float light;

void vertex() {
	float k = INSTANCE_CUSTOM.x * 6.28;
	vec3 foot = MODEL_MATRIX[3].xyz + vec3(sin(TIME * 0.31 + k), 0.4 * sin(TIME * 0.5 + k * 3.0), cos(TIME * 0.27 + k * 2.0)) * 1.2;
	vec4 view = VIEW_MATRIX * vec4(foot, 1.0);
	view.xy += VERTEX.xy * 0.5;
	POSITION = PROJECTION_MATRIX * view;
	light = 0.35 + 0.65 * pow(0.5 + 0.5 * sin(TIME * 1.6 + k * 5.0), 2.0);
	light *= 1.0 - smoothstep(25.0, 60.0, length(view.xyz));
}

void fragment() {
	float r = length(UV - 0.5) * 2.0;
	float core = 1.0 - smoothstep(0.05, 0.14, r);
	float halo = pow(max(0.0, 1.0 - r), 2.5) * 0.45;
	ALBEDO = vec3(0.83, 1.0, 0.42) * (core * 1.6 + halo) * light;
}
