shader_type canvas_item;
// Drunkenness over the finished scene. Words are drawn on a layer above this and stay sharp.
uniform sampler2D scene : hint_screen_texture, filter_linear_mipmap, repeat_disable;
uniform float soft = 0.0;
uniform float ghost = 0.0;
uniform float color_left = 1.0;

void fragment() {
	vec3 c = textureLod(scene, SCREEN_UV, soft).rgb;
	if (ghost > 0.0) {
		vec2 away = vec2(0.018 + 0.010 * sin(TIME * 0.7), 0.005 * sin(TIME * 0.5)) * ghost;
		c = mix(c, textureLod(scene, SCREEN_UV + away, soft).rgb, 0.42 * ghost);
	}
	float gray = dot(c, vec3(0.3, 0.59, 0.11));
	COLOR = vec4(mix(vec3(gray), c, color_left), 1.0);
}
