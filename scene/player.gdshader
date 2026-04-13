shader_type spatial;
render_mode unshaded, blend_add;

uniform float progress : hint_range(0.0, 1.0) = 1.0; 
uniform vec4 warna_cincin : source_color = vec4(0.5, 1.0, 0.0, 1.0); // Warna default Hijau
uniform float ketebalan : hint_range(0.0, 0.5) = 0.1;

void fragment() {
    vec2 tengah = UV * 2.0 - 1.0;
    float jarak = length(tengah);

    float cincin = smoothstep(1.0 - ketebalan - 0.05, 1.0 - ketebalan, jarak) - smoothstep(1.0 - 0.05, 1.0, jarak);

    float sudut = (atan(tengah.x, tengah.y) + 3.14159) / (2.0 * 3.14159);

    float potong = step(1.0 - progress, sudut);

    ALBEDO = warna_cincin.rgb;
    ALPHA = cincin * potong * warna_cincin.a;
}