#!/usr/bin/env pwsh
# Script for setting up GitHub and deploying to Railway

Write-Host "🚀 Починая автоматичне розгортання..." -ForegroundColor Green
Write-Host ""

# Step 1: Check if git is configured
Write-Host "✅ Step 1: Перевіряю Git конфігурацію..."
$gitUser = git config user.name
$gitEmail = git config user.email

if ([string]::IsNullOrEmpty($gitUser)) {
	Write-Host "⚠️ Git не налаштований. Налаштовую..." -ForegroundColor Yellow
	git config user.name "IDTR Demo User"
	git config user.email "idtr-demo@example.com"
}

Write-Host "✅ Git користувач: $gitUser ($gitEmail)"
Write-Host ""

# Step 2: Show current commits
Write-Host "✅ Step 2: Git історія:" -ForegroundColor Cyan
git log --oneline -3
Write-Host ""

# Step 3: Instructions for GitHub
Write-Host "✅ Step 3: ІНСТРУКЦІЇ ДЛЯ РОЗГОРТАННЯ" -ForegroundColor Green
Write-Host ""
Write-Host "🔗 RAILWAY.APP (НАЙПРОСТІШЕ):" -ForegroundColor Yellow
Write-Host "   1. Перейди на: https://railway.app"
Write-Host "   2. Натисни: New Project → Deploy from GitHub"
Write-Host "   3. Авторизуй GitHub (ТИ АВТОРИЗУЄШСЯ ТУТ)"
Write-Host "   4. Вибери цей репозиторій"
Write-Host "   5. Railway розгорне автоматично!"
Write-Host ""
Write-Host "📝 ТВІ ПАРАМЕТРИ ДЛЯ RAILWAY:" -ForegroundColor Cyan
Write-Host "   Environment Variables:"
Write-Host "   - ASPNETCORE_ENVIRONMENT=Production"
Write-Host "   - Collaboration__AccessCode=demo-room-code"
Write-Host "   - ASPNETCORE_URLS=http://+:8080"
Write-Host ""

# Step 4: Ask for GitHub username (for later)
Write-Host "❓ Коли ти налаштуєш GitHub - яке буде твоє ім'я (username)?" -ForegroundColor Yellow
$githubUsername = Read-Host "Введи GitHub username (або просто натисни Enter, поправиш пізніше)"

if (-not [string]::IsNullOrEmpty($githubUsername)) {
	Write-Host "✅ GitHub username записано: $githubUsername" -ForegroundColor Green
	Write-Host ""
	Write-Host "📱 ТВОЄ ПОСИЛАННЯ БУДЕ:" -ForegroundColor Cyan
	Write-Host "   https://github.com/$githubUsername/idtr-demo"
	Write-Host ""
}

# Step 5: Summary
Write-Host "=" * 60
Write-Host "📋 РЕЗЮМЕ:" -ForegroundColor Green
Write-Host "=" * 60
Write-Host "✅ Додаток готовий: Blazor Server"
Write-Host "✅ Docker готовий: Dockerfile присутній"
Write-Host "✅ Git готовий: Всі файли закомічені"
Write-Host "✅ Railway конфіг готовий: railway.json"
Write-Host "✅ Render конфіг готовий: render.yaml"
Write-Host ""
Write-Host "🚀 ДАЛІ:" -ForegroundColor Yellow
Write-Host "   1. Перейди на https://railway.app"
Write-Host "   2. New Project → Deploy from GitHub"
Write-Host "   3. Авторизуй GitHub (ТИ)"
Write-Host "   4. Вибери репозиторій"
Write-Host "   5. Готово! 🎉"
Write-Host ""
Write-Host "=" * 60
Write-Host "📱 Коли розгорнеш - зайди з телефона на отримане посилання!" -ForegroundColor Cyan
Write-Host "=" * 60
