# 🚀 Розгортання на Render.com (БЕЗ GitHub!)

## Варіант 1: Через Render.com GitHub Connector (найпростіше)

1. Перейди на https://render.com
2. Натисни "New +" → "Web Service"
3. Вибери "Build and deploy from a Git repository"
4. Натисни "Connect GitHub"
5. Авторизуй GitHub
6. Вибери цей репозиторій
7. Render автоматично знайде `render.yaml` і розгорне!

URL буде: https://idtr-demo.onrender.com

---

## Варіант 2: Через ZIP (найшвидше, БЕЗ GitHub!)

1. Скачай цей проект як ZIP
2. На https://render.com натисни "New +" → "Web Service"  
3. Натисни "Deploy an existing image"
4. Скопіюй: `https://raw.githubusercontent.com/yourusername/idtr-demo/main/render.yaml`
5. (Або вивантаж ZIP і натисни "Deploy from a Git repo" без GitHub connection)

---

## Варіант 3: Через Railway.app (тж просто)

1. Перейди на https://railway.app
2. Натисни "New Project" → "Deploy from GitHub"
3. (Потрібен GitHub, але дається при першому Login)
4. Railway знайде `railway.json` і розгорне!

---

## ⚙️ Налаштування

- **Порт:** 8080
- **Код доступу:** demo-room-code
- **Час запуску:** ~2-3 хвилини

После розгортання отримаєш посилання на кшталт:
```
https://idtr-demo.onrender.com
```

Можеш заходити з телефона через це посилання!

---

## 📱 Як зайти з телефона

1. Відкрий браузер на телефоні
2. Перейди на: `https://idtr-demo.onrender.com`
3. Введи код доступу: `demo-room-code`
4. Готово! 🎉
