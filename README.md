# VVE Fix (Optimized + Doors DLL) for RimWorld 1.6

This is a complete compatibility patch for Vanilla Vehicles Expanded (VVE) and Vehicle Framework (VF) 1.7+. It restores vehicle loading, fixes the architect menu, removes the broken Scytheman, and patches broken garage doors via a custom C# DLL.

### Fixes:
- Restores vehicle loading and driver/gunner roles (XML).
- Fixes the architect menu UI (removes empty squares and placement freezes).
- Completely removes the broken 'Scytheman' rocket vehicle (XML).
- Includes a custom C# DLL patch that fixes the automatic garage doors (`OpenedOpened` bug) without breaking their animations!
- Suppresses false-positive error spam from the Customize Weapon (CWF) mod.

### Installation:
1. Download the `.zip` from the **Releases** section on the right.
2. Extract the `VVE_Fix` folder into your RimWorld `Mods` folder.
3. Enable the mod in-game. It must load **AFTER** VVE and Vehicle Framework.

**Note:** The C# DLL was generated with AI assistance (DeepSeek) but fully tested manually on a 70+ modded save.

---
## ???? Подробное описание на русском

**VVE Fix (Optimized + Doors DLL)** — это полноценный патч-восстановление для Vanilla Vehicles Expanded (VVE), который возвращает транспорту работоспособность на новых версиях Vehicle Framework (VF 1.7+).

Патч создавался вручную, с нуля, на слабом компьютере (Intel Q8200, 4 ГБ ОЗУ) и протестирован в реальной колонии с более чем 70 модами. Он решает не одну проблему, а целый комплекс багов, из-за которых машины, меню и двери полностью ломались.

### ??? Какую проблему решает мод?
После обновления Vehicle Framework до версии 1.7 структура XML-файлов изменилась, и старый VVE перестал с ней работать. Игроки столкнулись с пустым меню строительства, зависанием игры при клике на чертежи, сломанными гаражными дверями (ошибка `OpenedOpened`) и невозможностью строить транспорт.

### ? Что делает этот мод?
1. **Восстановление загрузки машин (XML):** Переписаны устаревшие теги на новые. Восстановлены роли водителя и стрелка (турели). Исправлена категория в меню архитектора, чтобы чертежи машин не висели в воздухе.
2. **Удаление сломанной машины Scytheman (XML):** Ракетная установка вызывала критическую ошибку и ломала зум. Патч полностью удаляет её и её чертёж из игры.
3. **Исправление гаражных дверей через C# DLL (Главная фишка):** В коде VVE была опечатка (игра искала дверь `OpenedOpened`). Написана собственная Harmony-библиотека на C# (`VVEFixDLL.dll`), которая перехватывает этот запрос и подменяет его на правильный `Opened`. Благодаря этому сохраняется оригинальная анимация дверей, кнопка «Закрыть» работает, а ошибки исчезают.
4. **Глушилка ошибок оружия (C# DLL):** Мод Customize Weapon (CWF) выдавал спам ошибок. Наша DLL перехватывает их и молча игнорирует, экономя ресурсы процессора.

### ?? Установка
1. Скачайте архив (`.zip`) в разделе **Releases** справа.
2. Распакуйте папку `VVE_Fix` в вашу папку `Mods`.
3. Включите мод в игре. **Важно:** в списке модов `VVE Fix` должен стоять **ПОСЛЕ** `Vanilla Vehicles Expanded` и `Vehicle Framework`.

**Примечание:** Код DLL был написан с помощью ИИ (DeepSeek) и протестирован вручную. Приятной игры! ??
