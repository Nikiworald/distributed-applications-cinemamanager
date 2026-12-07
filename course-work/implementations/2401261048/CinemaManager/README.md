# Cinema Manager – Система за управление на кино

**Факултетен номер:** `2401261048`
**Проект:** Система за управление на кино

## Описание
Уеб приложение (ASP.NET Core MVC, .NET 9, Entity Framework Core, MySQL) за управление на кино:
филми, зали и прожекции.

### База данни (3 свързани таблици)
| Таблица | Колони | Връзки |
|---|---|---|
| `Movies` | Id, Title*, Description, Genre*, DurationMinutes, Rating, ReleaseDate, IsActive | 1 – N към Screenings |
| `Halls` | Id, Name*, Capacity, Floor, Has3D, ExtraFee, Description | 1 – N към Screenings |
| `Screenings` | Id, MovieId, HallId, StartTime, TicketPrice, Language*, HasSubtitles, AvailableSeats | N – 1 към Movies и Halls |

(\* задължително поле; всички текстови полета имат максимална дължина, която се валидира и в UI чрез `maxlength` + unobtrusive validation.)
Типове: int, double, bool, DateTime, string.

### Нива на достъп
| Ниво | Роля | Права |
|---|---|---|
| 0 | Гост | Само преглед (Read) на всички списъци |
| 1 | `User` | + търсене (по 2 критерия), сортиране, странициране |
| 2 | `Administrator` | + Create / Update / Delete и изглед „Потребители и права“ (`/Users`) |

Новорегистрираните потребители получават роля `User`. Администраторът може да сменя роли и да трие потребители.

### Демо акаунти
- Администратор: `admin@cinema.bg` / `Admin123`
- Потребител: `user@cinema.bg` / `User123`

## Инсталация и стартиране
Изисквания: [.NET 9 SDK](https://dotnet.microsoft.com/download)

```bash
cd course-work/implementations/2401261048/CinemaManager
dotnet restore
dotnet run
```
Отворете адреса, изписан в конзолата (напр. `http://localhost:5000`). Нужен е работещ MySQL сървър; настройте потребител/парола в `appsettings.json`. Базата `cinema` и демо данните се създават автоматично при първо стартиране.
## Инсталация и стартиране на тестове
Изисквания: [.NET 9 SDK](https://dotnet.microsoft.com/download)

```bash
cd course-work/implementations/2401261048/CinemaManager.Tests
dotnet test
```

## Структура на проекта
- `Controllers` – само приемат заявките и викат услугите
- `Services` – бизнес логика и достъп до базата през интерфейси (`IMovieService`, `IHallService`, `IScreeningService`, `IUserService`); регистрирани са в `Program.cs`
- `Models`, `Data`, `Views`, `wwwroot/css/site.css` – модели, DbContext + начални данни, изгледи и стилове

Търсенето, сортирането и странирането се изпълняват в SQL (`Where`/`OrderBy`/`Skip`/`Take`), а не в паметта.

## Unit тестове
В папка `CinemaManager.Tests` (xUnit + EF Core InMemory, не е нужен MySQL):
```bash
cd ../CinemaManager.Tests
dotnet test
```

## Бележки
- Търсенето е без значение от регистъра и работи и за кирилица.
- Изтриване на филм/зала с прожекции е блокирано (Restrict) и се показва съобщение.
