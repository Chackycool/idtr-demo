# IDTR 2.0 — Local Setup Guide

> Статус: у workspace створено й перевірено навчальний `IDTR.Demo` на .NET 10,
> Blazor Interactive Server, MudBlazor, EF Core і SQLite. Вихідного коду реального
> IDTR 2.0 досі немає, тому нижня частина документа описує лише очікувану систему.

## Швидкий старт навчального IDTR.Demo

```powershell
Set-Location "C:\Users\sukharskyi.v\OneDrive - ТОВ ТЕРВІКНОПЛАСТ\Documents\Blazor Server"
$env:DOTNET_CLI_HOME = Join-Path (Get-Location) ".dotnet-cli"

dotnet tool restore
dotnet restore IDTR.Demo.sln --source https://api.nuget.org/v3/index.json
dotnet build IDTR.Demo.sln
dotnet run --project IDTR.Demo\IDTR.Demo.csproj --launch-profile http
```

Відкрити: `http://localhost:5160`.

Для доступу через інтернет і realtime-роботи кількох користувачів:

```powershell
powershell -ExecutionPolicy Bypass -File .\start-public.ps1
```

Введіть код кімнати (мінімум 10 символів), скопіюйте надрукований HTTPS URL
`trycloudflare.com` і передайте URL та код учасникам. Це тимчасовий тестовий
тунель; ПК і консоль мають залишатися увімкненими.

Якщо Cloudflare заблокований корпоративною мережею, запасний запуск без акаунта:

```powershell
powershell -ExecutionPolicy Bypass -File .\start-public-localtunnel.ps1
```

На першій warning-сторінці `loca.lt` введіть IP хоста, який показано там же
зверху, і натисніть `Continue`.

Рекомендований accountless fallback для Blazor WebSocket:

```powershell
powershell -ExecutionPolicy Bypass -File .\start-public-pinggy.ps1
```

SQLite-база `IDTR.Demo/idtr-demo.db` створюється автоматично. Застосунок при
старті застосовує EF Core migrations і додає три демонстраційні записи.
Docker та PostgreSQL для цього навчального етапу не потрібні.

Детальне пояснення коду, переваг і обмежень Blazor є у
`IDTR.Demo/README.md`.

## 1. Що це за проєкт

З наданого опису IDTR 2.0 MVP — система обліку сировини, партій і груп
сировини, постачальників, роботи комісії, користувачів, ролей та аудиту.

Заявлена архітектура — модульний моноліт:

- `IDTR.Api` — ASP.NET Core API;
- `IDTR.WebApp` — адміністративний інтерфейс на Blazor Server і MudBlazor;
- Shared/Contracts/Utils — спільні DTO, контракти й утиліти;
- PostgreSQL — база даних;
- ASP.NET Core Identity, JWT, refresh tokens і ролі — заявлений механізм доступу.

Цей перелік походить із постановки задачі. Підтвердити його за кодом поки
неможливо.

## 2. Архітектура

Очікувана взаємодія компонентів:

1. Користувач відкриває `IDTR.WebApp`.
2. WebApp викликає HTTP endpoints `IDTR.Api`.
3. API перевіряє автентифікацію й авторизацію, виконує доменну логіку та
   працює з PostgreSQL через шар доступу до даних (очікувано EF Core).
4. Contracts/DTO задають формат обміну даними між UI та API.

Де фактично розміщені Domain, Application, Infrastructure, `DbContext`, Identity
і JWT-конфігурація, треба визначити після отримання репозиторію. Так само ще не
підтверджено, чи WebApp звертається до API по HTTP, чи використовує спільні
сервіси безпосередньо в одному процесі.

## 3. Що потрібно встановити

- Git;
- .NET SDK версії з `global.json` або `TargetFramework` у `.csproj`;
- Docker Desktop для локального PostgreSQL (або окремо встановлений PostgreSQL);
- Visual Studio, Rider або VS Code;
- `dotnet-ef`, якщо репозиторій не містить local tool manifest.

