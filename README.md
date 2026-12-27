# Activity Icons

**Windows x64 · Kenshi with Meitou · Russian tooltips**

See what each squad member is doing without switching characters. A small icon appears in the upper left of each portrait. Hover for details. The upper right stays clear for the game's warnings, and you can still click and drag portraits.

![The 21 activity icons, from idle to other actions](preview.png)

[Download Activity Icons 1.1.0 for Windows x64](https://github.com/wanray/Kenshi-Activity-Icons/releases/download/v1.1.0/ActivityIcons-1.1.0-Windows-x64.zip) · [Инструкция на русском](#установка)

## Installation

1. Close the game. Extract the `mods` folder from the release ZIP into your Kenshi directory. Check for `Kenshi\mods\ActivityIcons\ActivityIcons.mod`.
2. Enable **ActivityIcons** in your Meitou launcher profile. The mod uses the native Meitou UI and requires API 11. The original Kenshi client cannot load this overlay.
3. Load a save from the main menu. No world import is needed. To remove the overlay, disable ActivityIcons in the launcher. It writes no save data and issues no orders.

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
| Zz, red arrow, skull | Resting, down or unconscious, dead |
| Speech bubble, padlock, dots | Talking, working on a lock or imprisoned, other activity |

A **black X across the whole portrait** means unconscious. Sleep, knockdown, playing dead and death alone do not trigger it. The X disappears when the character wakes up.

Tooltips are in Russian. Station names, recipes and targets use game data when available. Details may be incomplete for distant characters. Tested in single-player on Windows. The manifest requires Meitou 0.49.1 or later.

## Значки активности

Чёрный X через весь портрет означает, что персонаж без сознания. Крест исчезает, когда персонаж приходит в себя. При обычном сне, падении, притворной смерти и гибели он не появляется. Толщина каждой диагонали составляет около 3 % ширины портрета.

Мод для Windows x64 и штатного интерфейса Meitou от 0.49.1, API 11. В левом верхнем углу портрета отображается текущее действие. Наведите мышь на значок, чтобы увидеть подробности на русском языке. Щелчки и перетаскивание работают как обычно. Правый верхний угол остаётся свободным для штатных предупреждений.

## Установка

1. Закройте клиент. Распакуйте папку `mods` из архива в каталог Kenshi. Файл мода должен лежать в `Kenshi\mods\ActivityIcons\ActivityIcons.mod`.
2. В лаунчере Meitou включите ActivityIcons в нужном профиле. Можно поставить в конец списка.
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
| Zz, красная стрелка вниз, череп | Сон или отдых, потеря сознания или падение, смерть |
| Замок, реплика, многоточие | Действия с замком или плен, разговор, другое действие |

Когда данные доступны, подсказка уточняет название станка и рецепт, цель лечения или охраны, место доставки. Моды с собственными действиями могут передавать свой текст на другом языке. Для удалённых персонажей и в сетевой игре сведения о рабочем месте могут быть неполными. Проверено в одиночной игре.

## Build from source

On Windows x64, install PowerShell 7 and the .NET 8 SDK. Point the script at the installed Meitou folder containing `MeitouClient.dll`. The client and game files are not included.

```powershell
pwsh -File ./Build.ps1 -Client 'C:/path/to/Meitou/versions/0.53.0'
```

The script compiles `Entry.cs` and generates the artwork from `Icons.ps1`. Build output goes to `dist/mods/ActivityIcons`. Copy the resulting ActivityIcons directory into your game's mods folder to install it.
