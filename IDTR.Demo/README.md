# IDTR.Demo

Навчальний MVP для знайомства з Blazor після desktop-розробки на .NET.

## Що можна спробувати

- переглянути таблицю сировини;
- шукати за кодом, назвою або групою без перезавантаження сторінки;
- додати, відредагувати й видалити запис;
- побачити валідацію форми та повідомлення;
- зупинити й знову запустити застосунок: дані залишаться у SQLite.
- зайти одночасно з ПК і телефона під різними іменами;
- бачити online-учасників, їхні курсори та live-чернетки форми;
- одразу отримувати нові, змінені й видалені записи без перезавантаження.
- дозволити камеру при вході без показу або передавання відеопотоку.

## Публічний доступ через інтернет

У корені workspace є `start-public.ps1`. Він запускає застосунок локально на
`127.0.0.1:5160` і створює тимчасовий HTTPS Cloudflare Quick Tunnel. Порти
роутера та Windows Firewall відкривати не потрібно.

```powershell
Set-Location "C:\Users\sukharskyi.v\OneDrive - ТОВ ТЕРВІКНОПЛАСТ\Documents\Blazor Server"
powershell -ExecutionPolicy Bypass -File .\start-public.ps1
```

Скрипт попросить придумати код кімнати мінімум із 10 символів. Після запуску
знайдіть у консолі URL виду `https://....trycloudflare.com` і передайте трьом
користувачам:

1. публічний URL;
2. код кімнати;
3. прохання ввести різні імена.

ПК має залишатися ввімкненим, не переходити у sleep, а вікно скрипта —
працювати. `Ctrl+C` зупиняє тунель і застосунок. URL змінюється при кожному
старті: Quick Tunnel призначений для тестування, не для production.

На перевіреній корпоративній мережі `api.trycloudflare.com:443` не відповів за
таймаутом. Якщо скрипт показує `context deadline exceeded`, код і локальний
сервер справні, але мережа блокує створення Quick Tunnel. Потрібно дозволити цей
endpoint через IT/проксі або використати authenticated tunnel іншого провайдера.

### LocalTunnel без реєстрації

Якщо Cloudflare заблокований, використовуйте accountless LocalTunnel:

```powershell
powershell -ExecutionPolicy Bypass -File .\start-public-localtunnel.ps1
```

Скрипт використовує зафіксований npm-пакет `localtunnel@2.0.2`, запускає
застосунок і друкує тимчасову адресу `https://....loca.lt`. Так само передайте
учасникам URL і придуманий код кімнати. Адреса діє лише доки працює консоль.

При першому відкритті з кожної нової мережі LocalTunnel показує anti-abuse
warning. На цій сторінці зверху вже написано IP хоста; користувач копіює його в
поле `IP Address` і натискає `Continue`. За інформацією самої сторінки, повторно
це потрібно не частіше одного разу на 7 днів для кожної public IP користувача.

Код кімнати — лише захист навчального стенда, а не повноцінна система акаунтів.
Кожен, хто знає URL і код, має доступ до CRUD та бачить live-введення інших.
Не використовуйте тут реальні персональні, комерційні чи виробничі дані.

Камера запитується стандартним permission-вікном браузера. Без дозволу вхід у
кімнату блокується. `MediaStream` залишається локально: у застосунку немає
`<video>`, WebRTC-відправлення, upload або запису. Камера працює до закриття
сторінки/втрати circuit, тому системний індикатор пристрою буде активний. Якщо
користувач вимкне камеру під час роботи, застосунок одразу виведе його з кімнати.

Для постійної адреси й production-доступу потрібні named Cloudflare Tunnel,
власний домен, Cloudflare Access або ASP.NET Core Identity, резервне копіювання
БД та запуск застосунку як Windows Service.

## Запуск

Із кореня workspace:

```powershell
$env:DOTNET_CLI_HOME = Join-Path (Get-Location) ".dotnet-cli"
dotnet tool restore
dotnet restore IDTR.Demo.sln --source https://api.nuget.org/v3/index.json
dotnet build IDTR.Demo.sln
dotnet run --project IDTR.Demo\IDTR.Demo.csproj --launch-profile http
```

Після повідомлення `Now listening on` відкрити `http://localhost:5160`.

## Як це працює

Blazor Interactive Server виконує C#-компоненти на сервері. У браузер надходить
HTML, а події кнопок і полів передаються через постійне SignalR-з'єднання.
Коли стан компонента змінюється, Blazor надсилає в браузер лише різницю UI.

