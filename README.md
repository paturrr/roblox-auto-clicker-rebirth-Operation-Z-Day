# Roblox Auto Clicker + Auto Rebirth (V2.8)

Auto clicker ringan untuk Windows (tanpa perlu install Python/library tambahan) menggunakan PowerShell + C# in-memory atau compile lokal via `build.bat`.

## Fitur V2.8
- **Auto Train + Auto Rebirth**: klik cepat (default `50 ms`, bisa custom) dan otomatis mendeteksi tombol emas `REBIRTH!` bawah maupun popup konfirmasi `REBIRTH!`.
- **Auto Strength Rush (+10X)**: otomatis mengaktifkan tombol `+10X STRENGTH RUSH` saat cooldown habis dan kembali ke posisi training.
- **Auto Close Popup (Daily / Profile)**: otomatis menutup popup `DAILY REWARD` atau `Profile` pemain lain jika tidak sengaja terbuka saat AFK.
- **Custom Hotkey**: tombol Play/Stop (default `Alt + V`) dapat diganti langsung dari UI.
- **Pilih Monitor**: mendukung setup multi-monitor dengan *Per-Monitor DPI Awareness*.
- **Background Click** & **Hanya aktif saat Roblox fokus** (aman saat `Alt + Tab`).
- **Always on Top**: jendela dapat dibuat selalu di atas.
- **Kalibrasi Opsional**: `Alt + 1` (Titik Train), `Alt + 2` (Rebirth Bawah), `Alt + 3` (Rebirth Popup), `Alt + 4` (Strength Rush +10X).

## Cara Pakai
1. Download atau clone repository ini (`git clone`).
2. Jika download ZIP, klik kanan file `.zip` → **Properties** → centang **Unblock** sebelum ekstrak.
3. Jalankan **`build.bat`** untuk membuat `AutoClicker.exe` lokal (disarankan agar tidak diblokir Defender), atau klik dua kali **`Start.bat`**.
4. Buka Roblox, lalu tekan **`Alt + V`** untuk **Mulai / Berhenti**.
