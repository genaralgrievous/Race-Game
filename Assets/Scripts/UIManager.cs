using UnityEngine;
using UnityEngine.UI;

// Manages countdown overlay and race results screen
public class UIManager : MonoBehaviour
{
    private Canvas canvas;
    private Text countdownText;
    private GameObject resultsPanel;
    private Text resultsTitle, resultsDetails;

    void Start()
    {
        CreateCanvas();
        CreateCountdownUI();
        CreateResultsUI();
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        if (GameManager.Instance.raceState == GameManager.RaceState.Countdown)
        {
            countdownText.gameObject.SetActive(true);
            float t = GameManager.Instance.GetCountdownValue();
            if (t > 3f) countdownText.text = "";
            else if (t > 2f) { countdownText.text = "3"; countdownText.color = Color.red; }
            else if (t > 1f) { countdownText.text = "2"; countdownText.color = Color.yellow; }
            else if (t > 0f) { countdownText.text = "1"; countdownText.color = new Color(0f, 1f, 0.3f); }
            else { countdownText.text = "GO!"; countdownText.color = Color.green; }
            countdownText.transform.localScale = Vector3.one * (1f + Mathf.Sin(Time.time * 8f) * 0.1f);
        }
        else if (countdownText.gameObject.activeSelf)
        {
            Invoke(nameof(HideCountdown), 0.5f);
        }
    }

    void HideCountdown() { if (countdownText) countdownText.gameObject.SetActive(false); }

    void CreateCanvas()
    {
        GameObject obj = new GameObject("UIManager_Canvas");
        canvas = obj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = obj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        obj.AddComponent<GraphicRaycaster>();
    }

    void CreateCountdownUI()
    {
        GameObject obj = new GameObject("CountdownText");
        obj.transform.SetParent(canvas.transform, false);
        countdownText = obj.AddComponent<Text>();
        countdownText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (countdownText.font == null) countdownText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        countdownText.fontSize = 120;
        countdownText.alignment = TextAnchor.MiddleCenter;
        countdownText.fontStyle = FontStyle.Bold;
        obj.AddComponent<Outline>().effectDistance = new Vector2(3, -3);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(400, 200);
    }

    void CreateResultsUI()
    {
        resultsPanel = new GameObject("ResultsPanel");
        resultsPanel.transform.SetParent(canvas.transform, false);
        resultsPanel.AddComponent<Image>().color = new Color(0f, 0f, 0f, 0.85f);
        RectTransform prt = resultsPanel.GetComponent<RectTransform>();
        prt.anchorMin = new Vector2(0.25f, 0.2f); prt.anchorMax = new Vector2(0.75f, 0.8f);
        prt.offsetMin = prt.offsetMax = Vector2.zero;

        // Title
        resultsTitle = CreateResultText("ResultsTitle", 48, new Vector2(0, 0.7f), new Vector2(1, 0.95f));
        resultsTitle.color = new Color(1f, 0.85f, 0f);
        resultsTitle.fontStyle = FontStyle.Bold;

        // Details
        resultsDetails = CreateResultText("ResultsDetails", 32, new Vector2(0.1f, 0.3f), new Vector2(0.9f, 0.7f));

        // Restart button
        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(resultsPanel.transform, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.7f, 0.3f);
        Button btn = btnObj.AddComponent<Button>();
        btn.targetGraphic = btnImg;
        btn.onClick.AddListener(() => { if (GameManager.Instance != null) GameManager.Instance.RestartRace(); });
        RectTransform brt = btnObj.GetComponent<RectTransform>();
        brt.anchorMin = new Vector2(0.3f, 0.05f); brt.anchorMax = new Vector2(0.7f, 0.2f);
        brt.offsetMin = brt.offsetMax = Vector2.zero;

        Text btnText = CreateChildText(btnObj, "ButtonText", "RESTART RACE", 28);
        btnText.fontStyle = FontStyle.Bold;

        resultsPanel.SetActive(false);
    }

    Text CreateResultText(string name, int size, Vector2 aMin, Vector2 aMax)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(resultsPanel.transform, false);
        Text t = obj.AddComponent<Text>();
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = aMin; rt.anchorMax = aMax;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return t;
    }

    Text CreateChildText(GameObject parent, string name, string content, int size)
    {
        GameObject obj = new GameObject(name);
        obj.transform.SetParent(parent.transform, false);
        Text t = obj.AddComponent<Text>();
        t.text = content;
        t.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (t.font == null) t.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.fontSize = size;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        return t;
    }

    public void ShowResults(int position, float time, int coins)
    {
        resultsPanel.SetActive(true);
        string suffix = position == 1 ? "st" : position == 2 ? "nd" : position == 3 ? "rd" : "th";
        resultsTitle.text = position == 1 ? "YOU WIN!" : "RACE COMPLETE!";
        resultsDetails.text = "Position: " + position + suffix + "\n\nTime: " + ((int)(time/60)).ToString("00") + ":" + ((int)(time%60)).ToString("00") + "\n\nCoins: " + coins;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
