# Sikat! — Game Unity 2D (Menyikat Gigi)

Game edukasi anak **2D portrait** untuk mobile yang dibangun dari tiga aset yang
sudah ada di repo ini:

| Aset lama | Dipakai sebagai |
|---|---|
| `1798262631936.jpg` → `Assets/Art/bg_bathroom.jpg` | Latar kamar mandi pastel (background) |
| `1798262646963.png` → `Assets/Art/mascot_toothpaste.png` | Maskot pasta gigi (tombol "Pasta") |
| `1798262647375.png` → `Assets/Art/mascot_toothbrush.png` | Maskot sikat gigi (karakter pemain) |

## Konsep permainan

- Selama **60 detik**, bersihkan **5 gigi** yang awalnya kuning kotor sampai putih.
- Tekan tombol **Pasta** (ada 3 kali pakai) agar maskot pasta gigi keluar dan busa aktif.
- **Geser / drag** sikat gigi ke atas gigi sambil busa aktif — gigi perlahan putih.
- Setiap gigi bersih = **+100 skor**. Skor terbaik tersimpan di perangkat (`PlayerPrefs`).
- Gelembung busa muncul di ujung sikat, dan semburan gelembung kecil saat gigi selesai dibersihkan.

## Persyaratan

- **Unity 2022.3 LTS** (disarankan 2022.3.40f1 atau lebih baru; paket 2D Sprite bawaan).
- Tidak perlu paket tambahan; script memakai API bawaan (uGUI, Physics 2D, Input klasik).

## Cara menjalankan

1. Buka **Unity Hub** → **Add** → pilih folder repo `sikat` ini.
2. Tunggu proses impor selesai pertama kali.
3. Di menu editor atas klik **Sikat → Build Main Scene**.
   Script `Assets/Editor/SceneBuilder.cs` akan otomatis:
   - mengimpor ketiga gambar sebagai Sprite,
   - membuat kamera orthografi, latar, 5 gigi, karakter, tombol, dan panel menu/hasil,
   - menyimpan scene ke `Assets/Scenes/Main.unity` dan memasukkannya ke Build Settings.
4. Buka `Assets/Scenes/Main.unity`, lalu tekan tombol **Play**.

> Jika menu **Sikat** tidak muncul: klik menu **Assets → Reimport All** sekali, atau
> tutup-buka ulang project. Pastikan folder `Assets/Editor` berisi `SceneBuilder.cs`.

## Kontrol

| Aksi | Pemain |
|---|---|
| Menggerakkan sikat | Sentuh & geser (touch) / tahan mouse lalu geser |
| Mengeluarkan pasta | Tombol biru **Pasta (n)** di kanan bawah |
| Mulai ulang | Tombol **Main Lagi** di panel hasil |

## Struktur project

```
sikat/
├─ Assets/
│  ├─ Art/                         # Aset gambar yang sudah ada (dipakai game)
│  │  ├─ bg_bathroom.jpg
│  │  ├─ mascot_toothpaste.png
│  │  └─ mascot_toothbrush.png
│  ├─ Scripts/
│  │  ├─ GameManager.cs            # State, skor, waktu, isi pasta, daftar gigi
│  │  ├─ HUDController.cs          # Skor, waktu, bar kebersihan, panel menu & hasil
│  │  ├─ PointerFollower.cs        # Gerak sikat mengikuti sentuhan/mouse
│  │  ├─ ToothpasteController.cs  # Maskot pasta: keluar/masuk & busa aktif
│  │  ├─ BrushableTooth.cs         # Satu gigi: kebersihan, warna, skor
│  │  ├─ ToothSpriteFactory.cs     # Gambar gigi & gelembung dibuat prosedural
│  │  ├─ BubbleSpawner.cs          # Gelembung busa di ujung sikat
│  │  ├─ MascotBob.cs              # Animasi idle naik-turun maskot
│  │  └─ BrushTipMarker.cs         # Penanda collider ujung sikat
│  ├─ Editor/
│  │  └─ SceneBuilder.cs           # Menu Sikat → Build Main Scene
│  └─ Scenes/
│     └─ Main.unity                # Dibuat otomatis oleh SceneBuilder
├─ Packages/manifest.json
└─ ProjectSettings/ProjectVersion.txt
```

## Cara menambah aset baru

1. Salin gambar ke `Assets/Art/`, klik gambar, set **Texture Type = Sprite (2D and UI)**.
2. Buka `Assets/Editor/SceneBuilder.cs`, tambahkan konstanta path dan objek barunya,
   lalu jalankan **Sikat → Build Main Scene** lagi.

## Build APK otomatis (GitHub Actions)

Workflow `.github/workflows/android-build.yml` memakai `game-ci/unity-builder`:
setiap push ke `main` (atau tombol **Run workflow** manual) akan meng-compile
**APK Android** dan menyalinnya sebagai artifact `sikat-android-apk`.

### Secret yang wajib diisi di repo

GitHub repo → **Settings → Secrets and variables → Actions → New repository secret**:

| Secret | Isi | Untuk |
|---|---|---|
| `UNITY_EMAIL` | Email akun Unity | Plus/Pro |
| `UNITY_PASSWORD` | Password akun Unity | Plus/Pro |
| `UNITY_SERIAL` | Serial license Unity | Plus/Pro |
| `UNITY_LICENSE` | Isi lengkap file `.ulf` hasil aktivasi manual | Personal/gratis |

**Jalur Plus/Pro:** isi tiga secret pertama.
**Jalur Personal/gratis:** isi `UNITY_LICENSE` saja:

1. Buka Unity Editor di komputer → **Help → License Management → Add license → Get a personal license** (login Unity).
2. Buat aktivasi manual: **Help → Activate your license → Manual activation** → simpan file `.alf`, unggah ke <https://license.unity3d.com/manual>, unduh file `.ulf`.
3. Buka `.ulf` dengan teks editor, salin seluruh isinya, tempel sebagai secret `UNITY_LICENSE`.

Tanpa salah satu dari pasangan secret di atas, job berhenti di tahap aktivasi license
(dengan pesan *"Missing Unity License File and no Serial was found"*).
APK hasil CI memakai debug signing; untuk rilis ke Play Store tambahkan keystore
sendiri melalui input `androidKeystore*` pada workflow.

**Tanpa mau urus secret?** Ikuti panduan build manual di
[BUILD_APK.md](BUILD_APK.md) — APK dibuat langsung dari Unity Editor di komputer Anda.

### Alur build

1. `actions/checkout` mengambil source.
2. `game-ci/unity-builder` membuka Unity 2022.3.40f1 di Linux runner.
3. Method `Sikat.EditorTools.CiBuilder.PerformBuild` merakit scene otomatis
   (`SceneBuilder`) lalu memanggil `BuildPipeline.BuildPlayer` ke `Builds/Android/sikat.apk`.
4. APK di-upload lewat `actions/upload-artifact`.

## Catatan

- Belum ada file audio (tidak ada aset suara di repo); cukup tambahkan `.wav/.mp3`
  ke `Assets/Art/Audio` dan pasang `AudioSource` pada `GameManager` bila ingin efek suara.
- Project diset portrait 1080×1920 untuk HP; panel UI memakai `CanvasScaler`
  `Scale With Screen Size`.
