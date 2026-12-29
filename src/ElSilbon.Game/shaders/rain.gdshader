shader_type canvas_item;
// Rain between the eye and the night: thin slanting strokes, three curtains deep. Words are on a layer above it.
render_mode unshaded;
uniform float rain = 0.0;
uniform float aspect = 1.78;

float chance(vec2 p) {
	p = fract(p * vec2(0.1234, 0.4562));
	p += dot(p, p + 45.32);
	return fract(p.x * p.y);
}

float strokes(vec2 at, float columns, float rows, float speed, float thin) {
	vec2 p = vec2((at.x + at.y * 0.07) * columns, at.y * rows);
	float column = floor(p.x);
	p.y -= TIME * speed + chance(vec2(column, 7.0)) * 19.0;
	float there = step(chance(vec2(column, floor(p.y))), rain * 0.62);
	vec2 cell = fract(p);
	return there * (1.0 - smoothstep(thin * 0.4, thin, abs(cell.x - 0.5))) * smoothstep(0.0, 0.55, cell.y) * (1.0 - smoothstep(0.8, 1.0, cell.y));
}

void fragment() {
	vec2 at = vec2(UV.x * aspect, UV.y);
	float all = strokes(at, 26.0, 2.6, 6.4, 0.055) * 0.34 + strokes(at + 3.1, 55.0, 4.2, 8.2, 0.10) * 0.24 + strokes(at + 7.7, 110.0, 7.0, 10.5, 0.2) * 0.15;
	// A thin gray veil lies over everything.
	COLOR = vec4(0.62, 0.74, 0.92, min(0.5, all + 0.05 * rain));
}
