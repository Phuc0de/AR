using System;
using UnityEngine;
using UnityEngine.UI;

namespace FireDrill
{
    /// <summary>Builds and updates the runtime uGUI screens (1080x1920 reference, safe area, buttons >= 130px).</summary>
    public class DrillUI : MonoBehaviour
    {
        public Font uiFont;

        Canvas canvas;
        RectTransform safeAreaRoot;

        GameObject startPanel;
        GameObject scenarioPanel;
        Transform scenarioListContainer;
        GameObject scanPanel;
        GameObject calibrationPanel;
        Text calibrationInstructionText;
        Text calibrationFeedbackText;
        GameObject countdownPanel;
        Text countdownText;
        GameObject hudPanel;
        Text timerText;
        Text hintText;
        Text fpsText;
        RectTransform airFillRt;
        Image airFillImage;
        Image vignetteOverlay;
        Image redFlashOverlay;
        float redFlashAlpha;

        GameObject resultPanel;
        Text resultHeaderText;
        Text resultStatsText;
        Text resultActionsText;

        GameObject debriefPanel;
        Text debriefProgressText;
        Text debriefQuestionText;
        Button[] debriefOptionButtons;
        Text[] debriefOptionTexts;

        GameObject quizResultPanel;
        Text quizScoreText;

        Rect lastSafeArea;
        Font fallbackFont;

        public event Action OnStartClicked;
        public event Action<int> OnScenarioSelected;
        public event Action OnBackClicked;
        public event Action OnQuitDrillClicked;
        public event Action OnDebriefClicked;
        public event Action OnTryAgainClicked;
        public event Action OnHomeClicked;
        public event Action<int> OnDebriefOptionClicked;

        void Awake()
        {
            fallbackFont = uiFont != null ? uiFont : Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            BuildCanvas();
        }

        void Update()
        {
            if (Screen.safeArea != lastSafeArea)
            {
                ApplySafeArea();
            }

            if (redFlashAlpha > 0f && redFlashOverlay != null)
            {
                redFlashAlpha = Mathf.Max(0f, redFlashAlpha - Time.unscaledDeltaTime * 1.8f);
                redFlashOverlay.color = new Color(0.95f, 0.1f, 0.1f, redFlashAlpha);
            }
        }

        Font ActiveFont => uiFont != null ? uiFont : fallbackFont;

        void BuildCanvas()
        {
            var canvasGo = new GameObject("DrillCanvas");
            canvasGo.transform.SetParent(transform, false);
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 10;

            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasGo.AddComponent<GraphicRaycaster>();

            var safeGo = new GameObject("SafeAreaRoot", typeof(RectTransform));
            safeGo.transform.SetParent(canvasGo.transform, false);
            safeAreaRoot = safeGo.GetComponent<RectTransform>();
            ApplySafeArea();

            BuildStartPanel();
            BuildScenarioPanel();
            BuildScanPanel();
            BuildCalibrationPanel();
            BuildCountdownPanel();
            BuildHudPanel();
            BuildResultPanel();
            BuildDebriefPanel();
            BuildQuizResultPanel();
            BuildVignetteOverlay();
            BuildRedFlashOverlay();
            HideAll();
        }

        void ApplySafeArea()
        {
            if (safeAreaRoot == null) return;
            Rect safe = Screen.safeArea;
            lastSafeArea = safe;

            float w = Mathf.Max(1f, Screen.width);
            float h = Mathf.Max(1f, Screen.height);
            Vector2 anchorMin = new Vector2(safe.x / w, safe.y / h);
            Vector2 anchorMax = new Vector2((safe.x + safe.width) / w, (safe.y + safe.height) / h);

            safeAreaRoot.anchorMin = anchorMin;
            safeAreaRoot.anchorMax = anchorMax;
            safeAreaRoot.offsetMin = Vector2.zero;
            safeAreaRoot.offsetMax = Vector2.zero;
        }

