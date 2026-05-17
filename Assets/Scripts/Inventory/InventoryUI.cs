using UnityEngine;
using UnityEngine.UI;

// HUD display showing coins, laps, speed, power-up, and race position
public class InventoryUI : MonoBehaviour
{
    private Text coinText, lapText, powerUpText, positionText;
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
        GameObject panel = CreatePanel("CoinPanel", new Vector2(0, 1), new Vector2(0, 1), new Vector2(20, -20), new Vector2(220, 60));
        coinText = CreateText(panel.transform, "CoinText", "Coins: 0", 28, TextAnchor.MiddleLeft, new Vector2(10, 0), new Vector2(200, 50));
        coinText.color = new Color(1f, 0.85f, 0f);
    }

    void CreateLapDisplay()
    {
        GameObject panel = CreatePanel("LapPanel", new Vector2(1, 1), new Vector2(1, 1), new Vector2(-220, -20), new Vector2(200, 60));
        lapText = CreateText(panel.transform, "LapText", "Lap: 0/5", 28, TextAnchor.MiddleRight, new Vector2(-10, 0), new Vector2(180, 50));
        lapText.color = Color.white;
    }

    void CreatePowerUpDisplay()
    {
        GameObject panel = CreatePanel("PowerUpPanel", new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(-100, 20), new Vector2(200, 60));
        powerUpText = CreateText(panel.transform, "PowerUpText", "Power-Up: None", 24, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(190, 50));
        powerUpText.color = new Color(0.3f, 0.9f, 1f);
    }

    void CreatePositionDisplay()
    {
        GameObject panel = CreatePanel("PositionPanel", new Vector2(0.5f, 1), new Vector2(0.5f, 1), new Vector2(-50, -20), new Vector2(100, 70));
        positionText = CreateText(panel.transform, "PositionText", "1st", 36, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(90, 60));
        positionText.color = Color.white;
        positionText.fontStyle = FontStyle.Bold;
    }

    void CreateSpeedBar()
    {
        GameObject panel = CreatePanel("SpeedPanel", new Vector2(0, 0), new Vector2(0, 0), new Vector2(20, 20), new Vector2(250, 30));

        GameObject bgBar = new GameObject("SpeedBarBG");
        bgBar.transform.SetParent(panel.transform, false);
        bgBar.AddComponent<Image>().color = new Color(0.2f, 0.2f, 0.2f, 0.8f);
        RectTransform bgRect = bgBar.GetComponent<RectTransform>();
        bgRect.anchorMin = Vector2.zero; bgRect.anchorMax = Vector2.one;
        bgRect.offsetMin = Vector2.zero; bgRect.offsetMax = Vector2.zero;

        GameObject fillBar = new GameObject("SpeedBarFill");
        fillBar.transform.SetParent(panel.transform, false);
        speedBar = fillBar.AddComponent<Image>();
        speedBar.color = new Color(0f, 1f, 0.4f, 0.9f);
        RectTransform fillRect = fillBar.GetComponent<RectTransform>();
        fillRect.anchorMin = Vector2.zero; fillRect.anchorMax = new Vector2(0.5f, 1f);
        fillRect.offsetMin = Vector2.zero; fillRect.offsetMax = Vector2.zero;

        CreateText(panel.transform, "SpeedLabel", "SPEED", 16, TextAnchor.MiddleCenter, Vector2.zero, new Vector2(250, 30));
    }

    void SubscribeToEvents()
    {
        if (InventoryManager.Instance == null) return;

        InventoryManager.Instance.OnCoinsChanged += (c) => { if (coinText) coinText.text = "Coins: " + c; };
        InventoryManager.Instance.OnLapChanged += (l) => { if (lapText) lapText.text = "Lap: " + l + "/" + InventoryManager.Instance.totalLaps; };
        InventoryManager.Instance.OnPowerUpChanged += (t) => {
            if (!powerUpText) return;
            string n = t == PowerUpType.SpeedBoost ? "BOOST [Space]" : t == PowerUpType.Shield ? "SHIELD [Space]" : t == PowerUpType.Projectile ? "ROCKET [Space]" : "None";
            powerUpText.text = "Power-Up: " + n;
            powerUpText.color = t == PowerUpType.None ? new Color(0.5f, 0.5f, 0.5f) : new Color(0.3f, 1f, 0.5f);
        };
        InventoryManager.Instance.OnPositionChanged += (p) => {
            if (!positionText) return;
            string s = p == 1 ? "st" : p == 2 ? "nd" : p == 3 ? "rd" : "th";
            positionText.text = p + s;
        };
        InventoryManager.Instance.OnSpeedChanged += (spd) => {
            if (!speedBar) return;
            float r = Mathf.Clamp01(spd / 38f);
            speedBar.GetComponent<RectTransform>().anchorMax = new Vector2(r, 1f);
            speedBar.color = Color.Lerp(new Color(0f, 1f, 0.4f), Color.red, r);
        };
    }

    GameObject CreatePanel(string name, Vector2 aMin, Vector2 aMax, Vector2 pos, Vector2 size)
    {
        GameObject panel = new GameObject(name);
        panel.transform.SetParent(canvas.transform, false);
        panel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.5f);
        RectTransform rt = panel.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax; rt.pivot = aMin;
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        return panel;
    }

    Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor align, Vector2 pos, Vector2 size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent, false);
        Text text = obj.AddComponent<Text>();
        text.text = content;
        text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (text.font == null) text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = fontSize;
        text.alignment = align;
        text.color = Color.white;
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f); rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos; rt.sizeDelta = size;
        return text;
    }
}
