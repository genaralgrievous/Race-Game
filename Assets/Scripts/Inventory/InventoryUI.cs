using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD display showing coins, lap, speed, power-up, and position.
/// Creates all UI elements programmatically.
/// </summary>
public class InventoryUI : MonoBehaviour
{
    private Text coinText;
    private Text lapText;
    private Text powerUpText;
    private Text positionText;
    private Image speedBar;
    private Canvas canvas;

    void Start()
    {
        CreateCanvas();
        CreateCoinDisplay();
        CreateLapDisplay();
        CreatePowerUpDisplay();
        CreatePositionDisplay();
        CreateSpeedBar();
        SubscribeToEvents();
    }

    void CreateCanvas()
    {
        GameObject canvasObj = new GameObject("HUD_Canvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 10;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.GetComponent<CanvasScaler>().referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();
    }

    void CreateCoinDisplay()
    {
        // Background panel
        GameObject panel = CreatePanel("CoinPanel", new Vector2(0, 1), new Vector2(0, 1),
            new Vector2(20, -20), new Vector2(220, 60));

        coinText = CreateText(panel.transform, "CoinText",
            "Coins: 0", 28, TextAnchor.MiddleLeft,
            new Vector2(10, 0), new Vector2(200, 50));
        coinText.color = new Color(1f, 0.85f, 0f); // gold
    }

    void CreateLapDisplay()
    {
        GameObject panel = CreatePanel("LapPanel", new Vector2(1, 1), new Vector2(1, 1),
            new Vector2(-220, -20), new Vector2(200, 60));

        lapText = CreateText(panel.transform, "LapText",
            "Lap: 0/5", 28, TextAnchor.MiddleRight,
            new Vector2(-10, 0), new Vector2(180, 50));
        lapText.color = Color.white;
    }

    void CreatePowerUpDisplay()
    {
        GameObject panel = CreatePanel("PowerUpPanel", new Vector2(0.5f, 0), new Vector2(0.5f, 0),
            new Vector2(-100, 20), new Vector2(200, 60));

        powerUpText = CreateText(panel.transform, "PowerUpText",
            "Power-Up: None", 24, TextAnchor.MiddleCenter,
            new Vector2(0, 0), new Vector2(190, 50));
        powerUpText.color = new Color(0.3f, 0.9f, 1f); // cyan
    }

    void CreatePositionDisplay()
    {
        GameObject panel = CreatePanel("PositionPanel", new Vector2(0.5f, 1), new Vector2(0.5f, 1),
            new Vector2(-50, -20), new Vector2(100, 70));

        positionText = CreateText(panel.transform, "PositionText",
            "1st", 36, TextAnchor.MiddleCenter,
            new Vector2(0, 0), new Vector2(90, 60));
        positionText.color = Color.white;
        positionText.fontStyle = FontStyle.Bold;
    }

    void CreateSpeedBar()
    {
        GameObject panel = CreatePanel("SpeedPanel", new Vector2(0, 0), new Vector2(0, 0),
            new Vector2(20, 20), new Vector2(250, 30));

        // Background bar
        GameObject bgBar = new GameObject("SpeedBarBG");
        bgBar.transform.SetParent(panel.transform, false);
        Image bgImg = bgBar.AddComponent<Image>();
        bgImg.color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        RectTransform bgRect = bgBar.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero;
        bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero;
        bgRect.offsetMax = Vector2.zero;

        // Fill bar
        GameObject fillBar = new GameObject("SpeedBarFill");
        fillBar.transform.SetParent(panel.transform, false);
        speedBar = fillBar.AddComponent<Image>();
        speedBar.color = new Color(0f, 1f, 0.4f, 0.9f);
        RectTransform fillRect = fillBar.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero;
        fillRect.anchorMax = new Vector2(0.5f, 1f); // starts at half
        fillRect.offsetMin = Vector2.zero;
        fillRect.offsetMax = Vector2.zero;

        // Label
        CreateText(panel.transform, "SpeedLabel",
            "SPEED", 16, TextAnchor.MiddleCenter,
            new Vector2(0, 0), new Vector2(250, 30));
    }

    void SubscribeToEvents()
    {
        if (InventoryManager.Instance == null) return;

        InventoryManager.Instance.OnCoinsChanged += (coins) => {
            if (coinText != null) coinText.text = "Coins: " + coins;
        };

        InventoryManager.Instance.OnLapChanged += (lap) => {
            if (lapText != null)
                lapText.text = "Lap: " + lap + "/" + InventoryManager.Instance.totalLaps;
        };

        InventoryManager.Instance.OnPowerUpChanged += (type) => {
            if (powerUpText == null) return;
            string name = type == PowerUpType.None ? "None" :
                          type == PowerUpType.SpeedBoost ? "BOOST [Space]" :
                          type == PowerUpType.Shield ? "SHIELD [Space]" :
                          "ROCKET [Space]";
            powerUpText.text = "Power-Up: " + name;
            powerUpText.color = type == PowerUpType.None ?
                new Color(0.5f, 0.5f, 0.5f) : new Color(0.3f, 1f, 0.5f);
        };

        InventoryManager.Instance.OnPositionChanged += (pos) => {
            if (positionText == null) return;
            string suffix = pos == 1 ? "st" : pos == 2 ? "nd" : pos == 3 ? "rd" : "th";
            positionText.text = pos + suffix;
        };

        InventoryManager.Instance.OnSpeedChanged += (speed) => {
            if (speedBar == null) return;
            float maxSpd = 25f;
            float ratio = Mathf.Clamp01(speed / maxSpd);
            RectTransform rt = speedBar.GetComponent<RectTransform>();
            rt.anchorMax = new Vector2(ratio, 1f);
            speedBar.color = Color.Lerp(new Color(0f, 1f, 0.4f), Color.red, ratio);
        };
    }

    // ── Helper Methods ──

    GameObject CreatePanel(string name, Vector2 anchorMin, Vector2 anchorMax,
                           Vector2 position, Vector2 size)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(canvas.transform, false);
        Image img = panel.AddComponent<Image>();
        img.color = new Color(0f, 0f, 0f, 0.5f); // semi-transparent black

        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = anchorMin;
        rt.anchorMax = anchorMax;
        rt.pivot = anchorMin;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;

        return panel;
    }

    Text CreateText(Transform parent, string name, string content,
                    int fontSize, TextAnchor alignment, Vector2 pos, Vector2 size)
    {
        GameObject textObj = new GameObject(name);
        textObj.transform.SetParent(parent, false);
        Text text = textObj.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = alignment;
        text.color = Color.white;

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;

        return text;
    }
}
