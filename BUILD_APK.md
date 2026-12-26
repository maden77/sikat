# Panduan Build APK Manual (Unity Personal / Gratis)

Unity license **Personal** tidak bisa aktivasi serial di GitHub Actions, jadi
cara paling cepat untuk menghasilkan file `.apk` adalah build lewat Unity Editor
di komputer Anda. Workflow Actions (`android-build.yml`) tetap disimpan dan bisa
dipakai dengan Plus/Pro, atau dengan license Personal lewat secret `UNITY_LICENSE`
(file `.ulf` hasil aktivasi manual — lihat bagian CI di `README.md`).

## 1. Prasyarat di komputer

- **Unity Hub**: <https://unity.com/download>
- **Unity Editor 2022.3.40f1** (versi lain 2022.3 LTS juga boleh).
  Saat instalasi, pada module centang:
  - **Android Build Support**
  - Android SDK & NDK Tools
  - OpenJDK
- (Opsional) HP Android untuk mencoba langsung APK.

## 2. Buka project

1. Unity Hub → **Add** → pilih folder `sikat` ini.
2. Tunggu proses impor selesai (folder `Library` dibuat otomatis, diabaikan git).
3. Buka project.

## 3. Buat scene game

1. Di menu atas klik **Sikat → Build Main Scene**.
2. Unity membuat `Assets/Scenes/Main.unity` lengkap dengan kamera, latar, gigi,
   karakter sikat & pasta, tombol, dan panel.
3. Buka `Assets/Scenes/Main.unity` dan tekan **Play** untuk tes dulu.

## 4. Pengaturan Build Android

1. **File → Build Settings**.
2. Pilih platform **Android** → klik **Switch Platform** (tunggu progress).
3. Klik **Player Settings…**:
   - **Resolution and Presentation**: Orientation = **Portrait** (jangan Landscape).
   - **Other Settings → Identification**:
     - Package Name: `com.sikat.game`
     - Version: `1.0.0`
   - **Other Settings → Configuration**:
     - Scripting Backend: **Mono** (paling cepat untuk tes; IL2CPP opsional).
     - Minimum API Level: **Android 7.0 (API 24)** atau lebih tinggi.
4. Kembali ke Build Settings, pastikan **Scenes In Build** memuat `Main`
   (centang). Bila kosong: buka scene-nya dulu lalu **Add Open Scenes**.

## 5. Build APK

1. Klik **Build**.
2. Buat folder `Builds/Android`, beri nama `sikat.apk`, simpan.
3. Unity meng-compile sampai file `sikat.apk` muncul di folder tersebut.

> Untuk tes, Unity memakai debug keystore otomatis, jadi tidak perlu mengisi
> kolom Keystore di Player Settings. Untuk rilis ke Play Store, buat keystore
> sendiri lewat **Keystore Manager**.

## 6. Pasang ke HP

1. Salin `sikat.apk` ke HP (kabel USB / WhatsApp / Google Drive).
2. Buka file-nya, izinkan **Install from unknown sources / Sumber tidak dikenal**
   untuk aplikasi pengelola file.
3. Buka game **Sikat!**, geser sikat, tekan Pasta, bersihkan gigi.

## Troubleshooting

| Masalah | Solusi |
|---|---|
| Build Settings tidak punya platform Android | Instal ulang Editor, centang Android Build Support + SDK/NDK/OpenJDK |
| Scene kosong saat Play | Jalankan **Sikat → Build Main Scene**, pastikan `Main` tercentang di Scenes In Build |
| Error "license not activated" | Login akun Unity Personal di Unity Hub dulu, lalu buka Editor sekali |
| APK tidak terpasang di HP | Aktifkan izin instal aplikasi tidak dikenal; cek Minimum API Level HP Anda |
| Build lama pada pertama kali | Wajar; Unity menyiapkan SDK/NDK dan dependency Android |

## Untuk GitHub Actions nanti (opsional, butuh Plus/Pro)

Bila suatu saat punya license Unity Plus/Pro, isi secret repo
`UNITY_EMAIL`, `UNITY_PASSWORD`, `UNITY_SERIAL` (**Settings → Secrets and
variables → Actions**), lalu jalankan workflow **Build Android APK** dari tab
Actions; hasil `sikat.apk` tersedia sebagai artifact.
