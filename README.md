# Терминал пополнения счета "Говорун Мобайл"

Дисциплина: Разработка программных модулей
Вариант: 17 - Терминал пополнения счета "Говорун Мобайл" (мобильный оператор)
Стек: C#, Windows Forms, .NET 10, Visual Studio

## Описание
Настольное приложение для терминала оплаты мобильного оператора "Говорун Мобайл".
Основные функции программы:
- ввод номера телефона (10-11 цифр) и проверка формата;
- выбор фиксированной суммы из списка или ручной ввод от 50 до 15 000 руб.;
- просмотр тарифов оператора и инструкции из папки `help/`;
- оплата пополнения с покадровой анимацией прогресса (таймер 120 мс с остановкой после завершения);
- звуковые сигналы на базе `SoundPlayer` из папки `media/`;
- ведение истории операций за сессию и удаление выбранных записей.

## Управление с клавиатуры
- `Enter` - выполнить пополнение счета;
- `Delete` - удалить выбранную запись из истории;
- `F1` - открыть или закрыть справку;
- `Esc` - закрыть справку или очистить поля ввода;
- `+` - увеличить сумму пополнения на 100 руб.

## Схемы проекта

### 1. Диаграмма вариантов использования (Use Case)
![Диаграмма Use Case](docs/use_case.png)

### 2. UML-диаграмма классов
![UML-диаграмма классов](docs/uml_class.png)

### 3. Схема взаимодействия пользователя
![Схема взаимодействия пользователя](docs/user_interaction.png)

## Структура репозитория
```text
Speak-mobile/
├── .gitignore
├── GovorunMobileTerminal.sln
├── README.md
├── docs/
│   ├── use_case.png
│   ├── uml_class.png
│   └── user_interaction.png
├── help/
│   ├── instruction.txt
│   └── tariffs.txt
├── media/
│   ├── beep.wav
│   ├── error.wav
│   ├── welcome.wav
│   ├── topup_success.wav
│   └── progress_frames/
├── src/
│   ├── GovorunMobileTerminal.csproj
│   ├── Program.cs
│   ├── MainForm.cs
│   ├── MainForm.Designer.cs
│   ├── Models/
│   ├── Controllers/
│   └── Modules/
└── tests/
    ├── GovorunMobileTerminal.Tests.csproj
    ├── PhoneAndTariffTests.cs
    ├── TopUpControllerTests.cs
    └── ModulesTests.cs
```

## Запуск и тесты
### Visual Studio
1. Откройте `GovorunMobileTerminal.sln` в Visual Studio 2022+.
2. Нажмите **F5** для запуска приложения или **Test -> Run All Tests** для проверки тестов.

### .NET CLI
```bash
dotnet test GovorunMobileTerminal.sln -c Release
cd src
dotnet run
```
