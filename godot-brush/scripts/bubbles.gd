extends Node2D

## Gelembung busa di ujung sikat, dan semburan kecil saat gigi selesai bersih.

var player: Node2D
var _timer := 0.0
var _circle := PackedVector2Array()

func setup(p: Node2D) -> void:
	player = p
	for i in 16:
		var a := TAU * float(i) / 16.0
		_circle.append(Vector2(cos(a), sin(a)) * 14.0)

func _process(delta: float) -> void:
	if player == null:
		return
	if not (player.main.state == player.main.State.PLAYING
			and player.dragging
			and player.main.paste_active):
		return
	_timer -= delta
	if _timer <= 0.0:
		_timer = 0.08
		_spawn(player.tip.global_position, 0.22)

func burst(pos: Vector2) -> void:
	for i in 8:
		_spawn(pos, randf_range(0.30, 0.55))

func _spawn(pos: Vector2, scale: float) -> void:
	var b := Node2D.new()
	var poly := Polygon2D.new()
	poly.polygon = _circle
	poly.modulate = Color(0.86, 0.95, 1.0, 0.55)
	b.add_child(poly)
	b.position = pos + Vector2(randf_range(-14, 14), randf_range(-8, 8))
	b.scale = Vector2(scale, scale)
	add_child(b)

	var tw := create_tween().set_parallel(true)
	tw.tween_property(b, "position:y", b.position.y + 80.0, 1.1)
	tw.tween_property(poly, "modulate:a", 0.0, 1.1)
	tw.chain().tween_callback(b.queue_free)
