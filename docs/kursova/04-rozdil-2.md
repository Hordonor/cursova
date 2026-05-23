# 2 ПРОЕКТУВАННЯ СТРУКТУРИ ПРОГРАМИ

## 2.1 Файлова структура проєкту

Проєкт рішення `SmartHome` організовано за каталогами відповідальності:

| Каталог | Призначення |
|---------|-------------|
| `Models/` | Доменні сутності: `Room`, `SmartDevice` (+ спадкоємці), `User`, `DeviceLog`, `AutomationRule` |
| `Data/` | `AppDbContext`, конфігурація EF Core, seed-дані |
| `Services/` | Бізнес-логіка та фонова симуляція |
| `ViewModels/` | DTO та моделі форм для UI |
| `Pages/` | Razor Pages (подання) |
| `Middleware/` | Глобальна обробка помилок |
| `Migrations/` | Версії схеми БД |
| `wwwroot/` | Статичні CSS, зображення |

Точка входу — `Program.cs`: реєстрація сервісів у DI-контейнері, Cookie Authentication, підключення `AppDbContext` до SQLite, автоматичне застосування міграцій при старті, реєстрація `SmartHomeSimulationService` як hosted service.

## 2.2 Об’єктна модель пристроїв (TPH)

Базовий абстрактний клас **`SmartDevice`** містить спільні властивості: `Id`, `Name`, `IsOn`, `RoomId`, `DeviceType`. Спеціалізації:

- **`SmartLight`** — `Brightness` (0–100);  
- **`Thermostat`** — `CurrentTemperature`, `TargetTemperature`;  
- **`SmartLock`** — `IsLocked`;  
- **`SmartFan`** — `Speed` (1–3).

У EF Core застосовано стратегію **Table-Per-Hierarchy**: одна таблиця `SmartDevices`, дискримінатор `DeviceType` (enum: Light, Thermostat, Lock, Fan). Переваги для курсової: демонстрація поліморфізму, простий запит усіх пристроїв кімнати, однаковий зовнішній ключ `RoomId`.

Зв’язок **Room 1 — * SmartDevice** з каскадним видаленням: при видаленні кімнати видаляються її пристрої.

## 2.3 Модель автоматизації та журналу

**`AutomationRule`** описує правило:

- `TriggerDeviceId` — зазвичай термостат;  
- `Condition` — `Above` / `Below`;  
- `ThresholdValue` — поріг у °C;  
- `ActionDeviceId` — вентилятор, замок, світло;  
- `ActionToPerform` — `TurnOn` / `TurnOff`;  
- `IsActive` — прапорець увімкнення.

**`DeviceLog`** зберігає: `DeviceId`, `DeviceName`, `ActionDescription`, `Timestamp`. Автоматичні події розпізнаються за префіксом «Автоматично» у тексті опису.

## 2.4 Шар сервісів

| Інтерфейс | Реалізація | Відповідальність |
|-----------|------------|------------------|
| `IAuthService` | `AuthService` | Вхід, реєстрація, хеш паролів |
| `IRoomService` | `RoomService` | Кімнати, мапінг у `RoomDto` |
| `IDeviceService` | `DeviceService` | Керування пристроями + лог |
| `ILogService` | `LogService` | Запис/читання/фільтр/очищення логів |
| `IAutomationService` | `AutomationService` | CRUD правил |
| `IAnalyticsService` | `AnalyticsService` | Метрики Dashboard |

Razor PageModel **не звертаються** до `AppDbContext` напряму — лише до сервісів (вимога архітектурної ізоляції з етапу 3 розробки).

**`SmartHomeSimulationService`** успадковує `BackgroundService`, використовує `IServiceScopeFactory` для створення scope на кожен 5-секундний цикл (коректна робота з scoped `DbContext`).

## 2.5 DTO та ViewModels

**`DeviceDto`** — уніфіковане подання пристрою для UI (nullable-поля для типоспецифічних властивостей). **`RoomDto`** — кімната з `List<DeviceDto>`. Окремі ViewModels для форм логіну, реєстрації, адмін-панелі, правил автоматизації, фільтрів журналу (`LogEventFilter`).

Мапінг з сутностей EF у DTO виконується в `RoomService` через pattern matching за типом спадкоємця (`is SmartLight`, `is Thermostat` тощо).

## 2.6 Збереження даних: SQLite

Рядок підключення в `appsettings.json`:

`Data Source=smarthome.db`

Файл БД створюється в корені застосунку при першому запуску. Міграції: `InitialCreate`, `AddUsersTable`, `AddAutomationRules`. Seed включає кімнати (Вітальня, Кухня, Спальня), набір пристроїв, користувачів `admin`/`user`, правило «Охолодження».

Використання SQLite узгоджено з керівником: це **файлова реляційна БД**, придатна для навчального прототипу без установки сервера PostgreSQL/SQL Server.

## 2.7 Потоки обробки (огляд)

1. **HTTP-запит** → middleware → авторизація → PageModel → Service → `SaveChanges`.  
2. **Фоновий цикл** → оновлення термостатів → охолодження вентиляторами → `SaveChanges` → перевірка `AutomationRules` → дії + `ILogService`.  
3. **Помилка** → `ExceptionHandlingMiddleware` → лог у консоль → redirect `/Error`.

Детальні UML-діаграми наведено в розділі 3.
