# CleanAPI

CleanAPI adalah proyek API sederhana yang dibangun menggunakan arsitektur Clean Architecture dengan .NET 8.0. Proyek ini menyediakan endpoint untuk mengelola produk (Product) dengan operasi dasar seperti mendapatkan semua produk dan membuat produk baru.

## Deskripsi

Proyek ini mengimplementasikan prinsip Clean Architecture dengan pemisahan layer:
- **Domain**: Berisi entitas bisnis dan logika domain.
- **Application**: Berisi layanan aplikasi dan interface.
- **Infrastructure**: Berisi implementasi infrastruktur seperti database dan repository.
- **API**: Berisi controller dan konfigurasi API.

## Fitur

- Mendapatkan daftar semua produk
- Membuat produk baru
- Dokumentasi API menggunakan Swagger
- Migrasi database otomatis
- Dukungan Docker untuk containerization

## Teknologi yang Digunakan

- **.NET 8.0**: Framework utama
- **Entity Framework Core**: ORM untuk database
- **MySQL**: Database
- **ASP.NET Core Web API**: Framework API
- **Swagger/OpenAPI**: Dokumentasi API
- **Docker & Docker Compose**: Containerization

## Persyaratan Sistem

- .NET 8.0 SDK
- Docker dan Docker Compose (untuk menjalankan dengan container)
- MySQL (jika menjalankan tanpa Docker)

## Instalasi dan Menjalankan

### Menggunakan Docker (Direkomendasikan)

1. Pastikan Docker dan Docker Compose terinstal.
2. Clone repository ini.
3. Jalankan perintah berikut di root direktori proyek:

   ```bash
   docker-compose up --build
   ```

4. API akan berjalan di `http://localhost:5000`
5. Swagger UI dapat diakses di `http://localhost:5000/swagger`

### Menjalankan Secara Lokal

1. Pastikan .NET 8.0 SDK terinstal.
2. Setup database MySQL lokal dengan database bernama `clean_api_db`.
3. Update connection string di `appsettings.json` atau set environment variable `ConnectionStrings__Default`.
4. Jalankan migrasi database:

   ```bash
   dotnet ef database update --project CleanApi.Infrastructure
   ```

5. Jalankan aplikasi:

   ```bash
   dotnet run --project CleanApi.API
   ```

6. API akan berjalan di `http://localhost:5000` (sesuai launchSettings.json)

## Struktur Proyek

```
CleanAPI/
├── CleanApi.API/           # Layer API (Controllers, Program.cs)
├── CleanApi.Application/   # Layer Application (Services, Interfaces)
├── CleanApi.Domain/        # Layer Domain (Entities)
├── CleanApi.Infrastructure/# Layer Infrastructure (DbContext, Repositories, Migrations)
├── Dockerfile              # Dockerfile untuk container API
├── docker-compose.yml      # Konfigurasi Docker Compose
└── CleanApi.sln            # Solution file
```

## API Endpoints

### Produk

- **GET /api/product**: Mendapatkan semua produk
  - Response: Array of Product objects

- **POST /api/product**: Membuat produk baru
  - Body: `{"name": "Nama Produk"}`
  - Response: Product object yang dibuat

### Contoh Request

```bash
# Mendapatkan semua produk
curl -X GET "http://localhost:5000/api/product"

# Membuat produk baru
curl -X POST "http://localhost:5000/api/product" \
     -H "Content-Type: application/json" \
     -d '{"name": "Produk Baru"}'
```

## Database

Proyek ini menggunakan MySQL dengan Entity Framework Core. Migrasi database dikelola secara otomatis saat aplikasi startup.

## Kontribusi

1. Fork repository
2. Buat branch fitur baru (`git checkout -b feature/AmazingFeature`)
3. Commit perubahan (`git commit -m 'Add some AmazingFeature'`)
4. Push ke branch (`git push origin feature/AmazingFeature`)
5. Buat Pull Request

## Lisensi

Proyek ini menggunakan lisensi MIT. Lihat file `LICENSE` untuk detail lebih lanjut.