# CONTEXT_WINDOW.md — Контекст Розробки Курсової Роботи

## 📝 Тема
**«Розробка веб-системи симуляції та автоматизації пристроїв розумного будинку»**

## 💻 Технологічний Стек
*   **Платформа:** .NET 8.0 (ASP.NET Core Razor Pages)
*   **СУБД:** SQLite (`smarthome.db`)
*   **ORM:** Entity Framework Core (схема TPH)
*   **Frontend:** HTML5, Bootstrap 5.3, CSS3 (темна glassmorphism-тема), Font Awesome, JavaScript

## 🏗️ Фінальна структура проєкту

```
cursova/
├── Program.cs                    # DI, Cookie Auth, міграції при старті, HostedService
├── appsettings.json
├── CONTEXT_WINDOW.md
├── Data/
│   └── AppDbContext.cs           # TPH, Seed, AutomationRules
├── Models/
│   ├── SmartDevice.cs            # абстрактний базовий + DeviceType enum
│   ├── SmartLight.cs, Thermostat.cs, SmartLock.cs, SmartFan.cs
│   ├── Room.cs, DeviceLog.cs, User.cs
│   ├── AutomationRule.cs, RuleCondition.cs, RuleActionType.cs
├── ViewModels/
│   ├── DeviceDto.cs, RoomDto.cs, ToggleDeviceViewModel.cs
│   ├── LoginViewModel.cs, RegisterViewModel.cs
│   ├── AdminManageViewModel.cs, AutomationRuleViewModel.cs
│   ├── DashboardMetricsViewModel.cs, LogEventFilter.cs
├── Services/
│   ├── IAuthService / AuthService
│   ├── ILogService / LogService
│   ├── IRoomService / RoomService
│   ├── IDeviceService / DeviceService
│   ├── IAutomationService / AutomationService
│   ├── IAnalyticsService / AnalyticsService
│   └── SmartHomeSimulationService.cs   # BackgroundService, 5 с
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs
├── Pages/
│   ├── Index.cshtml              # Dashboard + Metrics Summary
│   ├── Logs.cshtml               # Журнал логів (/Logs)
│   ├── Account/ Login, Register, Logout, AccessDenied
│   ├── Admin/ Manage, Rules
│   ├── Shared/ _Layout.cshtml
│   └── Error, Privacy
├── Migrations/                   # InitialCreate, AddUsersTable, AddAutomationRules
└── wwwroot/css/site.css
```

## 📈 Статус виконання (усі етапи)

### Крок 1: ООП-модель та EF Core (ЗАВЕРШЕНО)
*   TPH-ієрархія пристроїв, кімнати, журнал подій, seed-дані, автоміграція.

### Крок 2: Cookie-автентифікація (ЗАВЕРШЕНО)
*   `User`, PBKDF2 `PasswordHasher`, ролі Admin/User, сторінки входу/реєстрації.

### Крок 3: Service Layer + DTO (ЗАВЕРШЕНО)
*   `IRoomService`, `IDeviceService`, `ILogService` — ізоляція UI від `AppDbContext`.

### Крок 4: UI, Middleware, адмін-панель (ЗАВЕРШЕНО)
*   Dashboard, керування пристроями, `Pages/Admin/Manage`, exception middleware.

### Крок 5: Фонова симуляція (ЗАВЕРШЕНО)
*   `SmartHomeSimulationService` — термостати, охолодження вентиляторами, цикл 5 с.

### Крок 6: Rules Engine (ЗАВЕРШЕНО)
*   `AutomationRule`, `IAutomationService`, `Pages/Admin/Rules`, інтеграція в симуляцію.

### Крок 7: Аналітика, журнал, UI (ЗАВЕРШЕНО)
*   [x] Сторінка **`/Logs`** — таблиця `DeviceLogs` (новіші зверху), пошук за назвою пристрою, фільтр типу події (Усі / Ручна / Автоматика).
*   [x] Для **Admin** — кнопка «Очистити журнал логів» (`ILogService.ClearAllLogsAsync`).
*   [x] **Metrics Summary** на Dashboard: всього/активних пристроїв, середня температура термостатів, ручні дії та автоматика за сьогодні.
*   [x] `IAnalyticsService` / `AnalyticsService`, розширений `ILogService` (фільтрація, статистика дня).
*   [x] Bootstrap 5.3 — адаптивна сітка, таблиці, форми; статуси пристроїв: зелений (увімкнено), сірий (вимкнено).
*   [x] Навігація «Журнал», посилання на повний журнал з Dashboard.

## 🔐 Облікові записи (seed)
| Користувач | Пароль    | Роль  |
|------------|-----------|-------|
| admin      | Admin123! | Admin |
| user       | User123!  | User  |

## 🔄 Ключові маршрути
| URL | Доступ | Опис |
|-----|--------|------|
| `/` | Authorize | Панель керування + аналітика |
| `/Logs` | Authorize | Журнал логів |
| `/Admin/Manage` | Admin | Кімнати та пристрої |
| `/Admin/Rules` | Admin | Правила автоматизації |
| `/Account/Login` | Anonymous | Вхід |

---

## 📄 Пояснювальна записка (в процесі)

Тексти для Word — у папці **`docs/kursova/`** (порядок згідно методички):

| Готово | Файл |
|--------|------|
| ✅ | Усі розділи `00`–`12`, `diagrams/*.puml` |
| ⏳ | Скріншоти, експорт UML, перенесення в Word, презентація |

Шаблон Word: `kursova-docx/Шаблон.docx`. SQLite у записку зафіксовано як дозволене сховище.
