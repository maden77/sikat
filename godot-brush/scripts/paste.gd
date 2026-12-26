extends Node2D

## Maskot pasta gigi: meluncur keluar saat tombol Pasta ditekan,
## menyalakan status busa, lalu kembali sembunyi saat busa habis.

var main: Node2D
var rest := Vector2(620, 330)
var off_pos := Vector2(960, 200)
var _tween: Tween

func setup(m: Node2D, tex: Texture2D) -> void:
	main = m
	var sprite := Sprite2D.new()
	sprite.texture = tex
	sprite.scale = Vector2(0.085, 0.085)
	add_child(sprite)
	position = off_pos
	main.paste_changed.connect(_on_paste_changed)

func try_squeeze() -> void:
	if main.state != main.State.PLAYING:
		return
	if main.consume_charge():
		main.set_paste_active(true)

func _on_paste_changed(_charges: int, active: bool) -> void:
	slide(rest if active else off_pos)

func slide(to: Vector2) -> void:
	if _tween:
		_tween.kill()
	_tween = create_tween()
	_tween.tween_property(self, "position", to, 0.4)
