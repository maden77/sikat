# Sikat! — Game APK Menyikat Gigi (Godot 4 + Unity alternatif)

Game edukasi anak 2D portrait untuk HP Android, memakai tiga aset yang sudah
ada di repo:

| Aset | Dipakai sebagai |
|---|---|
| `1798262631936.jpg` | Latar kamar mandi pastel |
| `1798262646963.png` | Maskot pasta gigi (tombol Pasta) |
| `1798262647375.png` | Maskot sikat gigi (karakter pemain) |

**Dua implementasi di repo ini:**

1. **`godot-brush/`** — primary, engine gratis tanpa lisensi, dan bisa di-build
   menjadi `.apk` otomatis lewat GitHub Actions. **Ini jalur yang dipakai sekarang.**
2. **`Assets/`** — versi Unity 2D (dokumentasi di bawah; CI-nya butuh license Unity).

## Konsep permainan (sama di kedua versi)

- 60 detik membersihkan 5 gigi dari kuning kotor menjadi putih.
- Tekan **Pasta** (3 kali pakai) agar busa menyala ~8 detik.
- **Geser/drag** sikat ke gigi selama busa aktif; +100 skor per gigi bersih.
- Skor terbaik tersimpan di perangkat; gelembung busa di ujung sikat.

---

## Jalur utama: Godot 4 (gratis, tanpa lisensi Unity)

### Build APK otomatis (GitHub Actions)

1. Push ke branch `main` (atau jalankan manual tab **Actions → Godot Android APK → Run workflow**).
2. Job `Build Android Debug APK` memakai image `barichello/godot-ci:4.3`,
   membuat debug keystore, mengimpor aset, lalu `--export-release "Android Debug"`.
3. Unduh artifact **`sikat-godot-debug-apk`** → file `Sikat-debug.apk`, siap pasang di HP.

Tidak ada secret license yang dibutuhkan untuk jalur ini.

### Jalankan & build manual di komputer

1. Unduh **Godot 4.3 stable** dari <https://godotengine.org/download> (tanpa instalasi, satu file).
2. Buka Godot → **Import** → pilih `godot-brush/project.godot`.
3. Tekan **F5** untuk bermain.
4. Build APK: **Project → Export → preset "Android Debug"** → **Export Project**.
   Pada pertama kali, Editor Settings → Export → Android diarahkan ke Android SDK
   (command-line tools Android Studio). Detail lengkap: <https://docs.godotengine.org/en/4.3/tutorials/export/exporting_for_android.html>.

### Struktur `godot-brush/`

```
godot-brush/
├─ project.godot              # Konfigurasi: portrait 720x1280, main scene
├─ export_presets.cfg         # Preset Android Debug (keystore debug)
├─ assets/                    # 3 gambar asli (background & 2 maskot)
├─ scenes/main.tscn           # Scene utama (Node2D + Camera2D)
└─ scripts/
   ├─ main.gd                 # State, skor, timer 60 dtk, isi pasta
   ├─ player.gd               # Sikat mengikuti drag sentuhan/mouse
   ├─ paste.gd                # Maskot pasta: slide masuk/keluar & busa aktif
   ├─ tooth.gd                # Gigi: kebersihan, warna, skor
   ├─ bubbles.gd              # Gelembung busa di ujung sikat
   └─ hud.gd                  # Label skor/waktu, tombol, panel menu & hasil
```

### Kontrol

| Aksi | Input |
|---|---|
| Menggerakkan sikat | Sentuh & geser / tahan mouse lalu geser |
| Mengeluarkan pasta | Tombol biru **Pasta (n)** |
| Main ulang | Tombol **Main Lagi** di panel hasil |

---

## Jalur alternatif: Unity 2D (`Assets/`)

Project Unity 2022.3 LTS lengkap di folder `Assets/`, dengan editor builder
**Sikat → Build Main Scene**. CI Unity (`.github/workflows/android-build.yml`)
diatur manual (`workflow_dispatch`) karena aktivasi headless butuh license
Plus/Pro atau secret `UNITY_LICENSE`; lihat `BUILD_APK.md` untuk build manual.

---

## Catatan

- Install Android debug APK: izinkan **Sumber tidak dikenal** saat memasang.
- Untuk rilis Google Play, ganti keystore debug dengan keystore rilis di
  `export_presets.cfg` (jangan commit keystore berisi password).
- Belum ada audio; tambahkan file `.ogg/.wav` ke `godot-brush/assets/audio`
  dan pasang `AudioStreamPlayer` pada `main.gd` bila diinginkan.
