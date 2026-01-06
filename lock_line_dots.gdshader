shader_type canvas_item;
uniform vec2 dot_size = vec2(1.0, 1.0);
uniform vec2 spacing  = vec2(4.0, 4.0);   // distance between dots
uniform vec4 dot_color : source_color = vec4(1.0);

void vertex() {
	// Called for every vertex the material is visible on.
}

void fragment() {
    // Convert fragment position to screen pixels
    vec2 screen_uv = SCREEN_UV * vec2(8, 4);

    // Quantize to dot grid
    vec2 cell = mod(screen_uv, spacing);

    // Check if inside the dot
    if (cell.x < dot_size.x && cell.y < dot_size.y) {
        COLOR = dot_color;
    } else {
        discard;
    }
}

//void light() {
	// Called for every pixel for every light affecting the CanvasItem.
	// Uncomment to replace the default light processing function with this one.
//}
