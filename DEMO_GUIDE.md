# SkillBridge — руководство для демонстрации

## Переменные окружения

Демо-пароли не хранятся в исходниках.

PowerShell:

```powershell
$env:ASPNETCORE_ENVIRONMENT="Development"
$env:SKILLBRIDGE_DEMO_PASSWORD="<укажите тестовый пароль>"
$env:SKILLBRIDGE_ADMIN_EMAIL="<email администраторского demo-аккаунта>"
$env:SKILLBRIDGE_ADMIN_PASSWORD="<укажите тестовый пароль администратора>"
dotnet run --project C:\Users\ulank\OneDrive\Desktop\SkillBridge\SkillBridge.csproj
```

## Адреса demo-пользователей

- Student: `student1@demo.skillbridge.local` до `student10@demo.skillbridge.local`
- Employer: `employer1@demo.skillbridge.local`, `employer2@demo.skillbridge.local`, `employer3@demo.skillbridge.local`
- Admin: задаётся через `SKILLBRIDGE_ADMIN_EMAIL`

Все demo-пользователи создаются только в Development и только при наличии переменных пароля.

Не показывайте и не записывайте реальные пароли в исходники или README.