На перевіреній машині встановлено лише .NET SDK `10.0.300` і runtimes `10.0.8`.
Це не означає, що саме .NET 10 потрібен IDTR: `global.json` і `.csproj` відсутні.
Команда `docker` не знайдена, `dotnet-ef` також не встановлений.

## 4. Як запустити локально

Наведені команди стануть точними лише після клонування коду.

```powershell
git clone <GITLAB_REPOSITORY_URL> "IDTR-2.0"
Set-Location "IDTR-2.0"

dotnet --info
dotnet restore <SOLUTION_FILE.sln>
dotnet build <SOLUTION_FILE.sln> --no-restore
dotnet test <SOLUTION_FILE.sln> --no-build
```

Якщо репозиторій містить Docker Compose, використовувати його README-команду:

```powershell
docker compose up -d
docker compose ps
docker compose logs --tail 100
```

Не слід створювати другий compose-файл, доки не перевірено наявний у реальному
репозиторії. Якщо Docker запускає лише PostgreSQL, API і WebApp треба запускати
окремо через `dotnet run`.

Типова форма команд запуску (точні шляхи ще невідомі):

```powershell
dotnet run --project <PATH_TO_IDTR_API.csproj>
dotnet run --project <PATH_TO_IDTR_WEBAPP.csproj>
```

URL API, Swagger/OpenAPI, WebApp і порти треба взяти з
`Properties/launchSettings.json`, `appsettings*.json`, compose-файлів або
консолі під час запуску. Не варто припускати стандартні порти без цих файлів.

Якщо в solution є .NET Aspire AppHost, типовий запуск такий:

```powershell
dotnet run --project <PATH_TO_APPHOST.csproj>
```

Наявність Aspire наразі не підтверджена.

## 5. Налаштування конфігів

ASP.NET Core зазвичай читає конфігурацію в такому порядку: базовий
`appsettings.json`, файл середовища на кшталт `appsettings.Development.json`,
user secrets, змінні середовища й аргументи командного рядка; пізніше джерело
перевизначає попереднє.

Після отримання коду треба знайти точну назву connection string у виклику
`GetConnectionString(...)`. Безпечні способи локального налаштування:

```powershell
# Приклад форми змінної; замініть NAME фактичною назвою з коду.
$env:ConnectionStrings__NAME = "Host=localhost;Port=5432;Database=<db>;Username=<user>;Password=<local-password>"
```