        GameObject CreatePanel(string panelName, Color backgroundColor, bool blockRaycasts = true)
        {
            var go = new GameObject(panelName, typeof(RectTransform), typeof(Image));
            go.transform.SetParent(safeAreaRoot, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var img = go.GetComponent<Image>();
            img.color = backgroundColor;
            img.raycastTarget = blockRaycasts;
            return go;
        }

        Text CreateText(Transform parent, string textValue, int fontSize, TextAnchor alignment, Color color)
        {
            var go = new GameObject("Text", typeof(RectTransform), typeof(Text));
            go.transform.SetParent(parent, false);
            var txt = go.GetComponent<Text>();
            txt.font = ActiveFont;
            txt.text = textValue;
            txt.fontSize = fontSize;
            txt.alignment = alignment;
            txt.color = color;
            txt.horizontalOverflow = HorizontalWrapMode.Wrap;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;
            return txt;
        }

        Button CreateButton(Transform parent, string label, Color bgColor, int fontSize, float height, Action onClick)
        {
            var go = new GameObject("Button_" + label, typeof(RectTransform), typeof(Image), typeof(Button), typeof(LayoutElement));
            go.transform.SetParent(parent, false);
            go.GetComponent<Image>().color = bgColor;

            var le = go.GetComponent<LayoutElement>();
            le.minHeight = Mathf.Max(130f, height);
            le.preferredHeight = Mathf.Max(130f, height);

            var btn = go.GetComponent<Button>();
            btn.onClick.AddListener(() => onClick?.Invoke());

            var txt = CreateText(go.transform, label, fontSize, TextAnchor.MiddleCenter, Color.white);
            var txtRt = txt.rectTransform;
            txtRt.anchorMin = Vector2.zero;
            txtRt.anchorMax = Vector2.one;
            txtRt.offsetMin = new Vector2(24f, 12f);
            txtRt.offsetMax = new Vector2(-24f, -12f);
            return btn;
        }

        static VerticalLayoutGroup AddVerticalGroup(GameObject target, int padding, float spacing)
        {
            var vlg = target.AddComponent<VerticalLayoutGroup>();
            vlg.padding = new RectOffset(padding, padding, padding, padding);
            vlg.spacing = spacing;
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.childControlWidth = true;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = true;
            vlg.childForceExpandHeight = false;
            return vlg;
        }

        void BuildStartPanel()
        {
            startPanel = CreatePanel("StartPanel", new Color(0.08f, 0.10f, 0.14f, 0.94f));
            AddVerticalGroup(startPanel, 64, 48f);

            var title = CreateText(startPanel.transform, UiText.AppTitle, 64, TextAnchor.MiddleCenter, Color.white);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 200f;

            var note = CreateText(startPanel.transform, UiText.ClearAreaNote, 36, TextAnchor.MiddleCenter, new Color(0.85f, 0.90f, 0.95f));
            note.gameObject.AddComponent<LayoutElement>().preferredHeight = 120f;

            var safetyNote = CreateText(startPanel.transform, UiText.SafetyNote, 26, TextAnchor.MiddleCenter, new Color(1f, 0.78f, 0.55f));
            safetyNote.gameObject.AddComponent<LayoutElement>().preferredHeight = 140f;

            CreateButton(startPanel.transform, UiText.StartButton, new Color(0.85f, 0.25f, 0.15f), 48, 160f, () => OnStartClicked?.Invoke());
        }

        void BuildScenarioPanel()
        {
            scenarioPanel = CreatePanel("ScenarioPanel", new Color(0.08f, 0.10f, 0.14f, 0.94f));
            AddVerticalGroup(scenarioPanel, 48, 32f);

            var header = CreateText(scenarioPanel.transform, UiText.SelectScenarioTitle, 54, TextAnchor.MiddleCenter, Color.white);
            header.gameObject.AddComponent<LayoutElement>().preferredHeight = 110f;

            var listGo = new GameObject("ScenarioList", typeof(RectTransform), typeof(LayoutElement));
            listGo.transform.SetParent(scenarioPanel.transform, false);
            listGo.GetComponent<LayoutElement>().preferredHeight = 760f;
            AddVerticalGroup(listGo, 12, 28f);
            scenarioListContainer = listGo.transform;

            CreateButton(scenarioPanel.transform, UiText.BackButton, new Color(0.28f, 0.32f, 0.38f), 40, 136f, () => OnBackClicked?.Invoke());
        }

        void BuildScanPanel()
        {
            scanPanel = CreatePanel("ScanPanel", new Color(0f, 0f, 0f, 0.35f), false);
            AddVerticalGroup(scanPanel, 48, 28f);

            var title = CreateText(scanPanel.transform, UiText.ScanFloorTitle, 52, TextAnchor.MiddleCenter, Color.white);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 100f;

            var hint = CreateText(scanPanel.transform, UiText.ScanFloorHint, 36, TextAnchor.MiddleCenter, new Color(0.9f, 0.95f, 1f));
            hint.gameObject.AddComponent<LayoutElement>().preferredHeight = 140f;
        }

        void BuildCalibrationPanel()
        {
            calibrationPanel = CreatePanel("CalibrationPanel", Color.clear, false);

            var topBar = new GameObject("CalibrationTopBar", typeof(RectTransform), typeof(Image));
            topBar.transform.SetParent(calibrationPanel.transform, false);
            var rt = topBar.GetComponent<RectTransform>();
            rt.anchorMin = new Vector2(0.04f, 0.78f);
            rt.anchorMax = new Vector2(0.96f, 0.96f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            var topBarImg = topBar.GetComponent<Image>();
            topBarImg.color = new Color(0.06f, 0.08f, 0.12f, 0.80f);
            topBarImg.raycastTarget = false;
            AddVerticalGroup(topBar, 24, 12f);

            calibrationInstructionText = CreateText(topBar.transform, UiText.CalibrateStartInstruction, 38, TextAnchor.MiddleCenter, Color.white);
            calibrationInstructionText.gameObject.AddComponent<LayoutElement>().preferredHeight = 110f;

            calibrationFeedbackText = CreateText(topBar.transform, string.Empty, 32, TextAnchor.MiddleCenter, new Color(1f, 0.78f, 0.25f));
            calibrationFeedbackText.gameObject.AddComponent<LayoutElement>().preferredHeight = 70f;
        }

        void BuildCountdownPanel()
        {
            countdownPanel = CreatePanel("CountdownPanel", new Color(0f, 0f, 0f, 0.45f), false);
            countdownText = CreateText(countdownPanel.transform, "3", 160, TextAnchor.MiddleCenter, Color.white);
            var rt = countdownText.rectTransform;
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
        }

        void BuildHudPanel()
        {
            hudPanel = CreatePanel("HudPanel", Color.clear, false);

            var topPanel = new GameObject("HudTop", typeof(RectTransform), typeof(Image));
            topPanel.transform.SetParent(hudPanel.transform, false);
            var topRt = topPanel.GetComponent<RectTransform>();
            topRt.anchorMin = new Vector2(0.03f, 0.85f);
            topRt.anchorMax = new Vector2(0.97f, 0.98f);
            topRt.offsetMin = Vector2.zero;
            topRt.offsetMax = Vector2.zero;
            var topPanelImg = topPanel.GetComponent<Image>();
            topPanelImg.color = new Color(0.06f, 0.08f, 0.12f, 0.75f);
            topPanelImg.raycastTarget = false;

            timerText = CreateText(topPanel.transform, "00:00", 48, TextAnchor.UpperLeft, Color.white);
            var timerRt = timerText.rectTransform;
            timerRt.anchorMin = new Vector2(0.04f, 0.50f);
            timerRt.anchorMax = new Vector2(0.60f, 0.95f);
            timerRt.offsetMin = Vector2.zero;
            timerRt.offsetMax = Vector2.zero;

            hintText = CreateText(topPanel.transform, UiText.DrillStartedHint, 32, TextAnchor.LowerLeft, new Color(1f, 0.92f, 0.65f));
            var hintRt = hintText.rectTransform;
            hintRt.anchorMin = new Vector2(0.04f, 0.05f);
            hintRt.anchorMax = new Vector2(0.96f, 0.52f);
            hintRt.offsetMin = Vector2.zero;
            hintRt.offsetMax = Vector2.zero;

            var quitBtn = CreateButton(topPanel.transform, UiText.QuitButton, new Color(0.6f, 0.18f, 0.18f), 34, 130f, () => OnQuitDrillClicked?.Invoke());
            var quitRt = quitBtn.GetComponent<RectTransform>();
            quitRt.anchorMin = new Vector2(0.68f, 0.20f);
            quitRt.anchorMax = new Vector2(0.96f, 0.90f);
            quitRt.offsetMin = Vector2.zero;
            quitRt.offsetMax = Vector2.zero;

            fpsText = CreateText(hudPanel.transform, "FPS 60", 28, TextAnchor.LowerLeft, new Color(0.75f, 1f, 0.75f));
            var fpsRt = fpsText.rectTransform;
            fpsRt.anchorMin = new Vector2(0.03f, 0.02f);
            fpsRt.anchorMax = new Vector2(0.35f, 0.08f);
            fpsRt.offsetMin = Vector2.zero;
            fpsRt.offsetMax = Vector2.zero;

            var airBg = new GameObject("AirBarBg", typeof(RectTransform), typeof(Image));
            airBg.transform.SetParent(hudPanel.transform, false);
            var airBgRt = airBg.GetComponent<RectTransform>();
            airBgRt.anchorMin = new Vector2(0.04f, 0.80f);
            airBgRt.anchorMax = new Vector2(0.96f, 0.835f);
            airBgRt.offsetMin = Vector2.zero;
            airBgRt.offsetMax = Vector2.zero;
            airBg.GetComponent<Image>().color = new Color(0.12f, 0.14f, 0.18f, 0.85f);

            var airFill = new GameObject("AirBarFill", typeof(RectTransform), typeof(Image));
            airFill.transform.SetParent(airBg.transform, false);
            airFillRt = airFill.GetComponent<RectTransform>();
            airFillRt.anchorMin = Vector2.zero;
            airFillRt.anchorMax = Vector2.one;
            airFillRt.offsetMin = Vector2.zero;
            airFillRt.offsetMax = Vector2.zero;
            airFillImage = airFill.GetComponent<Image>();
            airFillImage.color = new Color(0.25f, 0.78f, 0.95f);

            var airLbl = CreateText(airBg.transform, UiText.AirLabel, 24, TextAnchor.MiddleCenter, Color.white);
            var airLblRt = airLbl.rectTransform;
            airLblRt.anchorMin = Vector2.zero;
            airLblRt.anchorMax = Vector2.one;
            airLblRt.offsetMin = Vector2.zero;
            airLblRt.offsetMax = Vector2.zero;
        }

        void BuildDebriefPanel()
        {
            debriefPanel = CreatePanel("DebriefPanel", new Color(0.08f, 0.10f, 0.14f, 0.96f));
            AddVerticalGroup(debriefPanel, 48, 26f);

            debriefProgressText = CreateText(debriefPanel.transform, "Question 1 / 8", 34, TextAnchor.MiddleCenter, new Color(0.70f, 0.85f, 1f));
            debriefProgressText.gameObject.AddComponent<LayoutElement>().preferredHeight = 70f;

            debriefQuestionText = CreateText(debriefPanel.transform, string.Empty, 40, TextAnchor.MiddleCenter, Color.white);
            debriefQuestionText.gameObject.AddComponent<LayoutElement>().preferredHeight = 260f;

            debriefOptionButtons = new Button[4];
            debriefOptionTexts = new Text[4];
            for (int i = 0; i < 4; i++)
            {
                int optIdx = i;
                var btn = CreateButton(debriefPanel.transform, "Option " + (i + 1), new Color(0.18f, 0.34f, 0.52f), 32, 160f, () => OnDebriefOptionClicked?.Invoke(optIdx));
                debriefOptionButtons[i] = btn;
                debriefOptionTexts[i] = btn.GetComponentInChildren<Text>();
            }
        }

        void BuildQuizResultPanel()
        {
            quizResultPanel = CreatePanel("QuizResultPanel", new Color(0.08f, 0.10f, 0.14f, 0.96f));
            AddVerticalGroup(quizResultPanel, 64, 42f);

            var title = CreateText(quizResultPanel.transform, UiText.QuizCompleteTitle, 54, TextAnchor.MiddleCenter, Color.white);
            title.gameObject.AddComponent<LayoutElement>().preferredHeight = 140f;

            quizScoreText = CreateText(quizResultPanel.transform, "8 / 8", 72, TextAnchor.MiddleCenter, new Color(0.35f, 0.95f, 0.45f));
            quizScoreText.gameObject.AddComponent<LayoutElement>().preferredHeight = 180f;

            CreateButton(quizResultPanel.transform, UiText.PlayAgainButton, new Color(0.82f, 0.42f, 0.14f), 42, 146f, () => OnTryAgainClicked?.Invoke());
            CreateButton(quizResultPanel.transform, UiText.HomeButton, new Color(0.28f, 0.32f, 0.38f), 42, 146f, () => OnHomeClicked?.Invoke());
        }

        void BuildVignetteOverlay()
        {
            var go = new GameObject("SmokeVignetteOverlay", typeof(RectTransform), typeof(RawImage));
            var rt = go.GetComponent<RectTransform>();
            go.transform.SetParent(canvas.transform, false);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            var raw = go.GetComponent<RawImage>();
            raw.texture = CreateVignetteTexture();
            raw.color = new Color(0.08f, 0.08f, 0.10f, 0f);
            raw.raycastTarget = false;
            // Store via a helper Image or keep RawImage reference; let's use Image with Sprite instead for uniform color control.
            Destroy(go);

            var imgGo = new GameObject("SmokeVignetteOverlay", typeof(RectTransform), typeof(Image));
            imgGo.transform.SetParent(canvas.transform, false);
            var imgRt = imgGo.GetComponent<RectTransform>();
            imgRt.anchorMin = Vector2.zero;
            imgRt.anchorMax = Vector2.one;
            imgRt.offsetMin = Vector2.zero;
            imgRt.offsetMax = Vector2.zero;

            Texture2D tex = CreateVignetteTexture();
            vignetteOverlay = imgGo.GetComponent<Image>();
            vignetteOverlay.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
            vignetteOverlay.color = new Color(1f, 1f, 1f, 0f);
            vignetteOverlay.raycastTarget = false;
        }

        static Texture2D CreateVignetteTexture()
        {
            const int size = 128;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            float center = (size - 1) * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x - center) / center;
                    float dy = (y - center) / center;
                    float r = Mathf.Sqrt(dx * dx + dy * dy);
                    float edge = Mathf.Clamp01((r - 0.35f) / 0.75f);
                    tex.SetPixel(x, y, new Color(0.05f, 0.05f, 0.07f, edge * edge));
                }
            }
            tex.Apply(false, true);
            return tex;
        }

