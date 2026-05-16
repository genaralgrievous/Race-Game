using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Manages countdown overlay and race results screen.
/// All UI created programmatically.
/// </summary>
public class UIManager : MonoBehaviour
{
    private Canvas canvas;
    private Text countdownText;
    private GameObject resultsPanel;
    private Text resultsTitle;
    private Text resultsDetails;
    private Button restartButton;

    void Start()
    {
        CreateCanvas();
        CreateCountdownUI();
        CreateResultsUI();
    }

    void Update()
    {
        if (GameManager.Instance == null) return;

        // Countdown display
        if (GameManager.Instance.raceState == GameManager.RaceState.Countdown)
        {
            countdownText.gameObject.SetActive(true);
            float t = GameManager.Instance.GetCountdownValue();
            if (t > 3f) countdownText.text = "";
            else if (t > 2f) { countdownText.text = "3"; countdownText.color = Color.red; }
            else if (t > 1f) { countdownText.text = "2"; countdownText.color = Color.yellow; }
            else if (t > 0f) { countdownText.text = "1"; countdownText.color = new Color(0f, 1f, 0.3f); }
            else { countdownText.text = "GO!"; countdownText.color = Color.green; }

            // Scale animation
            float scale = 1f + Mathf.Sin(Time.time * 8f) * 0.1f;
            countdownText.transform.localScale = Vector3.one * scale;
        }
        else
        {
            if (countdownText.gameObject.activeSelf && GameManager.Instance.raceState == GameManager.RaceState.Racing)
            {
                // Hide after a brief delay
                Invoke(nameof(HideCountdown), 0.5f);
            }
        }
    }

    void HideCountdown()
    {
        if (countdownText != null)
            countdownText.gameObject.SetActive(false);
    }

    void CreateCanvas()
    {
        GameObject canvasObj = new GameObject("UIManager_Canvas");
        canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 20; // above HUD
        CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        canvasObj.AddComponent<GraphicRaycaster>();
    }

    void CreateCountdownUI()
    {
        GameObject textObj = new GameObject("CountdownText");
        textObj.transform.SetParent(canvas.transform, false);
        countdownText = textObj.AddComponent<Text>();
        countdownText.text = "";
        countdownText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (countdownText.font == null) countdownText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        countdownText.fontSize = 120;
        countdownText.alignment = TextAnchor.MiddleCenter;
        countdownText.color = Color.white;
        countdownText.fontStyle = FontStyle.Bold;

        // Add outline
        Outline outline = textObj.AddComponent<Outline>();
        outline.effectColor = Color.black;
        outline.effectDistance = new Vector2(3, -3);

        RectTransform rt = textObj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0.5f);
        rt.anchorMax = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(400, 200);
    }

    void CreateResultsUI()
    {
        // Results panel (hidden initially)
        resultsPanel = new GameObject("ResultsPanel");
        resultsPanel.transform.SetParent(canvas.transform, false);
        Image panelImg = resultsPanel.AddComponent<Image>();
        panelImg.color = new Color(0f, 0f, 0f, 0.85f);

        RectTransform panelRT = resultsPanel.GetComponent<RectTransform>();
        panelRT.anchorMin = new Vector2(0.25f, 0.2f);
        panelRT.anchorMax = new Vector2(0.75f, 0.8f);
        panelRT.offsetMin = Vector2.zero;
        panelRT.offsetMax = Vector2.zero;

        // Title
        GameObject titleObj = new GameObject("ResultsTitle");
        titleObj.transform.SetParent(resultsPanel.transform, false);
        resultsTitle = titleObj.AddComponent<Text>();
        resultsTitle.text = "RACE COMPLETE!";
        resultsTitle.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (resultsTitle.font == null) resultsTitle.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        resultsTitle.fontSize = 48;
        resultsTitle.alignment = TextAnchor.MiddleCenter;
        resultsTitle.color = new Color(1f, 0.85f, 0f);
        resultsTitle.fontStyle = FontStyle.Bold;

        RectTransform titleRT = titleObj.GetComponent<RectTransform>();
        titleRT.anchorMin = new Vector2(0, 0.7f);
        titleRT.anchorMax = new Vector2(1, 0.95f);
        titleRT.offsetMin = Vector2.zero;
        titleRT.offsetMax = Vector2.zero;

        // Details
        GameObject detailsObj = new GameObject("ResultsDetails");
        detailsObj.transform.SetParent(resultsPanel.transform, false);
        resultsDetails = detailsObj.AddComponent<Text>();
        resultsDetails.text = "";
        resultsDetails.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (resultsDetails.font == null) resultsDetails.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        resultsDetails.fontSize = 32;
        resultsDetails.alignment = TextAnchor.MiddleCenter;
        resultsDetails.color = Color.white;

        RectTransform detRT = detailsObj.GetComponent<RectTransform>();
        detRT.anchorMin = new Vector2(0.1f, 0.3f);
        detRT.anchorMax = new Vector2(0.9f, 0.7f);
        detRT.offsetMin = Vector2.zero;
        detRT.offsetMax = Vector2.zero;

        // Restart button
        GameObject btnObj = new GameObject("RestartButton");
        btnObj.transform.SetParent(resultsPanel.transform, false);
        Image btnImg = btnObj.AddComponent<Image>();
        btnImg.color = new Color(0.2f, 0.7f, 0.3f);
        restartButton = btnObj.AddComponent<Button>();
        restartButton.targetGraphic = btnImg;
        restartButton.onClick.AddListener(() => {
            if (GameManager.Instance != null)
                GameManager.Instance.RestartRace();
        });

        RectTransform btnRT = btnObj.GetComponent<RectTransform>();
        btnRT.anchorMin = new Vector2(0.3f, 0.05f);
        btnRT.anchorMax = new Vector2(0.7f, 0.2f);
        btnRT.offsetMin = Vector2.zero;
        btnRT.offsetMax = Vector2.zero;

        // Button text
        GameObject btnTextObj = new GameObject("ButtonText");
        btnTextObj.transform.SetParent(btnObj.transform, false);
        Text btnText = btnTextObj.AddComponent<Text>();
        btnText.text = "RESTART RACE";
        btnText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (btnText.font == null) btnText.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        btnText.fontSize = 28;
        btnText.alignment = TextAnchor.MiddleCenter;
        btnText.color = Color.white;
        btnText.fontStyle = FontStyle.Bold;

        RectTransform btnTextRT = btnTextObj.GetComponent<RectTransform>();
        btnTextRT.anchorMin = Vector2.zero;
        btnTextRT.anchorMax = Vector2.one;
        btnTextRT.offsetMin = Vector2.zero;
        btnTextRT.offsetMax = Vector2.zero;

        resultsPanel.SetActive(false);
    }

    public void ShowResults(int position, float time, int coins)
    {
        resultsPanel.SetActive(true);

        string suffix = position == 1 ? "st" : position == 2 ? "nd" : position == 3 ? "rd" : "th";
        resultsTitle.text = position == 1 ? "YOU WIN!" : "RACE COMPLETE!";
        resultsTitle.color = position == 1 ? new Color(1f, 0.85f, 0f) : Color.white;

        int minutes = (int)(time / 60f);
        int seconds = (int)(time % 60f);
        resultsDetails.text =
            "Position: " + position + suffix + "\n\n" +
            "Time: " + minutes.ToString("00") + ":" + seconds.ToString("00") + "\n\n" +
            "Coins Collected: " + coins;

        // Show cursor for button
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
