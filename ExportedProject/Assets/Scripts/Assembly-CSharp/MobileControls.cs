using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.OnScreen;
using UnityEngine.UI;

/// <summary>
/// Мобильное управление для TimeStop1 (Android).
///
/// Автоматически создаётся при запуске на устройстве с тачскрином
/// (RuntimeInitializeOnLoadMethod — сцены менять не нужно). Управление идёт
/// через виртуальный геймпад (OnScreenStick/OnScreenButton -> <Gamepad>/...),
/// поэтому не конфликтует с UI-касаниями (кнопки меню работают как обычно).
///
/// Схема (карта Player уже содержит биндинги):
///   Move    = <Gamepad>/leftStick   — левый джойстик
///   Look    = <Gamepad>/rightStick  — свайп-зона (правая часть экрана)
///   Jump    = <Gamepad>/buttonSouth
///   LMB/фото= <Gamepad>/buttonWest
///   Interact= <Gamepad>/buttonNorth
///   RMB     = <Gamepad>/buttonEast
///   LMBHold = <Gamepad>/rightTrigger
///   Throw   = <Gamepad>/rightShoulder
///   Pause   = <Gamepad>/start
/// Зум в режиме Focus: dpad вверх/вниз (кнопки +/-), MousePos — касание
/// (Touchscreen уже даёт <Pointer>/position для UI, в Focus-режиме курсор
/// следуют за пальцем через <Touchscreen>/primaryTouch/position).
/// </summary>
public static class MobileControls
{
    private static bool _built;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        if (_built) return;
        bool mobile = Application.isMobilePlatform || InputSystem.GetDevice<Touchscreen>() != null;
        if (!mobile) return;
        _built = true;
        Build();
    }

    private static void Build()
    {
        var root = new GameObject("MobileControls");
        Object.DontDestroyOnLoad(root);

        var canvasGo = new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasGo.transform.SetParent(root.transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 500; // поверх игрового UI, но кнопки меню крупнее по площади
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);

        // --- 1. Зона камеры (Look): правая верхняя часть экрана ---
        var look = MakeZone(canvasGo.transform, "LookZone",
            new Vector2(0.30f, 0.30f), new Vector2(1f, 1f), 0f);
        AddStick(look, "<Gamepad>/rightStick", 240f, new Color(1f, 1f, 1f, 0.04f));

        // --- 2. Джойстик движения: левый нижний угол ---
        var move = MakeZone(canvasGo.transform, "MoveZone",
            new Vector2(0f, 0f), new Vector2(0.30f, 0.55f), 0f);
        AddStick(move, "<Gamepad>/leftStick", 150f, new Color(1f, 1f, 1f, 0.10f));

        // --- 3. Кнопки ---
        // (label, controlPath, anchor, offset, size)
        MakeButton(canvasGo.transform, "JUMP", "<Gamepad>/buttonSouth", new Vector2(0.86f, 0.16f), Vector2.zero, 170);
        MakeButton(canvasGo.transform, "USE",  "<Gamepad>/buttonWest",  new Vector2(0.72f, 0.16f), Vector2.zero, 170);
        MakeButton(canvasGo.transform, "E",    "<Gamepad>/buttonNorth", new Vector2(0.79f, 0.34f), Vector2.zero, 150);
        MakeButton(canvasGo.transform, "R",    "<Gamepad>/buttonEast",  new Vector2(0.94f, 0.34f), Vector2.zero, 130);
        MakeButton(canvasGo.transform, "THROW","<Gamepad>/rightShoulder", new Vector2(0.86f, 0.50f), Vector2.zero, 120);
        MakeButton(canvasGo.transform, "MENU", "<Gamepad>/start", new Vector2(0.94f, 0.92f), Vector2.zero, 130);

        // --- 4. Зум в Focus-режиме: dpad up/down ---
        MakeButton(canvasGo.transform, "+", "<Gamepad>/dpad/up", new Vector2(0.05f, 0.80f), Vector2.zero, 110);
        MakeButton(canvasGo.transform, "–", "<Gamepad>/dpad/down", new Vector2(0.05f, 0.66f), Vector2.zero, 110);

        Debug.Log("[MobileControls] Виртуальный геймпад создан (левый низ — движение, правая часть — камера)");
    }

    // ---------- helpers ----------

    private static GameObject MakeZone(Transform parent, string name, Vector2 aMin, Vector2 aMax, float alpha)
    {
        var go = new GameObject(name, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = aMin;
        rt.anchorMax = aMax;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        if (alpha > 0f)
        {
            var img = go.AddComponent<Image>();
            img.color = new Color(1f, 1f, 1f, alpha);
            img.raycastTarget = true;
        }
        else
        {
            go.AddComponent<Image>().color = Color.clear; // зона без visuals, но ловит drag
        }
        return go;
    }

    private static void AddStick(GameObject zone, string path, float range, Color color)
    {
        var knob = new GameObject("Stick", typeof(RectTransform));
        knob.transform.SetParent(zone.transform, false);
        var rt = knob.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(range * 0.9f, range * 0.9f);
        var img = knob.AddComponent<Image>();
        img.color = color;
        img.raycastTarget = true;

        var stick = knob.AddComponent<OnScreenStick>();
        SetPrivate(stick, "m_ControlPath", path);
        SetPrivate(stick, "m_MovementRange", range);
    }

    private static void MakeButton(Transform parent, string label, string path, Vector2 anchor, Vector2 offset, float size)
    {
        var go = new GameObject("Btn_" + label, typeof(RectTransform));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = anchor;
        rt.anchoredPosition = offset;
        rt.sizeDelta = new Vector2(size, size * 0.75f);
        var img = go.AddComponent<Image>();
        img.color = new Color(1f, 1f, 1f, 0.14f);
        img.raycastTarget = true;

        var btn = go.AddComponent<OnScreenButton>();
        SetPrivate(btn, "m_ControlPath", path);

        var txt = new GameObject("Label", typeof(RectTransform));
        txt.transform.SetParent(go.transform, false);
        var trt = txt.GetComponent<RectTransform>();
        trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f);
        trt.sizeDelta = new Vector2(size, size * 0.6f);
        var t = txt.AddComponent<Text>();
        t.text = label;
        t.color = new Color(1f, 1f, 1f, 0.9f);
        t.fontSize = Mathf.RoundToInt(size * 0.30f);
        t.alignment = TextAnchor.MiddleCenter;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        t.raycastTarget = false;
    }

    private static void SetPrivate(Object c, string field, object value)
    {
        var f = c.GetType().GetField(field,
            System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        if (f != null)
        {
            f.SetValue(c, value);
        }
        else
        {
            Debug.LogWarning($"[MobileControls] поле {field} не найдено в {c.GetType().Name}");
        }
    }
}
