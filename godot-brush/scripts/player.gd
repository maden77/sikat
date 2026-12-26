extends Node2D

## Karakter sikat gigi: mengikuti sentuhan / mouse saat ditekan (drag).

const SMOOTH := 12.0

var main: Node2D
var tip: Area2D
var dragging := false
var target := Vector2(360, 1010)

func setup(m: Node2D, tex: Texture2D) -> void:
	main = m
	var sprite := Sprite2D.new()
	sprite.texture = tex
	sprite.scale = Vector2(0.085, 0.085)
	add_child(sprite)

	tip = Area2D.new()
	tip.name = "Tip"
	tip.monitoring = true
	tip.monitorable = true
	var col := CollisionShape2D.new()
	var rect := RectangleShape2D.new()
	rect.size = Vector2(70, 70)
	col.shape = rect
	col.position = Vector2(0, -45)
	tip.add_child(col)
	add_child(tip)

	position = target

func _input(event: InputEvent) -> void:
	if main.state != main.State.PLAYING:
		return

	if event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		dragging = event.pressed
		if dragging:
			target = event.position
	elif event is InputEventMouseMotion and dragging:
		target = event.position
	elif event is InputEventScreenTouch:
		if event.index == 0:
			dragging = event.pressed
			if dragging:
				target = event.position
	elif event is InputEventScreenDrag and event.index == 0:
		dragging = true
		target = event.position

func _process(delta: float) -> void:
	if not dragging:
		return
	target.x = clamp(target.x, 50.0, 670.0)
	target.y = clamp(target.y, 120.0, 1220.0)
	position = position.lerp(target, SMOOTH * delta)
	rotation = clamp((target.x - position.x) * 0.01, -0.25, 0.25)
