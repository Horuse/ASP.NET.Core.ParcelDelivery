# ParcelDelivery

REST API для поштової служби в стилі Нової Пошти: посилки, відділення, маршрут посилки через відділення та фото посилок.
ASP.NET Core (.NET 10), Clean Architecture, EF Core + PostgreSQL, MediatR, FluentValidation, LanguageExt.

## Тема і мапінг ролей

| Роль у ТЗ   | Сутність             | Опис                                                                                          |
|-------------|----------------------|-----------------------------------------------------------------------------------------------|
| Main        | `Parcel`             | Посилка. Title → `TrackingNumber` (унікальний), Description → опис вмісту                     |
| Group       | `Branch`             | Відділення пошти. Name → `Name` (унікальна), плюс `City`, `Address`                           |
| Link        | `ParcelBranch`       | Маршрут посилки: композитний ключ (`BranchId`, `ParcelId`) + `StopOrder` (порядок у маршруті)  |
| Attachment  | `ParcelPhoto`        | Фото посилки / скан накладної. OriginalName → `OriginalName`                                  |
| Attributes  | `ParcelDimensions`   | Габарити посилки (jsonb): `LengthCm`, `WidthCm`, `HeightCm`, `DeclaredValue`                  |

## Endpoints

| Метод  | Маршрут                            | Опис                                                                  |
|--------|------------------------------------|-----------------------------------------------------------------------|
| GET    | `/branches`                        | Список усіх відділень                                                 |
| POST   | `/branches`                        | Створити відділення                                                   |
| GET    | `/branches/{id}`                   | Отримати відділення                                                   |
| DELETE | `/branches/{id}`                   | Видалити відділення (409, якщо воно є в маршруті посилки)             |
| GET    | `/parcels`                         | Список посилок з маршрутом; фільтри `status`, `branchId`, пагінація `page`, `pageSize` |
| GET    | `/parcels/{id}`                    | Отримати посилку                                                      |
| GET    | `/parcels/track/{trackingNumber}`  | Відстеження: статус і маршрут посилки                                 |
| POST   | `/parcels`                         | Створити посилку з маршрутом і габаритами (надсилає сповіщення)       |
| PUT    | `/parcels`                         | Оновити посилку і пересинхронізувати маршрут (в одній транзакції)     |
| DELETE | `/parcels/{id}`                    | Видалити посилку (маршрут і фото видаляються каскадно)                |
| GET    | `/parcels/{id}/images`             | Список фото посилки з URL для перегляду                               |
| POST   | `/parcels/{id}/images`             | Завантажити фото (`multipart/form-data`, поле `file`)                 |

## Запуск API локально

Потрібно: .NET 10 SDK, Docker.

```bash
docker compose up -d
dotnet run --project src/Api
```

- PostgreSQL піднімається на порту `5433` (див. `docker-compose.yml`).
- Міграції застосовуються автоматично під час старту.
- Документація API (Scalar): http://localhost:5163/scalar
- Завантажені фото зберігаються в `src/Api/uploads/` і доступні за адресою `/uploads/{parcelId}/{photoId}.{ext}`.

## Запуск тестів

Потрібно: .NET 10 SDK, Docker (запущений). Локальна база не потрібна — тести самі піднімають PostgreSQL через Testcontainers.

```bash
dotnet test
```