        void BuildResultPanel()
        {
            resultPanel = CreatePanel("ResultPanel", new Color(0.08f, 0.10f, 0.14f, 0.96f));
            AddVerticalGroup(resultPanel, 48, 24f);

            resultHeaderText = CreateText(resultPanel.transform, "PASS", 56, TextAnchor.MiddleCenter, Color.white);
            resultHeaderText.gameObject.AddComponent<LayoutElement>().preferredHeight = 140f;

            resultStatsText = CreateText(resultPanel.transform, string.Empty, 34, TextAnchor.MiddleCenter, new Color(0.9f, 0.95f, 1f));
            resultStatsText.gameObject.AddComponent<LayoutElement>().preferredHeight = 250f;

            resultActionsText = CreateText(resultPanel.transform, string.Empty, 30, TextAnchor.UpperLeft, Color.white);
            resultActionsText.gameObject.AddComponent<LayoutElement>().preferredHeight = 360f;

            CreateButton(resultPanel.transform, UiText.DebriefButton, new Color(0.18f, 0.52f, 0.82f), 40, 136f, () => OnDebriefClicked?.Invoke());
            CreateButton(resultPanel.transform, UiText.TryAgainButton, new Color(0.82f, 0.42f, 0.14f), 40, 136f, () => OnTryAgainClicked?.Invoke());
            CreateButton(resultPanel.transform, UiText.HomeButton, new Color(0.28f, 0.32f, 0.38f), 40, 136f, () => OnHomeClicked?.Invoke());
        }