або, якщо проєкт підтримує user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:NAME" "<LOCAL_CONNECTION_STRING>" --project <STARTUP_PROJECT.csproj>
```

Паролі, JWT signing keys, refresh-token secrets і реальні connection strings не
можна додавати в Git. У репозиторії мають бути лише шаблони `.env.example` або
`appsettings.Development.example.json` із фіктивними значеннями.

## 6. База даних

Заявлена БД — PostgreSQL; використання EF Core очікується, але ще не підтверджене.
Після отримання коду треба знайти клас, що успадковує `DbContext`, пакет
`Npgsql.EntityFrameworkCore.PostgreSQL` і каталог `Migrations`.

Перевірка контейнера PostgreSQL:

```powershell
docker compose ps
docker compose logs <POSTGRES_SERVICE_NAME> --tail 100
docker compose exec <POSTGRES_SERVICE_NAME> pg_isready
```

Якщо EF tool зафіксований у `.config/dotnet-tools.json`:

```powershell
dotnet tool restore
```

Інакше встановіть версію `dotnet-ef`, сумісну з EF Core у проєкті:

```powershell
dotnet tool install --global dotnet-ef --version <EF_CORE_MAJOR_VERSION>.*
```

Після визначення реальних проєктів:

```powershell
dotnet ef migrations list --project <PROJECT_WITH_DB_CONTEXT.csproj> --startup-project <STARTUP_PROJECT.csproj>
dotnet ef database update --project <PROJECT_WITH_DB_CONTEXT.csproj> --startup-project <STARTUP_PROJECT.csproj>
```

Не запускайте `database update` проти shared/test/production БД. Спочатку
перевірте ефективний connection string і середовище `Development`.

## 7. Авторизація

За постановкою задачі очікуються ASP.NET Core Identity, JWT, refresh tokens і
ролі. Реалізацію login, назви ролей, строк життя токенів, зберігання refresh
token та створення першого адміністратора неможливо визначити без коду.

Після клонування треба перевірити:

- реєстрацію Identity/JWT у `Program.cs`;
- auth endpoints і DTO;
- policy/role attributes;
- seed-код для ролей та адміністратора;
- чи облікові дані адміністратора беруться зі змінних середовища або user secrets.

Якщо seed адміністратора потребує пароль, він має надходити з локального секрету,
а не бути записаним у вихідному коді або Markdown-файлі.

## 8. Типові проблеми

| Проблема | Імовірна причина | Як виправити |
|---|---|---|
| `MSB1003` | У каталозі немає `.sln`/`.csproj` | Клонувати репозиторій і перейти в його корінь або передати шлях до solution |
| Потрібна інша версія .NET | SDK із `global.json` не встановлений | Встановити вказаний SDK; перевірити `dotnet --list-sdks` |
| `docker` не знайдено | Docker Desktop не встановлений або не в `PATH` | Встановити/запустити Docker Desktop і відкрити новий terminal |
| PostgreSQL недоступний | Контейнер не запущений або ще не healthy | `docker compose up -d`, потім перевірити `ps`, logs і `pg_isready` |
| Неправильний connection string | Хост/порт/БД/користувач не збігаються з compose | Звірити compose, env і назву `ConnectionStrings:<Name>` |
| Таблиць немає | Міграції не застосовані | Виконати `dotnet ef migrations list`, потім `database update` для локальної БД |
| `dotnet ef` не знайдено | Tool не відновлений/не встановлений | `dotnet tool restore` або встановити сумісний `dotnet-ef` |
| Порт зайнятий | Інший процес слухає порт | Зупинити процес або задати інший локальний URL через `--urls`/конфіг |
| CORS error | Origin WebApp не дозволений API | Додати точний локальний origin у Development-конфіг CORS |
| Swagger не відкривається | Swagger вимкнений поза Development або URL хибний | Встановити Development і взяти URL із launch profile/консолі |
| WebApp не бачить API | Неправильний API base URL, HTTP/HTTPS або сертифікат | Звірити base URL; за потреби довірити dev certificate |
| Немає seed-користувача | Seed відсутній, не запустився або немає секретів | Перевірити startup logs і механізм bootstrap у коді |

## 9. Команди для швидкої перевірки

```powershell
dotnet --info
dotnet --list-sdks
dotnet restore <SOLUTION_FILE.sln>
dotnet build <SOLUTION_FILE.sln> --no-restore
dotnet test <SOLUTION_FILE.sln> --no-build

docker version
docker ps
docker compose ps
docker compose logs --tail 100

dotnet ef migrations list --project <DB_PROJECT.csproj> --startup-project <STARTUP_PROJECT.csproj>
dotnet ef database update --project <DB_PROJECT.csproj> --startup-project <STARTUP_PROJECT.csproj>
```

Для перевірки зайнятого порту у Windows:

```powershell
Get-NetTCPConnection -LocalPort <PORT> -ErrorAction SilentlyContinue
```

## Що потрібно для завершення перевірки

Потрібен URL GitLab-репозиторію (і налаштований доступ, якщо він приватний) або
архів/копія вихідного коду в цьому workspace. Після цього слід замінити всі
`<...>` у цьому документі фактичними значеннями та реально виконати restore,
build, tests, запуск PostgreSQL, міграції, API і WebApp.
