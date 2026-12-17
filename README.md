# Developer Team Performance Tracker

Nama: <isi>

NIM: <isi>

## Deskripsi

DevTracker adalah aplikasi desktop WinForms (C#, .NET 10) dengan database PostgreSQL untuk mencatat developer, proyek tempat mereka bekerja, status kontrak, kinerja (fitur selesai dan jumlah bug), skor, dan total gaji. Aplikasi juga menandai developer yang gajinya melebihi budget proyek.

## Fitur

- CRUD developer (Insert, Update, Delete, Reset) lewat function PostgreSQL.
- Skor dan gaji dihitung berbeda untuk tiap tipe kontrak (Fulltime dan Freelance) memakai polimorfisme.
- Aturan budget: keterangan `Melebihi Budget` jika total gaji lebih besar dari budget proyek, selain itu `Sesuai Budget`.
- Function PostgreSQL: `proyek_select`, `dev_select`, `dev_insert`, `dev_update`, `dev_delete` dengan kode status 200, 201, dan 404.
- Penerapan OOP: abstraksi (`Entitas`, `Developer`), enkapsulasi (field private dan validasi di setter, `DevRepository`), inheritance (`Proyek`, `FullTimeDeveloper`, `FreelanceDeveloper`), polimorfisme (`HitungSkor`, `HitungGaji`, `Deskripsi`).

## Aturan Rumus

| Status | Skor | Gaji |
| --- | --- | --- |
| Fulltime | `10 x fitur - 5 x bug` | `5.000.000 + skor x 20.000`, minimal 0 |
| Freelance | `0` jika fitur = 0, selain itu `max(0, 100 x (1 - (2 x bug) / (3 x fitur)))` | tarif per fitur x fitur |

Tarif per fitur Freelance:

| Skor | Tarif per fitur |
| --- | --- |
| >= 80 | Rp 500.000 |
| >= 50 | Rp 400.000 |
| < 50 | Rp 250.000 |

| Perbandingan | Keterangan |
| --- | --- |
| Total gaji > budget proyek | Melebihi Budget |
| Total gaji <= budget proyek | Sesuai Budget |

## Cara Menjalankan

1. Buat database `devtracker` di PostgreSQL (pgAdmin).
2. Buka Query Tool pada database `devtracker`, lalu jalankan seluruh isi `sql/schema.sql`.
3. Sesuaikan password PostgreSQL pada connection string di `Models/DevRepository.cs`.
4. Buka `DevTracker.slnx` di Visual Studio.
5. Tekan F5.
