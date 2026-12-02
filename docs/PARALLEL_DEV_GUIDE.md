# Руководство

## 🔴 Вадим — Паттерн Наблюдатель (Observer)

**Задача:** переделать Proxy в Observer. Вкл/Выкл через меню.

**Что делать:**

1. `Battlefield` добавляет реализацию `IBattleSubject` — список наблюдателей, методы `Subscribe / Unsubscribe`
2. Вместо прямых вызовов `OnUnitDied?.Invoke(...)` — цикл по всем подписчикам с вызовом `observer.OnUnitDied(...)`
3. Старые прокси (`DamageLoggerProxy`, `DeathBeepProxy`) переделываются в наблюдатели: `DamageLoggerObserver`, `DeathSoundObserver` — оба реализуют `IBattleObserver`
4. В `GameService` при запуске боя: подписываешь активные наблюдатели, при завершении — отписываешь
5. `ConfigurationManager` хранит флаги "логирование вкл" / "звук вкл", `GameService` читает их и решает, какие наблюдатели подписывать
6. В меню добавляешь пункт "Настройки" → включить/выключить логирование и звук

**Файлы только твои:**
- `Engine/Battlefield.cs` — добавить `IBattleSubject`, заменить события
- `Models/Proxies/DamageLoggerProxy.cs` → переименовать/переписать в `DamageLoggerObserver`
- `Models/Proxies/DeathBeepProxy.cs` → переименовать/переписать в `DeathSoundObserver`
- `Engine/GameService.cs` — подписка/отписка наблюдателей
- `Engine/ConfigurationManager.cs` — флаги вкл/выкл

**Интерфейсы которые ты создаёшь и пушишь первым:**
- `IBattleObserver` — контракт наблюдателя (нужен Лоренсу и Диане)
- `IBattleSubject` — контракт издателя (нужен всем для Subscribe)
- `IBattleFormation` — контракт стратегии построения (нужен Диане)

---

## 🟠 Вика — Паттерн Декоратор (LightInfantry + баффы)

**Задача:** лёгкий пехотинец как оруженосец — надевает баффы на тяжёлого пехотинца.

**Что делать:**

1. Создать 4 класса баффов в `Models/Buffs/`: `HorseBuff`, `SpearBuff`, `ShieldBuff`, `HelmBuff`
   - Каждый бафф — это обёртка-декоратор поверх `HeavyInfantry` (или хранится как список на нём)
   - `ShieldBuff`, `HelmBuff` — дают бонус к `Defense`
   - `HorseBuff` — бонус к `AttackDamage` и `Defense`
   - `SpearBuff` — бонус к `AttackDamage`
2. В `LightInfantry` добавить `ISpecialAbility` → метод `PerformAbility`:
   - Способность срабатывает только если рядом стоит `HeavyInfantry` (проверяй по индексу в армии)
   - Случайным образом выбирается один из неактивных баффов и надевается
   - Бафф нельзя надеть дважды (проверка по типу/имени)
3. В `HeavyInfantry` хранить список активных баффов, применять их при расчёте урона и защиты
4. В методе `TakeDamage` у `HeavyInfantry` — после получения урона для каждого активного баффа бросать `Random` и возможно снимать его

**Файлы только твои:**
- `Models/Units/LightInfantry.cs`
- `Models/Units/HeavyInfantry.cs`
- `Models/Buffs/` — новая папка с 4 классами баффов

**Зависимости:** ничего нового не нужно, только уже существующий `ISpecialAbility`

---

## 🔵 Диана — Клонирование + Построения



Клонирование (сообщение об успехе/неудаче)

1. В `Wizard.cs` в методе `PerformAbility` добавить событие через `OnSpecialAbilityUsed`
2. delta = 0 если клон создан, delta = -1 (условно) 
3. Обработку вывода "клонирование успешно/нет" делаешь в наблюдателе



**`BridgeFormation`** — узкий мост:
- `GetFrontUnit` → первый живой в списке армии
- `OnUnitDied` → ничего не делает, следующий автоматически становится первым
- `CanUseSpecialAbility` → юнит не стоит на позиции 0

**`WideBridgeFormation`** — широкий мост (3 бойца):
- Армия делится на 3 колонны; `GetFrontUnit` → первый живой в каждой колонне
- `OnUnitDied` → в колонне погибшего подтягивается следующий из горизонталей ниже; если колонна пуста и некого поставить — остаётся брешь
- `CanUseSpecialAbility` → в колонне юнита нет живых перед ним

**`WallFormation`** — стенка на стенку:
- `GetFrontUnit` → первый живой в каждой строке
- `OnUnitDied` → следующий из той же колонны двигается вперёд
- `CanUseSpecialAbility` → перед юнитом в той же колонне нет живых

**Файлы только твои:**
- `Engine/Formations/BridgeFormation.cs` — новый
- `Engine/Formations/WideBridgeFormation.cs` — новый
- `Engine/Formations/WallFormation.cs` — новый
- `Models/Proxies/DamageLoggerProxy.cs` — только вывод "кто нанёс урон" 
- `Models/Units/Wizard.cs` — только сообщение о клонировании


---

## 🟢 Лоренс — Ничья после 10 ходов без изменения HP

**Задача:** если за 10 раундов суммарное HP обеих армий не изменилось — объявить ничью.

**Что делать:**

Хранить `_roundsWithoutDamage` (счётчик) и `_lastTotalHp` (суммарное HP)
 В `OnUnitAttacked` и `OnSpecialAbilityUsed` — если delta > 0 сбросить счётчик и обновить `_lastTotalHp`
Добавить метод `CheckDraw()` — вызывается из `GameEngine` в конце каждого раунда
Если счётчик достиг 10 → `GameEngine` останавливает бой и выводит "Ничья!"

**Файлы только твои:**
- `Engine/DrawDetector.cs` — новый
- `Engine/GameEngine.cs` — добавить вызов `CheckDraw()` в конце раунда

---



## Конфликтные файлы

| Файл | Кто трогает | Решение |
|---|---|---|
| `Battlefield.cs` | Вадим (Observer), Вадим (Formation) | Один человек, нет конфликта |
| `Wizard.cs` | Диана (сообщение о клоне) | Только Диана |
| `GameEngine.cs` | Лоренс (CheckDraw) | Только Лоренс |
| `GameService.cs` | Вадим (Subscribe/Unsubscribe) | Только Вадим |
