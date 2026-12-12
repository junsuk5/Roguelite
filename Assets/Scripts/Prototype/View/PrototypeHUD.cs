using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Roguelite.Prototype
{
    public sealed class PrototypeHUD : MonoBehaviour
    {
        private GameManager _manager;
        private PlayerController _player;

        private Font _font;
        private Image _hpFill;
        private Image _expFill;
        private Image _dashFill;
        private Text _hpText;
        private Text _levelText;
        private Text _statsText;
        private Text _dashStatusText;

        private GameObject _levelUpPanel;
        private readonly List<Button> _upgradeButtons = new List<Button>();
        private readonly List<Text> _upgradeTitles = new List<Text>();
        private readonly List<Text> _upgradeDescs = new List<Text>();
        private List<UpgradeOption> _activeOptions = new List<UpgradeOption>();

        private GameObject _gameOverPanel;
        private Text _gameOverStatsText;

        public void Initialize(GameManager manager, PlayerController player = null)
        {
            _manager = manager;
            _player = player != null ? player : PlayerController.Instance;
            _font = ResolveFont();
            BuildCanvas();

            if (_manager != null)
            {
                _manager.OnLevelUpOffered += ShowLevelUpPanel;
                _manager.OnGameOver += ShowGameOverPanel;
            }
        }

        private void OnDestroy()
        {
            if (_manager != null)
            {
                _manager.OnLevelUpOffered -= ShowLevelUpPanel;
                _manager.OnGameOver -= ShowGameOverPanel;
            }
        }

        private void Update()
        {
            GameManager gm = _manager != null ? _manager : GameManager.Instance;
            if (gm == null)
            {
                return;
            }

            if (_hpFill != null)
            {
                _hpFill.fillAmount = gm.MaxHp > 0 ? (float)gm.CurrentHp / gm.MaxHp : 0f;
            }

            if (_hpText != null)
            {
                _hpText.text = $"HP {gm.CurrentHp} / {gm.MaxHp}";
            }

            if (_expFill != null)
            {
                _expFill.fillAmount = gm.ExpToNextLevel > 0 ? (float)gm.CurrentExp / gm.ExpToNextLevel : 0f;
            }

            if (_levelText != null)
            {
                _levelText.text = $"LV {gm.Level}";
            }

            if (_statsText != null)
            {
                int mins = Mathf.FloorToInt(gm.ElapsedTime / 60f);
                int secs = Mathf.FloorToInt(gm.ElapsedTime % 60f);
                _statsText.text = $"{mins:00}:{secs:00}   |   KILLS {gm.KillCount}";
            }

            PlayerController player = _player != null ? _player : PlayerController.Instance;
            if (player != null)
            {
                if (_dashFill != null)
                {
                    _dashFill.fillAmount = player.DashCooldownNormalized;
                    _dashFill.color = player.IsDashBoostReady
                        ? new Color(1.00f, 0.80f, 0.22f, 1f)
                        : new Color(0.22f, 0.85f, 1.00f, 1f);
                }

                if (_dashStatusText != null)
                {
                    _dashStatusText.text = player.IsDashBoostReady
                        ? "DASH BOOST READY! [LMB / E] FINISHER"
                        : "[SPACE/SHIFT] DASH   |   [LMB/E] SLASH FINISHER";
                }
            }

            HandleKeyboardShortcuts();
        }

        private void HandleKeyboardShortcuts()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null)
            {
                return;
            }

            if (_levelUpPanel != null && _levelUpPanel.activeSelf && _activeOptions.Count >= 3)
            {
                if (kb.digit1Key.wasPressedThisFrame) ChooseOption(0);
                else if (kb.digit2Key.wasPressedThisFrame) ChooseOption(1);
                else if (kb.digit3Key.wasPressedThisFrame) ChooseOption(2);
            }
            else if (_gameOverPanel != null && _gameOverPanel.activeSelf)
            {
                if (kb.rKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame)
                {
                    (_manager != null ? _manager : GameManager.Instance)?.RestartGame();
                }
            }
        }

        private void ShowLevelUpPanel(List<UpgradeOption> options)
        {
            _activeOptions = options;
            if (_levelUpPanel == null)
            {
                return;
            }

            for (int i = 0; i < _upgradeButtons.Count; i++)
            {
                bool hasOption = i < options.Count;
                _upgradeButtons[i].gameObject.SetActive(hasOption);
                if (hasOption)
                {
                    _upgradeTitles[i].text = $"[{i + 1}] {options[i].Title}";
                    _upgradeDescs[i].text = options[i].Description;
                }
            }

            _levelUpPanel.SetActive(true);
        }

        private void ChooseOption(int index)
        {
            if (index < 0 || index >= _activeOptions.Count)
            {
                return;
            }

            UpgradeOption chosen = _activeOptions[index];
            _levelUpPanel.SetActive(false);
            (_manager != null ? _manager : GameManager.Instance)?.SelectUpgrade(chosen);
        }

        private void ShowGameOverPanel()
        {
            GameManager gm = _manager != null ? _manager : GameManager.Instance;
            if (_gameOverPanel == null || gm == null)
            {
                return;
            }

            int mins = Mathf.FloorToInt(gm.ElapsedTime / 60f);
            int secs = Mathf.FloorToInt(gm.ElapsedTime % 60f);
            _gameOverStatsText.text =
                $"TIME SURVIVED: {mins:00}:{secs:00}\nLEVEL REACHED: {gm.Level}\nENEMIES DEFEATED: {gm.KillCount}";
            _gameOverPanel.SetActive(true);
        }

        private void BuildCanvas()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;

            gameObject.AddComponent<GraphicRaycaster>();

            // Top EXP bar
            CreateBar(transform, "ExpBarBg", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -14f), new Vector2(0f, 14f),
                new Color(0.08f, 0.10f, 0.15f, 0.9f), new Color(0.20f, 0.90f, 0.48f, 1f), out _expFill);

            // Level badge
            _levelText = CreateText(transform, "LevelText", "LV 1", 22, TextAnchor.UpperLeft, Color.white);
            RectTransform lvRect = _levelText.rectTransform;
            lvRect.anchorMin = new Vector2(0f, 1f);
            lvRect.anchorMax = new Vector2(0f, 1f);
            lvRect.pivot = new Vector2(0f, 1f);
            lvRect.anchoredPosition = new Vector2(20f, -24f);
            lvRect.sizeDelta = new Vector2(180f, 34f);

            // Top-center timer & kills
            _statsText = CreateText(transform, "StatsText", "00:00   |   KILLS 0", 24, TextAnchor.UpperCenter, Color.white);
            RectTransform statsRect = _statsText.rectTransform;
            statsRect.anchorMin = new Vector2(0.5f, 1f);
            statsRect.anchorMax = new Vector2(0.5f, 1f);
            statsRect.pivot = new Vector2(0.5f, 1f);
            statsRect.anchoredPosition = new Vector2(0f, -22f);
            statsRect.sizeDelta = new Vector2(420f, 36f);

            // Bottom-left HP bar
            GameObject hpBar = CreateBar(transform, "HpBar", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 54f), new Vector2(280f, 26f),
                new Color(0.16f, 0.06f, 0.08f, 0.92f), new Color(0.92f, 0.22f, 0.28f, 1f), out _hpFill);
            _hpText = CreateText(hpBar.transform, "HpText", "HP 100 / 100", 16, TextAnchor.MiddleCenter, Color.white);
            StretchFull(_hpText.rectTransform);

            // Bottom-left Dash bar + hint
            CreateBar(transform, "DashBar", new Vector2(0f, 0f), new Vector2(0f, 0f), new Vector2(20f, 24f), new Vector2(280f, 16f),
                new Color(0.08f, 0.14f, 0.20f, 0.92f), new Color(0.22f, 0.85f, 1.00f, 1f), out _dashFill);

            _dashStatusText = CreateText(transform, "DashHint", "[SPACE/SHIFT] DASH   |   [LMB/E] SLASH FINISHER", 15, TextAnchor.LowerLeft, new Color(0.85f, 0.92f, 1f, 0.9f));
            RectTransform hintRect = _dashStatusText.rectTransform;
            hintRect.anchorMin = new Vector2(0f, 0f);
            hintRect.anchorMax = new Vector2(0f, 0f);
            hintRect.pivot = new Vector2(0f, 0f);
            hintRect.anchoredPosition = new Vector2(316f, 24f);
            hintRect.sizeDelta = new Vector2(620f, 28f);

            BuildLevelUpPanel();
            BuildGameOverPanel();
        }

        private void BuildLevelUpPanel()
        {
            _levelUpPanel = CreatePanel(transform, "LevelUpPanel", new Color(0.04f, 0.05f, 0.09f, 0.82f));
            StretchFull(_levelUpPanel.GetComponent<RectTransform>());

            Text header = CreateText(_levelUpPanel.transform, "Header", "LEVEL UP! CHOOSE AN UPGRADE", 34, TextAnchor.MiddleCenter, new Color(1f, 0.88f, 0.30f, 1f));
            RectTransform headerRect = header.rectTransform;
            headerRect.anchorMin = new Vector2(0.5f, 0.78f);
            headerRect.anchorMax = new Vector2(0.5f, 0.78f);
            headerRect.sizeDelta = new Vector2(700f, 60f);

            for (int i = 0; i < 3; i++)
            {
                int capturedIndex = i;
                GameObject card = CreatePanel(_levelUpPanel.transform, $"UpgradeCard_{i}", new Color(0.14f, 0.17f, 0.25f, 0.98f));
                RectTransform cardRect = card.GetComponent<RectTransform>();
                cardRect.anchorMin = new Vector2(0.5f, 0.48f);
                cardRect.anchorMax = new Vector2(0.5f, 0.48f);
                cardRect.sizeDelta = new Vector2(300f, 220f);
                cardRect.anchoredPosition = new Vector2((i - 1) * 330f, 0f);

                Button btn = card.AddComponent<Button>();
                ColorBlock colors = btn.colors;
                colors.normalColor = new Color(0.14f, 0.17f, 0.25f, 1f);
                colors.highlightedColor = new Color(0.24f, 0.32f, 0.46f, 1f);
                colors.pressedColor = new Color(0.32f, 0.46f, 0.62f, 1f);
                btn.colors = colors;
                btn.onClick.AddListener(() => ChooseOption(capturedIndex));

                Text title = CreateText(card.transform, "Title", "UPGRADE", 22, TextAnchor.MiddleCenter, new Color(0.45f, 0.92f, 1f, 1f));
                RectTransform tRect = title.rectTransform;
                tRect.anchorMin = new Vector2(0.08f, 0.58f);
                tRect.anchorMax = new Vector2(0.92f, 0.90f);
                tRect.offsetMin = Vector2.zero;
                tRect.offsetMax = Vector2.zero;

                Text desc = CreateText(card.transform, "Desc", "Description", 18, TextAnchor.MiddleCenter, Color.white);
                RectTransform dRect = desc.rectTransform;
                dRect.anchorMin = new Vector2(0.08f, 0.14f);
                dRect.anchorMax = new Vector2(0.92f, 0.56f);
                dRect.offsetMin = Vector2.zero;
                dRect.offsetMax = Vector2.zero;

                _upgradeButtons.Add(btn);
                _upgradeTitles.Add(title);
                _upgradeDescs.Add(desc);
            }

            _levelUpPanel.SetActive(false);
        }

        private void BuildGameOverPanel()
        {
            _gameOverPanel = CreatePanel(transform, "GameOverPanel", new Color(0.05f, 0.02f, 0.04f, 0.88f));
            StretchFull(_gameOverPanel.GetComponent<RectTransform>());

            Text title = CreateText(_gameOverPanel.transform, "Title", "GAME OVER", 48, TextAnchor.MiddleCenter, new Color(1f, 0.30f, 0.34f, 1f));
            RectTransform tRect = title.rectTransform;
            tRect.anchorMin = new Vector2(0.5f, 0.68f);
            tRect.anchorMax = new Vector2(0.5f, 0.68f);
            tRect.sizeDelta = new Vector2(540f, 70f);

            _gameOverStatsText = CreateText(_gameOverPanel.transform, "Stats", "", 24, TextAnchor.MiddleCenter, Color.white);
            RectTransform sRect = _gameOverStatsText.rectTransform;
            sRect.anchorMin = new Vector2(0.5f, 0.50f);
            sRect.anchorMax = new Vector2(0.5f, 0.50f);
            sRect.sizeDelta = new Vector2(540f, 130f);

            GameObject restartGo = CreatePanel(_gameOverPanel.transform, "RestartButton", new Color(0.20f, 0.72f, 0.45f, 1f));
            RectTransform bRect = restartGo.GetComponent<RectTransform>();
            bRect.anchorMin = new Vector2(0.5f, 0.30f);
            bRect.anchorMax = new Vector2(0.5f, 0.30f);
            bRect.sizeDelta = new Vector2(280f, 64f);

            Button restartBtn = restartGo.AddComponent<Button>();
            restartBtn.onClick.AddListener(() => (_manager != null ? _manager : GameManager.Instance)?.RestartGame());

            Text btnLabel = CreateText(restartGo.transform, "Label", "RESTART [R]", 24, TextAnchor.MiddleCenter, Color.white);
            StretchFull(btnLabel.rectTransform);

            _gameOverPanel.SetActive(false);
        }

        private GameObject CreateBar(
            Transform parent,
            string name,
            Vector2 anchorMin,
            Vector2 anchorMax,
            Vector2 anchoredPos,
            Vector2 sizeDelta,
            Color bgColor,
            Color fillColor,
            out Image fillImage)
        {
            GameObject bg = CreatePanel(parent, name, bgColor);
            RectTransform bgRect = bg.GetComponent<RectTransform>();
            bgRect.anchorMin = anchorMin;
            bgRect.anchorMax = anchorMax;
            bgRect.pivot = new Vector2(anchorMin.x, anchorMin.y);
            bgRect.anchoredPosition = anchoredPos;
            bgRect.sizeDelta = sizeDelta;

            GameObject fillGo = new GameObject("Fill");
            fillGo.transform.SetParent(bg.transform, false);
            fillImage = fillGo.AddComponent<Image>();
            fillImage.color = fillColor;
            fillImage.type = Image.Type.Filled;
            fillImage.fillMethod = Image.FillMethod.Horizontal;
            fillImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            fillImage.fillAmount = 1f;
            StretchFull(fillImage.rectTransform);

            return bg;
        }

        private static GameObject CreatePanel(Transform parent, string name, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Image img = go.AddComponent<Image>();
            img.color = color;
            return go;
        }

        private Text CreateText(Transform parent, string name, string content, int fontSize, TextAnchor alignment, Color color)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            Text txt = go.AddComponent<Text>();
            txt.font = _font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = alignment;
            txt.color = color;
            txt.fontStyle = FontStyle.Bold;
            return txt;
        }

        private static void StretchFull(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Font ResolveFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Font.CreateDynamicFontFromOSFont("Arial", 18);
            }

            return font;
        }
    }
}
