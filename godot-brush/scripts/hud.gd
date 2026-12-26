extends CanvasLayer

## Antarmuka: skor, waktu, bar kebersihan, tombol pasta, panel menu & hasil.

var main: Node2D
var score_label: Label
var time_label: Label
var clean_fill: ColorRect
var paste_button: Button
var paste_hint: Label
var menu_panel: ColorRect
var finish_panel: ColorRect
var result_label: Label
var best_label: Label
var start_button: Button
var again_button: Button

func setup(m: Node2D) -> void:
	main = m
	_build()
	main.score_changed.connect(_on_score)
	main.time_changed.connect(_on_time)
	main.state_changed.connect(_on_state)
	main.paste_changed.connect(_on_paste)
	_on_state(main.state)
	_on_score(main.score)
	_on_paste(main.paste_charges, main.paste_active)

func _build() -> void:
	score_label = _label("Skor: 0", Vector2(24, 24), 32)
	score_label.size = Vector2(260, 48)

	time_label = _label("Waktu: 60", Vector2(230, 24), 32)
	time_label.size = Vector2(260, 48)
	time_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER

	var clean_bg := ColorRect.new()
	clean_bg.position = Vector2(24, 84)
	clean_bg.size = Vector2(380, 34)
	clean_bg.color = Color(1, 1, 1, 0.65)
	clean_bg.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(clean_bg)

	clean_fill = ColorRect.new()
	clean_fill.position = Vector2(30, 89)
	clean_fill.size = Vector2(0, 24)
	clean_fill.color = Color(0.45, 0.85, 0.70)
	clean_fill.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(clean_fill)

	paste_button = Button.new()
	paste_button.text = "Pasta (3)"
	paste_button.position = Vector2(430, 1080)
	paste_button.size = Vector2(250, 110)
	paste_button.add_theme_font_size_override("font_size", 30)
	paste_button.pressed.connect(_on_paste_pressed)
	add_child(paste_button)

	paste_hint = _label("Ketuk karakter pasta\nlalu sikat gigi!", Vector2(410, 430), 24)
	paste_hint.size = Vector2(260, 80)
	paste_hint.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	paste_hint.visible = false
	add_child(paste_hint)

	menu_panel = ColorRect.new()
	menu_panel.color = Color(1, 1, 1, 0.88)
	menu_panel.set_anchors_preset(Control.PRESET_FULL_RECT)
	add_child(menu_panel)

	var title := _label("SIKAT!", Vector2(0, 430), 72)
	title.size = Vector2(720, 100)
	title.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER

	var sub := _label("Geser sikat mengikuti jari.\nKetuk karakter pasta untuk berbusana,\nlalu sikat gigi sampai putih.", Vector2(40, 560), 26)
	sub.size = Vector2(640, 130)
	sub.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER

	start_button = Button.new()
	start_button.text = "Mulai"
	start_button.position = Vector2(210, 820)
	start_button.size = Vector2(300, 110)
	start_button.add_theme_font_size_override("font_size", 38)
	start_button.pressed.connect(func(): main.start_game())
	add_child(start_button)

	finish_panel = ColorRect.new()
	finish_panel.color = Color(1, 1, 1, 0.92)
	finish_panel.set_anchors_preset(Control.PRESET_FULL_RECT)
	finish_panel.visible = false
	add_child(finish_panel)

	result_label = _label("Skor Akhir: 0", Vector2(0, 520), 44)
	result_label.size = Vector2(720, 70)
	result_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	result_label.visible = false

	best_label = _label("Skor Terbaik: 0", Vector2(0, 600), 28)
	best_label.size = Vector2(720, 50)
	best_label.horizontal_alignment = HORIZONTAL_ALIGNMENT_CENTER
	best_label.visible = false

	again_button = Button.new()
	again_button.text = "Main Lagi"
	again_button.position = Vector2(210, 820)
	again_button.size = Vector2(300, 110)
	again_button.add_theme_font_size_override("font_size", 34)
	again_button.pressed.connect(func(): main.start_game())
	again_button.visible = false
	add_child(again_button)

func _label(text: String, pos: Vector2, size: int) -> Label:
	var l := Label.new()
	l.text = text
	l.position = pos
	l.add_theme_font_size_override("font_size", size)
	l.mouse_filter = Control.MOUSE_FILTER_IGNORE
	add_child(l)
	return l

func _process(_delta: float) -> void:
	if clean_fill and main:
		clean_fill.size.x = 360.0 * main.average_clean()

func _on_score(v: int) -> void:
	score_label.text = "Skor: %d" % v

func _on_time(v: float) -> void:
	time_label.text = "Waktu: %d" % ceili(v)

func _on_paste(charges: int, _active: bool) -> void:
	paste_button.text = "Pasta (%d)" % charges
	paste_button.disabled = charges <= 0 or main.state != main.State.PLAYING

func _on_state(_s: int) -> void:
	menu_panel.visible = main.state == main.State.MENU
	finish_panel.visible = main.state == main.State.FINISHED
	start_button.visible = main.state == main.State.MENU
	again_button.visible = main.state == main.State.FINISHED
	result_label.visible = main.state == main.State.FINISHED
	best_label.visible = main.state == main.State.FINISHED
	paste_button.visible = main.state == main.State.PLAYING
	paste_hint.visible = main.state == main.State.PLAYING
	if main.state == main.State.FINISHED:
		result_label.text = "Skor Akhir: %d" % main.score
		best_label.text = "Skor Terbaik: %d" % main.best

func _on_paste_pressed() -> void:
	main.paste.try_squeeze()
