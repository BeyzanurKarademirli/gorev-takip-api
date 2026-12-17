# Görev Takip API

Görev ekleyen, listeleyen, güncelleyen ve silen küçük bir REST API.

## Kullanılan araçlar
- ASP.NET Core Web API (.NET 10)
- Entity Framework Core + SQLite
- Swagger UI

## Uç noktalar
| Metot | Adres | Ne yapar |
|---|---|---|
| GET | /api/tasks | Tüm görevleri listeler |
| GET | /api/tasks/{id} | Tek görevi getirir |
| POST | /api/tasks | Yeni görev ekler |
| PUT | /api/tasks/{id} | Görevi günceller |
| DELETE | /api/tasks/{id} | Görevi siler |

## Nasıl çalıştırılır

    dotnet tool install --global dotnet-ef
    dotnet ef database update
    dotnet run

Terminalde yazan adresin sonuna /swagger ekleyip tarayıcıda aç.
