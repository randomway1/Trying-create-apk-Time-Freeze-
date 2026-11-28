# TimeStop1 — мобильная версия (Android) с исходным кодом

Полный Unity-проект, восстановленный из Windows-сборки игры **TimeStop1**
(by mawiedz), настроенный для сборки APK под Android, с добавленным сенсорным
управлением.

- Оригинал: Unity **2022.1.23f1**, URP 13.1.x, Input System, TextMeshPro, Zenject, DOTween
- Проект: та же версия Unity (2022.1.23f1), 2 сцены (MainMenu + игровая),
  все 3D-модели, текстуры, анимации, звуки и **декомпилированный исходный код C#**
  (146 классов игры, включая систему «стопа времени»).

---

## 1. Что внутри

```
ExportedProject/
├── Assets/
│   ├── Scenes/            MainMenu.unity, New Scene.unity (игровая сцена)
│   ├── Scripts/
│   │   └── Assembly-CSharp/   исходники игры (декомпилированы) + MobileControls.cs
│   ├── Plugins/           DLL: Zenject, DOTween, Unity.InputSystem, URP, TMP и др.
│   │                      (оставлены как сборки — на них ссылаются сцены/ассеты)
│   ├── Shader/            настоящие шейдеры URP/TMP (GUID заглушек сохранены)
│   ├── Material/ Mesh/ Texture2D/ AnimationClip/ AudioClip/ Font/ ...
│   ├── MonoBehaviour/     ScriptableObject-ы: URP-ассеты, InputActions.asset и т.д.
│   ├── Editor/            BuildAndroidAPK.cs (автосборка)
│   └── Resources/         TMP Settings, шрифты и пр.
├── Packages/
│   ├── manifest.json
│   ├── com.unity.render-pipelines.universal/   шейдерная часть URP 13.1.7 (vendored)
│   └── com.unity.render-pipelines.core/        ShaderLibrary core (vendored)
└── ProjectSettings/       настроено под Android (IL2CPP, ARM64+ARMv7, ландшафт)
```

## 2. Как собрать APK

1. **Установите Unity 2022.1.23f1** (Unity Hub → Installs → Install Editor →
   Archive: 2022.1.23f1). При установке отметьте модуль **Android Build Support**
   (включая SDK/NDK и OpenJDK — Unity поставит всё сам).
2. Откройте папку `ExportedProject` как проект (Unity Hub → Add → выбрать папку → Open).
   Первый импорт займёт несколько минут.
3. Если Unity предложит установить пакет TextMeshPro — соглашайтесь
   (или Window → TextMeshPro → Import TMP Essential Resources).
4. Соберите APK одним из способов:
   - **из редактора**: меню `TimeStop → Build Android APK` — APK появится в `Builds/TimeStop1.apk`;
   - **меню**: `File → Build Settings → Android → Switch Platform → Build`;
   - **из командной строки** (Windows):
     ```
     "C:\Program Files\Unity\Hub\Editor\2022.1.23f1\Editor\Unity.exe" ^
       -batchmode -quit -projectPath <путь к ExportedProject> ^
       -executeMethod BuildAndroidAPK.Build -logFile build.log
     ```
5. Готовый `TimeStop1.apk` скопируйте на телефон и установите
   (разрешите установку из неизвестных источников).

## 3. Управление на телефоне

Управление создаётся автоматически при запуске на устройстве с тачскрином
(`MobileControls.cs`, RuntimeInitializeOnLoadMethod) — сцены не менялись.

| Элемент экрана | Кнопка | Действие в игре |
|---|---|---|
| Левый нижний угол | джойстик | Движение (WASD) |
| Правая часть экрана | свайп-зона | Камера (мышь) |
| JUMP | прыжок | Space |
| USE | взаимодействие / фото | ЛКМ |
| E | взаимодействие | E |
| R | контекстное (Focus) | ПКМ |
| THROW | бросок предмета | Q |
| MENU | пауза | Esc |
| + / – (слева) | зум в режиме осмотра | колесо мыши |

Меню — обычные UI-кнопки, работают касанием (UI-карта уже содержит touch-биндинги).

## 4. Что сделано при восстановлении

1. **AssetRipper**: экспорт сборки → Unity-проект (сцены, ассеты, декомпиляция Assembly-CSharp).
2. **Шейдеры**: заглушки AssetRipper заменены настоящими шейдерами URP 13.1.7 /
   TMP 3.0.6 с сохранением GUID — все ссылки материалов остались валидными.
   Include-файлы URP/Core вендорены в `Packages/` (пути `Packages/com.unity.render-pipelines.*`).
3. **Ссылки на скрипты**: оставлены как ссылки на DLL в `Assets/Plugins`
   (Zenject, DOTween, InputSystem, TMP, URP) — сцены и ассеты ссылаются на них
   по GUID, поэтому пересборка структуры не потребовалась.
4. **Мобильное управление**: `MobileControls.cs` — виртуальный геймпад через
   OnScreenStick/OnScreenButton (Input System), не конфликтует с UI; в
   `InputActions.cs`/`InputActions.asset` добавлены биндинги геймпада
   (buttonSouth=Jump, buttonWest=USE, buttonNorth=E, buttonEast=R, start=MENU,
   rightShoulder=THROW, rightTrigger=удержание, dpad=зум, rightStick=камера).
5. **Настройки Android**: IL2CPP, ARMv7+ARM64, ландшафтная ориентация,
   bundle id `com.DefaultCompany.TimeStop1`; `Hidden/Pixelize` добавлен в
   preloaded shaders (он ищется через `Shader.Find` в рантайме).
6. **Очистка**: удалены дубли firstpass-исходников DOTween (весь DOTween — в DLL).

## 5. Известные ограничения

- **Шейдеры Shader Graph** (Shader Graphs_Dick, _Guy, _StandardSkin, _Fade* и др.)
  остались заглушками: исходники Shader Graph не восстановимы из сборки.
  Материалы на них будут рендериться упрощённо (аледо-текстура без кастомных
  эффектов). Визуально игра будет отличаться от оригинала: нет «затухания»
  моделей при стопе времени (Fade-шейдеры), кастомной кожи/глаз.
  При желании их можно пересоздать в Shader Graph вручную по Properties
  (они сохранены в файлах заглушек).
- **Названия классов/полей**: код декомпилирован — локальные переменные
  названы автоматически (vector, num), но логика 1:1 с оригиналом.
- Требуется именно **Unity 2022.1.x** (файлы проекта в формате этой версии;
  2022.1.23f1 — та же, что собирала оригинал).
- Тестирование на устройстве не выполнялось (проект собран в песочнице без
  Unity/Android SDK). Если APK не соберётся с первого раза — пришлите текст
  ошибки из `build.log`, доработаю.

## 6. Структура исходников игры (для доработки)

Ключевые классы в `Assets/Scripts/Assembly-CSharp/`:
- `MainMenu`, `Gallery`, `PauseMenu` — меню
- `Movement`, `MouseLook`, `JumpHandler`, `Raycaster` — игрок
- `StopTime`, `TimeManager`, `ScreenEffects` — механика стопа времени
- `Girl`, `GirlStateMachine`, `GirlAiManager`, `GirlReactions` — NPC
- `ArtCamera`, `ArtworksDB`, `ArtViewChecker` — фотомеханика и галерея
- `ClothesManager`, `HeldItemManager`, `FocusHandler` — взаимодействия
- `SaveManager`, `SoundManager`, `EventManager` — сервисы
- `MobileControls` — добавленное мобильное управление

Оригинальная Windows-сборка: `TimeStopWindows/` (в архиве `wafds.zip`).
