# Activity Icons Meitou

**Windows x64 · Kenshi with Meitou · Russian tooltips**

See what each squad member is doing without switching characters. A small icon appears in the upper left of each portrait. Hover for details. The upper right stays clear for the game's warnings, and you can still click and drag portraits.

![The 21 activity icons, from idle to other actions](preview.png)

[Download Activity Icons Meitou 1.1.5 for Windows x64](https://github.com/wanray/Kenshi-Activity-Icons/releases/download/v1.1.5/ActivityIconsMeitou-1.1.5-Windows-x64.zip) · [Инструкция на русском](#установка)

## Installation

Upgrading from 1.1.0? Disable the old **ActivityIcons** entry before enabling **ActivityIconsMeitou**. Use only one copy of the mod.

1. Close the game. Extract the `mods` folder from the release ZIP into your Kenshi directory. Check for `Kenshi\mods\ActivityIconsMeitou\ActivityIconsMeitou.mod`.
2. Enable **ActivityIconsMeitou** in your Meitou launcher profile. The mod uses the native Meitou UI and requires API 11. The original Kenshi client cannot load this overlay.
3. Load a save from the main menu. No world import is needed. To remove the overlay, disable ActivityIconsMeitou in the launcher. It writes no save data and issues no orders.

## Reading the icons

| Symbol | Meaning |
|---|---|
| Yellow pause | Idle |
| Orange triangle | Idle with a blocked job. Hover to see the first reported obstacle. |
| Arrows or trail | Moving or following |
| Crate or person carrying a load | Hauling items or carrying someone |
| Pickaxe, hammer, gear | Mining or prospecting, building or repairing, operating a station |
| Sprout, book | Farming or researching |
| Green cross | Giving medical aid |
| Swords, shield, dumbbell | Fighting, guarding or training |
| Zz, red arrow | Resting, down or unconscious |
| Red # | Imprisoned in a cage |
| Beige padlock | Picking a lock or removing shackles. The padlock replaces the # while picking the cage lock. |
| Speech bubble, dots | Talking, other activity |

The full-portrait black X is off by default. Enable **Чёрный крест при потере сознания** in the ActivityIconsMeitou settings to show it while a character is unconscious. The small red arrow and tooltip remain visible in either mode.

Tooltips are in Russian. Station names, recipes and targets use game data when available. Details may be incomplete for distant characters. Tested in single-player on Windows with Meitou 0.59.2. The manifest requires Meitou 0.53.0 or later.

## Значки активности

В настройках ActivityIconsMeitou можно включить **«Чёрный крест при потере сознания»**. По умолчанию он выключен. Красная стрелка и подсказка «Без сознания» видны в обоих режимах. При обычном сне, падении и притворной смерти крест не появляется.

Мод для Windows x64 и штатного интерфейса Meitou от 0.53.0, API 11. В левом верхнем углу портрета отображается текущее действие. Наведите мышь на значок, чтобы увидеть подробности на русском языке. Щелчки и перетаскивание работают как обычно. Правый верхний угол остаётся свободным для штатных предупреждений.

## Установка

При обновлении с 1.1.0 отключите старый **ActivityIcons** перед включением **ActivityIconsMeitou**. Используйте только одну копию мода.

1. Закройте клиент. Распакуйте папку `mods` из архива в каталог Kenshi. Файл мода должен лежать в `Kenshi\mods\ActivityIconsMeitou\ActivityIconsMeitou.mod`.
2. В лаунчере Meitou включите ActivityIconsMeitou в нужном профиле. Можно поставить в конец списка.
3. Из главного меню загрузите игру с текущим набором модов. Импорт мира не требуется. Для первого сохранения используйте отдельный слот.

Для отключения снимите отметку с мода в лаунчере. Мод не хранит данные в сохранении и не выдаёт команды персонажам. В оригинальном клиенте Kenshi значки работать не будут.

## Как читать значки

| Значок | Что происходит |
|---|---|
| Жёлтая пауза | Персонаж бездействует |
| Оранжевый треугольник | Персонаж простаивает, и игра сообщила о препятствии хотя бы для одного включённого задания. В подсказке указана первая доступная причина |
| Две стрелки или след со стрелкой | Перемещение или следование за целью |
| Мечи, щит, гантель | Бой, охрана или тренировка |
| Кирка, молоток, шестерня | Добыча или разведка ресурсов, строительство или ремонт, работа за станком |
| Ящик, фигура с грузом | Переноска предметов или персонажа |
| Росток, книга | Земледелие или исследование |
| Зелёный крест | Персонаж оказывает помощь |
| Zz, красная стрелка вниз | Сон или отдых, потеря сознания или падение |
| Красная решётка # | Персонаж сидит в клетке |
| Бежевый замок | Персонаж взламывает замок или снимает кандалы. Во время взлома собственной клетки замок заменяет решётку |
| Реплика, многоточие | Разговор, другое действие |

Когда данные доступны, подсказка уточняет название станка и рецепт, цель лечения или охраны, место доставки. Моды с собственными действиями могут передавать свой текст на другом языке. Для удалённых персонажей и в сетевой игре сведения о рабочем месте могут быть неполными. Проверено в одиночной игре на Meitou 0.59.2.

## Build from source

On Windows x64, install PowerShell 7 and the .NET 8 SDK. Point the script at the installed Meitou folder containing `MeitouClient.dll`. The client and game files are not included.

```powershell
pwsh -File ./Build.ps1 -Client 'C:/path/to/Meitou/versions/0.59.2'
```

The script compiles `Entry.cs` and generates the artwork from `Icons.ps1`. Build output goes to `dist/mods/ActivityIconsMeitou`. Copy the resulting ActivityIconsMeitou directory into your game's mods folder to install it.
