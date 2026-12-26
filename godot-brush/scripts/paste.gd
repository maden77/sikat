extends Node2D

## Maskot pasta gigi (karakter kedua): bisa ditapuk langsung.
## Tap pada saat bermain = menekan pasta, mengaktifkan busa selama 8 detik.

var main: Node2D
var rest := Vector2(610, 300)
var active_pos := Vector2(610, 392)
var tap_radius := 125.0
var _tween: Tween

func setup(m: Node2D, tex: Texture2D) -> void:
	main = m
	var sprite := Sprite2D.new()
	sprite.texture = tex
	sprite.scale = Vector2(0.085, 0.085)
	add_child(sprite)
	position = rest
	main.paste_changed.connect(_on_paste_changed)

func _input(event: InputEvent) -> void:
	if main.state != main.State.PLAYING:
		return
	var pressed: bool
	var p := Vector2.ZERO
	if event is InputEventScreenTouch:
		pressed = event.pressed and event.index == 0
		p = event.position
	elif event is InputEventMouseButton and event.button_index == MOUSE_BUTTON_LEFT:
		pressed = event.pressed
		p = event.position
	else:
		return
	if not pressed:
		return
	if position.distance_to(p) <= tap_radius:
		try_squeeze()
		bounce()

func try_squeeze() -> void:
	if main.state != main.State.PLAYING:
		return
	if main.consume_charge():
		main.set_paste_active(true)
	else:
		shake()

func bounce() -> void:
	if _tween:
		_tween.kill()
	_tween = create_tween().set_parallel(true)
	_tween.tween_property(self, "scale", Vector2(0.095, 0.075), 0.09)
	_tween.tween_property(self, "scale", Vector2(0.085, 0.085), 0.16)

func shake() -> void:
	if _tween:
		_tween.kill()
	_tween = create_tween().set_parallel(true)
	_tween.tween_property(self, "position:x", position.x - 10.0, 0.06)
	_tween.tween_property(self, "position:x", position.x + 8.0, 0.06)
	_tween.tween_property(self, "position:x", position.x, 0.06)

func _on_paste_changed(_charges: int, on: bool) -> void:
	slide(active_pos if on else rest)

func slide(to: Vector2) -> void:
	if _tween:
		_tween.kill()
	_tween = create_tween()
	_tween.tween_property(self, "position", to, 0.35)