        void BuildRedFlashOverlay()
        {
            var go = new GameObject("RedFlashOverlay", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(canvas.transform, false);
            var rt = go.GetComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            redFlashOverlay = go.GetComponent<Image>();
            redFlashOverlay.color = new Color(0.95f, 0.1f, 0.1f, 0f);
            redFlashOverlay.raycastTarget = false;
        }

        void HideAll()
        {
            startPanel.SetActive(false);
            scenarioPanel.SetActive(false);
            scanPanel.SetActive(false);
            calibrationPanel.SetActive(false);
            countdownPanel.SetActive(false);
            hudPanel.SetActive(false);
            resultPanel.SetActive(false);
            debriefPanel.SetActive(false);
            quizResultPanel.SetActive(false);
            SetVignetteAlpha(0f);
        }

        public void ShowStart()
        {
            HideAll();
            startPanel.SetActive(true);
        }

        public void ShowScenarioSelect(ScenarioDefinition[] scenarios)
        {
            HideAll();
            for (int i = scenarioListContainer.childCount - 1; i >= 0; i--)
            {
                Destroy(scenarioListContainer.GetChild(i).gameObject);
            }

            if (scenarios != null)
            {
                for (int i = 0; i < scenarios.Length; i++)
                {
                    int index = i;
                    var sc = scenarios[i];
                    string label = sc.enabled
                        ? sc.title
                        : sc.title + "\n(" + UiText.ComingSoon + ")";
                    Color color = sc.enabled
                        ? new Color(0.16f, 0.48f, 0.78f)
                        : new Color(0.28f, 0.30f, 0.34f);

                    var btn = CreateButton(scenarioListContainer, label, color, 36, 200f, () =>
                    {
                        if (sc.enabled) OnScenarioSelected?.Invoke(index);
                    });
                    btn.interactable = sc.enabled;
                }
            }

            scenarioPanel.SetActive(true);
        }

        public void ShowScanFloor()
        {
            HideAll();
            scanPanel.SetActive(true);
        }

        public void ShowCalibration(string instruction, string feedback)
        {
            HideAll();
            calibrationInstructionText.text = instruction;
            calibrationFeedbackText.text = feedback ?? string.Empty;
            calibrationPanel.SetActive(true);
        }

        public void ShowCountdown(int secondsRemaining)
        {
            HideAll();
            countdownText.text = UiText.CountdownPrefix + secondsRemaining;
            countdownPanel.SetActive(true);
        }

        public void ShowDrillHud(string cachedTimer, string hint, string cachedFps, float airNormalized)
        {
            if (!hudPanel.activeSelf)
            {
                HideAll();
                hudPanel.SetActive(true);
            }

            timerText.text = cachedTimer;
            hintText.text = hint;
            fpsText.text = cachedFps;

            if (airFillRt != null)
            {
                float clamped = Mathf.Clamp01(airNormalized);
                airFillRt.anchorMax = new Vector2(clamped, 1f);
                airFillImage.color = clamped > 0.35f
                    ? new Color(0.25f, 0.78f, 0.95f)
                    : new Color(0.95f, 0.32f, 0.22f);
                SetVignetteAlpha((1f - clamped) * 0.9f);
            }
        }

        public void SetVignetteAlpha(float alpha)
        {
            if (vignetteOverlay != null)
            {
                vignetteOverlay.color = new Color(1f, 1f, 1f, Mathf.Clamp01(alpha));
            }
        }

        public void ShowDebriefQuestion(int index, int total, string questionText, string[] options)
        {
            HideAll();
            debriefProgressText.text = $"Question {index + 1} / {total}";
            debriefQuestionText.text = questionText;

            for (int i = 0; i < debriefOptionButtons.Length; i++)
            {
                bool active = options != null && i < options.Length;
                debriefOptionButtons[i].gameObject.SetActive(active);
                if (active)
                {
                    debriefOptionTexts[i].text = options[i];
                }
            }

            debriefPanel.SetActive(true);
        }

        public void ShowQuizResult(int correct, int total)
        {
            HideAll();
            quizScoreText.text = $"{correct} / {total}";
            quizResultPanel.SetActive(true);
        }

        public void TriggerRedFlash()
        {
            redFlashAlpha = 0.45f;
        }

        public void ShowResult(DrillResultData result)
        {
            HideAll();
            resultHeaderText.text = result.passed
                ? UiText.PassTitle + "\n" + new string('\u2605', result.stars) + new string('\u2606', 3 - result.stars)
                : UiText.FailTitle + "\n(" + result.failReason + ")";
            resultHeaderText.color = result.passed ? new Color(0.35f, 0.95f, 0.45f) : new Color(1f, 0.35f, 0.35f);

            int mins = Mathf.FloorToInt(result.elapsedSeconds) / 60;
            int secs = Mathf.FloorToInt(result.elapsedSeconds) % 60;
            resultStatsText.text =
                $"Score: {Mathf.RoundToInt(result.score)} / 100\n" +
                $"Time: {mins:00}:{secs:00}\n" +
                $"Hazard contacts: {result.hazardContacts}   Wrong actions: {result.wrongActions}\n" +
                $"Min air: {Mathf.RoundToInt(result.minAir * 100f)}%\n" +
                $"FPS Avg: {result.fpsAvg:F1}   Min: {result.fpsMin:F1}";

            var sb = new System.Text.StringBuilder();
            for (int i = 0; i < result.actions.Count; i++)
            {
                var item = result.actions[i];
                sb.Append(item.ok ? "\u2713 " : "\u2717 ").AppendLine(item.text);
            }
            resultActionsText.text = sb.ToString();
            resultPanel.SetActive(true);
        }
    }
}
