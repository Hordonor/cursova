# 5 РОЗРОБЛЕННЯ ПРОГРАМИ ТА ЇЇ ОПИС

## 5.1 Назва та призначення програми

**Назва:** SmartHome — веб-система симуляції та автоматизації пристроїв розумного будинку.

**Призначення:** навчально-демонстраційна платформа для керування віртуальними пристроями в кімнатах, імітації клімату, налаштування правил «якщо — то» та аналізу журналу подій.

## 5.2 Логічна структура (шари)

1. **Presentation** — `Pages/*.cshtml`, `PageModel` обробляють HTTP POST/GET.  
2. **Application** — сервіси в `Services/`, інтерфейси для тестованості.  
3. **Domain** — класи `Models/`.  
4. **Infrastructure** — `AppDbContext`, міграції, `ExceptionHandlingMiddleware`.  
5. **Background** — `SmartHomeSimulationService`.

## 5.3 Ключові класи та методи

**`DeviceService.TogglePowerAsync`** — змінює `IsOn`, пише в журнал, `SaveChanges`.

**`SmartHomeSimulationService.RunSimulationCycleAsync`** — термостати → вентилятори → правила → лог.

**`LogService.GetFilteredLogsAsync`** — LINQ-фільтр за ім’ям та типом події (ручна/автоматика).

**`AnalyticsService.GetDashboardMetricsAsync`** — агрегація пристроїв, термостатів, логів за поточну добу.

## 5.4 База даних SQLite

Файл **`smarthome.db`** створюється автоматично. Таблиці: `Rooms`, `SmartDevices`, `Users`, `DeviceLogs`, `AutomationRules`, `__EFMigrationsHistory`.

Підключення в `Program.cs`:

```csharp
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
```

При старті виконується `context.Database.Migrate()`.

## 5.5 Автентифікація

Cookie Authentication, термін сесії 7 днів. Паролі — `PasswordHasher<User>` (PBKDF2). Ролі в claims: `Admin`, `User`. Сторінки адміна захищені `[Authorize(Roles = "Admin")]`.

## 5.6 Rules Engine

Правило з БД → перевірка температури тригера → `TryApplyRuleAction` для `SmartFan` / `SmartLock` / `SmartLight` → `ILogService` лише при зміні стану (уникнення дублювання записів).

## 5.7 Вхідні та вихідні дані (підсумок)

| Вхід | Вихід |
|------|--------|
| Облікові дані, POST-форми керування | HTML-сторінки, оновлений стан у SQLite |
| Параметри правил (Admin) | Записи `DeviceLogs`, метрики Dashboard |
| — (фон) | Автоматичні зміни пристроїв кожні 5 с |

## 5.8 Програмні та технічні засоби

- .NET SDK 8.0, ASP.NET Core, EF Core.Sqlite 8.0.8;  
- Браузер Chrome/Edge/Firefox (останні версії);  
- ОС: Windows 10+, опційно Linux з .NET Runtime.

## 5.9 Запуск

```text
cd cursova
dotnet run
```

URL: `http://localhost:5000`. Облікові записи seed: `admin` / `Admin123!`, `user` / `User123!`.

Лістинги ключових модулів — у **додатку В** (фрагменти `SmartDevice.cs`, `AppDbContext.cs`, `SmartHomeSimulationService.cs`, `DeviceService.cs`).
