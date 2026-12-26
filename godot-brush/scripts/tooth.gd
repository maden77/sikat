extends Area2D

## Satu gigi: kebersihan naik saat ujung sikat menyentuhnya,
## sambil pasta aktif dan sedang menyikat.

const DIRTY := Color(0.93, 0.85, 0.52)
const CLEAN := Color.WHITE
const RATE := 0.35

var TOOTH_POINTS := PackedVector2Array([
	Vector2(-22, -34), Vector2(22, -34), Vector2(27, -16),
	Vector2(25, 8), Vector2(16, 22), Vector2(13, 42),
	Vector2(5, 44), Vector2(0, 26), Vector2(-5, 44),
	Vector2(-13, 42), Vector2(-16, 22), Vector2(-25, 8),
	Vector2(-27, -16)
])

var main: Node2D
var clean := 0.0
var done := false
var poly: Polygon2D

func setup(pos: Vector2, m: Node2D) -> void:
	main = m
	position = pos
	monitoring = true
	monitorable = true

	var col := CollisionShape2D.new()
	var rect := RectangleShape2D.new()
	rect.size = Vector2(60, 80)
	col.shape = rect
	add_child(col)

	poly = Polygon2D.new()
	poly.polygon = TOOTH_POINTS
	add_child(poly)
	apply_color()

func reset_tooth() -> void:
	clean = 0.0
	done = false
	apply_color()

func apply_color() -> void:
	if poly:
		poly.modulate = DIRTY.lerp(CLEAN, clean)

func tick(delta: float, tip: Area2D, brushing: bool, paste_on: bool) -> void:
	if done or not paste_on or not brushing or tip == null:
		return
	if tip.get_overlapping_areas().has(self):
		clean = min(clean + RATE * delta, 1.0)
		apply_color()
		if clean >= 1.0:
			done = true
			main.add_score(100)
			main.bubbles.burst(global_position)
