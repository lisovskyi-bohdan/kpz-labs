# Лабораторна робота № 2. Патерн «Фабричний метод»

**Варіант 21:** фабричний метод для виробництва різних пасажирських літаків. Літаки відрізняються фірмою-виробником.

## Структура рішення

- **Airplanes.Library** (DLL) — класи патерну:
  - `Airplane` — абстрактний продукт (літак);
  - `Boeing737`, `AirbusA320`, `EmbraerE195`, `AntonovAn158` — конкретні продукти;
  - `AirplaneFactory` — творець з фабричним методом `CreateAirplane()` та загальним процесом `ProduceAirplane()`;
  - `BoeingFactory`, `AirbusFactory`, `EmbraerFactory`, `AntonovFactory` — конкретні творці.
- **Airplanes.App** (консольний застосунок) — клієнт `Airline` (авіакомпанія) та меню-каталог виробників.

## Запуск

Відкрити `Airplanes.sln` у Visual Studio 2022 та натиснути F5.
