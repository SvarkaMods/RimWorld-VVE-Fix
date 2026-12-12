 VVE Fix (Optimized + Doors DLL) for RimWorld 1.6

This is a complete compatibility patch for Vanilla Vehicles Expanded (VVE) and Vehicle Framework (VF) 1.7+. It restores vehicle loading, fixes the architect menu, removes the broken Scytheman, patches broken garage doors via a custom C# DLL, and optimizes blueprint tooltips to prevent UI lag.

 Fixes:
- Restores vehicle loading and assigns accurate roles (Driver, Gunner, Passenger).
- Fixes the architect menu UI (removes empty squares and placement freezes).
- Completely removes the broken 'Scytheman' rocket vehicle.
- Includes a custom C# DLL patch that fixes automatic garage doors without breaking animations.
- Optimizes tooltips for vehicle blueprints (removes micro-stutters on older CPUs).
- Suppresses false-positive error spam from the Customize Weapon (CWF) mod.

 Installation:
1. Download the `.zip` from the **Releases** section on the right.
2. Extract the `VVE_Fix` folder into your RimWorld `Mods` folder.
3. Enable the mod in-game. It must load **AFTER** VVE and Vehicle Framework.

Note:** The C# DLL was generated with AI assistance (DeepSeek) but fully tested manually on a 70+ modded save.

---
 Подробное описание на русском

VVE Fix (Optimized + Doors DLL)** — это полноценный патч-восстановление для Vanilla Vehicles Expanded (VVE), который возвращает транспорту работоспособность на новых версиях Vehicle Framework (VF 1.7+).

Патч создавался вручную, с нуля, на слабом компьютере (Intel Q8200, 4 ГБ ОЗУ) и протестирован в реальной колонии с более чем 70 модами. Он решает целый комплекс багов, из-за которых машины, меню и двери полностью ломались.

 Какую проблему решает мод?
После обновления Vehicle Framework до версии 1.7 структура файлов изменилась, и старый VVE перестал с ней работать. Игроки столкнулись с пустым меню строительства, зависанием игры при клике на чертежи, сломанными гаражными дверями (ошибка `OpenedOpened`), лагами при наведении на иконки машин и невозможностью строить транспорт.

### ? Что делает этот мод?
1. **Восстановление машин (XML):** Умное распределение ролей (водитель, стрелок, пассажиры) в зависимости от количества турелей. Исправлена категория в меню.
2. **Удаление сломанной Scytheman (XML):** Полностью убирает ракетницу, которая вызывала ошибки и ломала зум.
3. **Гаражные двери (C# DLL):** Перехватывает опечатку `OpenedOpened`, сохраняя оригинальную анимацию и кнопку «Закрыть».
4. **Оптимизация тултипов (C# DLL):** Убирает микро-фризы при наведении на чертежи машин в меню строительства (отключает тяжелый расчет статов).
5. **Глушилка ошибок (C# DLL):** Убирает спам от Customize Weapon (CWF), экономя ресурсы процессора.

Установка
1. Скачайте архив (`.zip`) в разделе **Releases** справа.
2. Распакуйте папку `VVE_Fix` в вашу папку `Mods`.
3. Включите мод в игре. **Важно:** `VVE Fix` должен стоять **ПОСЛЕ** `Vanilla Vehicles Expanded` и `Vehicle Framework`.

Примечание: Код DLL был написан с помощью ИИ (DeepSeek) и протестирован вручную. Приятной игры! 
