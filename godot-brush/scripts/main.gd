extends Node2D

## Pengelola utama permainan: state, skor, waktu, isi pasta, daftar gigi.

enum State { MENU, PLAYING, FINISHED }

var state := State.MENU
var score := 0
var time_left := 60.0
var paste_charges := 3
const MAX_CHARGES := 3
var paste_active := false
var paste_timer := 0.0
const PASTE_DURATION := 8.0

var teeth: Array = []
var best := 0
var player: Node2D
var paste: Node2D
var bubbles: Node2D

signal score_changed(value: int)
signal time_changed(value: float)
signal state_changed(value: int)
signal paste_changed(charges: int, active: bool)

func _ready() -> void:
	var cfg := ConfigFile.new()
	cfg.load("user://save.cfg")
	best = int(cfg.get_value("score", "best", 0))
	_build_world()
	_build_hud()

func _build_world() -> void:
	# Latar kamar mandi menutupi layar.
	var bg := Sprite2D.new()
	bg.texture = load("res://assets/bg_bathroom.jpg")
	bg.position = Vector2(360, 640)
	var ts: Vector2 = bg.texture.get_size()
	var cover: float = maxf(720.0 / ts.x, 1280.0 / ts.y)
	bg.scale = Vector2(cover, cover)
	add_child(bg)

	# Karakter sikat gigi (pemain).
	player = Node2D.new()
	player.set_script(load("res://scripts/player.gd"))
	add_child(player)
	player.setup(self, load("res://assets/mascot_toothbrush.png"))

	# Maskot pasta gigi.
	paste = Node2D.new()
	paste.set_script(load("res://scripts/paste.gd"))
	add_child(paste)
	paste.setup(self, load("res://assets/mascot_toothpaste.png"))

	# Lima gigi yang bisa disikat.
	var teeth_root := Node2D.new()
	teeth_root.name = "Teeth"
	add_child(teeth_root)
	for i in 5:
		var t := Area2D.new()
		t.set_script(load("res://scripts/tooth.gd"))
		teeth_root.add_child(t)
		t.setup(Vector2(180.0 + i * 90.0, 780.0), self)
		teeth.append(t)

	# Gelembung busa.
	bubbles = Node2D.new()
	bubbles.set_script(load("res://scripts/bubbles.gd"))
	add_child(bubbles)
	bubbles.setup(player)

func _build_hud() -> void:
	var hud := CanvasLayer.new()
	hud.set_script(load("res://scripts/hud.gd"))
	add_child(hud)
	hud.setup(self)

func _process(delta: float) -> void:
	if state != State.PLAYING:
		return

	time_left -= delta
	time_changed.emit(time_left)
	if time_left <= 0.0:
		time_left = 0.0
		finish_game()
		return

	if paste_active:
		paste_timer -= delta
		if paste_timer <= 0.0:
			set_paste_active(false)

	for t in teeth:
		t.tick(delta, player.tip, player.dragging, paste_active)

func start_game() -> void:
	score = 0
	time_left = 60.0
	paste_charges = MAX_CHARGES
	set_paste_active(false)
	for t in teeth:
		t.reset_tooth()
	state = State.PLAYING
	state_changed.emit(state)
	score_changed.emit(score)
	time_changed.emit(time_left)
	paste_changed.emit(paste_charges, paste_active)

func finish_game() -> void:
	state = State.FINISHED
	set_paste_active(false)
	if score > best:
		best = score
		var cfg := ConfigFile.new()
		cfg.set_value("score", "best", best)
		cfg.save("user://save.cfg")
	state_changed.emit(state)

func add_score(n: int) -> void:
	if state != State.PLAYING:
		return
	score += n
	score_changed.emit(score)

func consume_charge() -> bool:
	if paste_charges <= 0:
		return false
	paste_charges -= 1
	paste_changed.emit(paste_charges, paste_active)
	return true

func set_paste_active(a: bool) -> void:
	paste_active = a
	if a:
		paste_timer = PASTE_DURATION
	paste_changed.emit(paste_charges, a)

func average_clean() -> float:
	if teeth.is_empty():
		return 0.0
	var s := 0.0
	for t in teeth:
		s += t.clean
	return s / float(teeth.size())