Ланцюжок у цьому демо:

```text
Home.razor → MaterialService → AppDbContext → SQLite
     ↑                ↓
     └── оновлений список після SaveChangesAsync
```

Realtime-ланцюжок:

```text
браузер A ─┐
браузер B ─┼─ Blazor Server circuits ─ CollaborationService ─ всі учасники
телефон   ─┘                  └──────── MaterialService/SQLite
```

Координати миші надсилаються не частіше ніж раз на 80 мс. Чернетка форми
показується іншим учасникам окремо й не перезаписує їхні поля. Після CRUD
операції всі активні сторінки перечитують актуальний список із SQLite.
Після втрати з'єднання користувач може ще до 30 секунд відображатися online,
доки Blazor зберігає circuit для можливого перепідключення.

Форма входу з'являється лише після реального встановлення interactive circuit.
Якщо SignalR не підключився, користувач бачить екран «Підключення…», а не
фальшиво активну форму.

### Pinggy без реєстрації — рекомендований fallback

```powershell
powershell -ExecutionPolicy Bypass -File .\start-public-pinggy.ps1
```

Pinggy використовує системний SSH через дозволений порт `443`, не потребує
signup і друкує HTTP та HTTPS адреси. Передавайте користувачам саме HTTPS URL та
код кімнати. Якщо SSH один раз запитає password, натисніть Enter без пароля.

Основні файли:

- `Components/Pages/Home.razor` — UI, стан сторінки та обробники подій;
- `Models/Material.cs` — модель і правила валідації;
- `Services/MaterialService.cs` — операції CRUD;
- `Services/CollaborationService.cs` — presence, курсори, чернетки й broadcast;
- `Services/UserSession.cs` — окрема сесія користувача для кожного Blazor circuit;
- `Services/RoomAccessService.cs` — перевірка спільного коду кімнати;
- `wwwroot/collaboration.js` — throttled mouse/touch tracking;
- `Data/AppDbContext.cs` — схема EF Core та seed-дані;
- `Data/Migrations` — версія схеми бази;
- `Program.cs` — dependency injection, middleware і запуск;
- `Components/Layout/MainLayout.razor` — MudBlazor layout і навігація.

## Що пришвидшує розробку

- UI та backend пишуться однією мовою — C#;
- спільні моделі, валідація й DI без дублювання в JavaScript;
- компоненти `.razor` схожі на форми/контроли у desktop UI;
- MudBlazor дає готові таблиці, поля, layout, теми та повідомлення;
- EF Core прибирає більшість ручного SQL для типового CRUD;
- hot reload скорочує цикл «змінив → подивився».

## Важливі обмеження Blazor Server

- потрібне стабільне постійне з'єднання браузера із сервером;
- кожна активна вкладка тримає server-side circuit і споживає RAM;
- затримка мережі відчувається на частих UI-подіях;
- масштабування потребує продуманого SignalR hosting і sticky sessions або
  Azure SignalR Service;
- довгі операції не можна виконувати в UI-потоці без async/background processing.

Для внутрішньої корпоративної адмінки Blazor Server часто дуже вдалий: команда
.NET швидко отримує web UI без окремого frontend-стека. Для публічного сайту з
дуже великою кількістю одночасних користувачів архітектуру треба оцінювати окремо.

## EF Core migrations

Переглянути міграції:

```powershell
dotnet ef migrations list --project IDTR.Demo\IDTR.Demo.csproj --startup-project IDTR.Demo\IDTR.Demo.csproj
```

Після зміни моделі створити нову:

```powershell
dotnet ef migrations add <MigrationName> --project IDTR.Demo\IDTR.Demo.csproj --startup-project IDTR.Demo\IDTR.Demo.csproj --output-dir Data\Migrations
```

Застосувати вручну:

```powershell
dotnet ef database update --project IDTR.Demo\IDTR.Demo.csproj --startup-project IDTR.Demo\IDTR.Demo.csproj
```

## Наступні навчальні етапи

1. Додати підтвердження видалення та обробку дубльованого коду.
2. Додати ASP.NET Core Identity, login і ролі `Admin`/`Viewer`.
3. Винести HTTP API в окремий `IDTR.Api` і викликати його з WebApp.
4. Замінити SQLite на PostgreSQL у Docker.
5. Додати інтеграційні тести й GitLab CI.
