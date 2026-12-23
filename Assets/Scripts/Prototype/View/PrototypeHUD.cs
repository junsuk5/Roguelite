using System.Collections;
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

        private static readonly Color Ink = new Color32(12, 10, 18, 255);
        private static readonly Color Red = new Color32(235, 12, 51, 255);
        private static readonly Color Aqua = new Color32(60, 247, 240, 255);
        private static readonly Color Paper = new Color32(255, 252, 241, 255);
        private static readonly Color Track = new Color32(65, 56, 74, 255);

        private Font _font;
        private InkPanel _hpFill;
        private InkPanel _expFill;
        private InkPanel _dashFill;
        private Text _hpText;
        private Text _levelText;
        private Text _statsText;
        private Text _killsText;
        private RectTransform _combat;
        private Text _dashStatusText;

        private GameObject _levelUpPanel;
        private readonly List<Button> _upgradeButtons = new List<Button>();
        private readonly List<Text> _upgradeTitles = new List<Text>();
        private readonly List<Text> _upgradeDescs = new List<Text>();
        private List<UpgradeOption> _activeOptions = new List<UpgradeOption>();

        private GameObject _gameOverPanel;
        private readonly Text[] _results = new Text[3];
        private RectTransform _restart;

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

            if (_combat != null && !_combat.gameObject.activeSelf)
            {
                HandleKeyboardShortcuts();
                return;
            }

            if (_hpFill != null)
            {
                _hpFill.Fraction = gm.MaxHp > 0 ? (float)gm.CurrentHp / gm.MaxHp : 0f;
            }

            if (_hpText != null)
            {
                _hpText.text = $"{gm.CurrentHp} / {gm.MaxHp}";
            }

            if (_expFill != null)
            {
                _expFill.Fraction = gm.ExpToNextLevel > 0 ? (float)gm.CurrentExp / gm.ExpToNextLevel : 0f;
            }

            if (_levelText != null)
            {
                _levelText.text = $"LV {gm.Level}";
            }

            if (_statsText != null)
            {
                int mins = Mathf.FloorToInt(gm.ElapsedTime / 60f);
                int secs = Mathf.FloorToInt(gm.ElapsedTime % 60f);
                _statsText.text = $"{mins:00}:{secs:00}";
                _killsText.text = $"KILLS  {gm.KillCount}";
            }

            PlayerController player = _player != null ? _player : PlayerController.Instance;
            if (player != null)
            {
                if (_dashFill != null)
                {
                    _dashFill.Fraction = player.DashCooldownNormalized;
                    _dashFill.color = player.IsDashBoostReady ? Paper : Aqua;
                }

                if (_dashStatusText != null)
                {
                    _dashStatusText.text = player.IsDashBoostReady
                        ? "BOOST READY   /   LMB or E"
                        : "FINISHER   /   LMB or E";
                    _dashStatusText.color = player.IsDashBoostReady ? Aqua : Paper;
                }
            }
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
                    _upgradeTitles[i].text = options[i].Title;
                    _upgradeDescs[i].text = options[i].Description;
                }
            }

            _combat.gameObject.SetActive(false);
            _levelUpPanel.SetActive(true);
            for (int i = 0; i < _upgradeButtons.Count; i++)
            {
                StartCoroutine(SlideIn((RectTransform)_upgradeButtons[i].transform, i));
            }
        }

        private void ChooseOption(int index)
        {
            if (!_levelUpPanel.activeSelf || index < 0 || index >= _activeOptions.Count)
            {
                return;
            }

            UpgradeOption chosen = _activeOptions[index];
            StopAllCoroutines();
            _levelUpPanel.SetActive(false);
            _combat.gameObject.SetActive(true);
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
            StopAllCoroutines();
            _levelUpPanel.SetActive(false);
            _combat.gameObject.SetActive(false);
            _results[0].text = $"{mins:00}:{secs:00}";
            _results[1].text = gm.Level.ToString();
            _results[2].text = gm.KillCount.ToString();
            _gameOverPanel.SetActive(true);
            for (int i = 0; i < _results.Length; i++)
            {
                StartCoroutine(SlideIn((RectTransform)_results[i].transform.parent, i));
            }
            StartCoroutine(SlideIn(_restart, 3));
        }

        private static IEnumerator SlideIn(RectTransform row, int index)
        {
            // Move the anchors so repeated offers always start from the same layout,
            // even if a shortcut interrupted the previous slide during the pause.
            Vector2 end = Vector2.one * 0.5f;
            float start = Time.unscaledTime + index * 0.045f;
            while (Time.unscaledTime < start + 0.2f)
            {
                float t = Mathf.Clamp01((Time.unscaledTime - start) / 0.2f);
                row.anchorMin = row.anchorMax = end + Vector2.right * (0.75f * Mathf.Pow(1f - t, 3f));
                yield return null;
            }
            row.anchorMin = row.anchorMax = end;
        }

        private void BuildCanvas()
        {
            Canvas canvas = gameObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;

            CanvasScaler scaler = gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

            gameObject.AddComponent<GraphicRaycaster>();

            _combat = Group(transform, "Combat");
            StretchFull(_combat);
            BuildCombatHUD();
            BuildLevelUpPanel();
            BuildGameOverPanel();
        }

        private void BuildCombatHUD()
        {
            RectTransform rank = Corner("Rank", Vector2.up, 185, -51, 2);
            Cut(rank, "Shadow", Red, -101, -6, 126, 52, 20, -5);
            Cut(rank, "Badge", Paper, -104, 0, 120, 50, 16);
            _levelText = Label(rank, "LevelText", "LV 1", 30, Ink, -104, 0, 108, 44);
            Cut(rank, "Experience", Ink, 61, 0, 228, 32, 12);
            Label(rank, "Legend", "XP", 16, Paper, -19, 0, 36, 28);
            _expFill = Meter(rank, "ExpBarBg", 76, 0, 148, 10, Aqua);

            RectTransform score = Corner("Score", Vector2.one, -177, -50, -2);
            Cut(score, "Underline", Red, 0, -5, 310, 46, 18, 2);
            Cut(score, "Backing", Paper, 0, 0, 312, 46, 18);
            Cut(score, "Clock", Ink, -74, 0, 164, 46, 18);
            _statsText = Label(score, "StatsText", "00:00", 32, Paper, -74, 0, 140, 44);
            _killsText = Label(score, "Kills", "KILLS  0", 21, Ink, 72, 0, 138, 36);

            RectTransform vitals = Corner("Vitals", Vector2.zero, 205, 76, 3);
            Cut(vitals, "Slash", Red, -20, -11, 326, 85, 43, -6);
            Cut(vitals, "Border", Paper, 0, 0, 372, 84, 32);
            Cut(vitals, "Backing", Ink, 0, 0, 360, 76, 29);
            Label(vitals, "Health", "HP", 24, Paper, -127, 16, 58, 36);
            _hpFill = Meter(vitals, "HpBar", -15, 16, 164, 20, Red);
            _hpText = Label(vitals, "HpText", "", 17, Paper, 112, 16, 92, 30);
            Label(vitals, "Dash", "DASH", 17, Aqua, -124, -16, 68, 28);
            _dashFill = Meter(vitals, "DashBar", 27, -16, 236, 10, Aqua);

            RectTransform hints = Corner("Controls", Vector2.right, -184, 63, -2);
            Cut(hints, "DashTag", Paper, 37, 19, 244, 32, 14);
            Label(hints, "DashKeys", "DASH   /   SPACE or SHIFT", 16, Ink, 37, 19, 206, 30);
            Cut(hints, "Accent", Red, 7, -22, 292, 40, 22, 2);
            Cut(hints, "FinisherTag", Ink, 0, -17, 286, 38, 16);
            _dashStatusText = Label(hints, "DashHint", "", 18, Paper, 0, -17, 260, 34);
        }

        private RectTransform Corner(string name, Vector2 anchor, float x, float y, float angle)
        {
            RectTransform group = Group(_combat, name);
            group.anchorMin = group.anchorMax = anchor;
            Place(group, x, y, 0, 0, angle);
            return group;
        }

        private static InkPanel Meter(Transform parent, string name, float x, float y, float width, float height, Color color)
        {
            InkPanel track = Cut(parent, name, Track, x, y, width, height, height / 2);
            return Cut(track.transform, "Fill", color, 0, 0, width, height, height / 2);
        }

        private void BuildLevelUpPanel()
        {
            _levelUpPanel = BuildPoster("LevelUpPanel", "LEVEL", "UP!", PixelSpriteFactory.GetPlayerAttackSprite());
            Transform root = _levelUpPanel.transform;
            Cut(root, "Banner", Paper, 255, 236, 416, 48, 24, 3);
            Label(root, "Header", "CHOOSE AN UPGRADE", 27, Ink, 255, 236, 380, 44, 3);

            for (int i = 0; i < 3; i++)
            {
                int capturedIndex = i;
                InkButton btn = ActionRow(root, $"UpgradeCard_{i}", 298 - 34 * i, 116 - 150 * i, 578, 113);
                btn.onClick.AddListener(() => ChooseOption(capturedIndex));
                Cut(btn.transform, "Key", Red, -246, 10, 89, 102, 8, -9).raycastTarget = true;
                Label(btn.transform, "Number", (i + 1).ToString(), 74, Paper, -246, 10, 85, 100, -9);
                Text title = Label(btn.transform, "Title", "", 34, Paper, 32, 19, 438, 48);
                Text desc = Label(btn.transform, "Desc", "", 19, Paper, 32, -19, 438, 34);
                title.alignment = desc.alignment = TextAnchor.MiddleLeft;
                desc.fontStyle = FontStyle.Normal;

                _upgradeButtons.Add(btn);
                _upgradeTitles.Add(title);
                _upgradeDescs.Add(desc);
            }

            _levelUpPanel.SetActive(false);
        }

        private void BuildGameOverPanel()
        {
            _gameOverPanel = BuildPoster("GameOverPanel", "GAME", "OVER", PixelSpriteFactory.GetPlayerDashSprite());
            Transform root = _gameOverPanel.transform;
            string[] legends = { "TIME SURVIVED", "LEVEL REACHED", "ENEMIES DEFEATED" };
            for (int i = 0; i < legends.Length; i++)
            {
                RectTransform row = Group(root, $"Result{i}");
                Place(row, 286 - i * 32, 168 - i * 96, 524, 76, 3);
                Cut(row, "Stripe", Red, -6, -5, 534, 76, 23);
                Cut(row, "Paper", Paper, 0, 0, 524, 76, 23);
                Cut(row, "Legend", Ink, -95, 0, 334, 76, 23);
                Label(row, "Caption", legends[i], 24, Paper, -95, 0, 306, 52);
                _results[i] = Label(row, "Value", "", 40, Ink, 154, 0, 170, 66);
            }

            InkButton restart = ActionRow(root, "RestartButton", 213, -186, 427, 84);
            restart.onClick.AddListener(() => (_manager != null ? _manager : GameManager.Instance)?.RestartGame());
            _restart = (RectTransform)restart.transform;
            Label(_restart, "Label", "RESTART", 36, Paper, -78, 0, 206, 62);
            Cut(_restart, "Key", Paper, 100, 0, 166, 46, 16);
            Label(_restart, "Shortcut", "R  /  ENTER", 22, Ink, 100, 0, 145, 44);
            _gameOverPanel.SetActive(false);
        }

        private GameObject BuildPoster(string name, string top, string bottom, Sprite sprite)
        {
            InkPanel panel = Cut(transform, name, new Color32(19, 16, 26, 255), 0, 0, 0, 0);
            StretchFull(panel.rectTransform);
            panel.raycastTarget = true;
            Transform root = panel.transform;
            Cut(root, "PaperEdge", Paper, -431, 0, 884, 1300, 410);
            Cut(root, "RedField", Red, -451, 0, 886, 1300, 410);
            Cut(root, "ScreenTone", new Color32(42, 0, 12, 174), -428, 0, 650, 880).Halftone = true;
            Cut(root, "Slash", Ink, -400, -104, 860, 176, 165, 16);
            Cut(root, "SpeedLine", Paper, -396, -210, 716, 12, 74, 16);
            Cut(root, "Trail", Ink, -353, -242, 584, 26, 83, 16);
            Cut(root, "Streak", Paper, -460, -73, 460, 8, 42, 16);
            Cut(root, "SpeedLine", Paper, -532, -18, 180, 5, 28, 16);
            Cut(root, "Trail", Red, -101, -139, 128, 7, 32, 16);
            Cut(root, "Trail", Red, -121, -156, 94, 4, 16, 16);

            var hero = new GameObject("Hero", typeof(RectTransform)).AddComponent<UnityEngine.UI.Image>();
            hero.transform.SetParent(root, false);
            hero.raycastTarget = false;
            hero.sprite = sprite;
            hero.preserveAspect = true;
            Place(hero.rectTransform, -362, -120, 370, 370, 0);
            Shadow shadow = hero.gameObject.AddComponent<Shadow>();
            shadow.effectDistance = new Vector2(-12, -6);
            shadow.effectColor = Ink;

            RectTransform lettering = Group(root, "Headline");
            Place(lettering, -344, 179, 0, 0, 9);
            Word(lettering, top, -30, 55, 92, false);
            Word(lettering, bottom, 36, -54, 115, true);
            return panel.gameObject;
        }

        private void Word(Transform parent, string word, float x, float y, float size, bool inverted)
        {
            float width = size * 0.83f;
            for (int i = 0; i < word.Length; i++)
            {
                bool odd = i % 2 != 0;
                float offset = (i - (word.Length - 1) / 2f) * width;
                InkPanel tile = Cut(parent, "Cutout", inverted ? Paper : Ink, x + offset,
                    y + (odd ? -4 : 4), width + 5, size, 6, odd ? -7 : 4);
                Label(tile.transform, "Letter", word[i].ToString(), (int)(size * (odd ? 0.85f : 0.94f)),
                    inverted ? Ink : Paper, 0, 0, size * 1.2f, size * 1.3f);
            }
        }

        private static InkButton ActionRow(Transform parent, string name, float x, float y, float width, float height)
        {
            RectTransform row = Group(parent, name);
            Place(row, x, y, width, height, 3);
            Cut(row, "Offset", Red, 12, -9, width + 12, height + 4, 34, -1);
            Cut(row, "Edge", Paper, 0, 0, width + 12, height + 10, 30);
            InkPanel face = Cut(row, "Face", Color.white, 0, 0, width, height, 30);
            face.raycastTarget = true;
            InkButton button = row.gameObject.AddComponent<InkButton>();
            button.targetGraphic = face;
            ColorBlock colors = button.colors;
            colors.normalColor = Ink;
            colors.highlightedColor = colors.selectedColor = new Color32(183, 0, 34, 255);
            colors.pressedColor = new Color32(118, 0, 28, 255);
            colors.disabledColor = Track;
            colors.fadeDuration = 0.1f;
            button.colors = colors;
            return button;
        }

        private static RectTransform Group(Transform parent, string name)
        {
            var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
            rect.SetParent(parent, false);
            return rect;
        }

        private static void Place(RectTransform rect, float x, float y, float width, float height, float angle)
        {
            rect.anchoredPosition = new Vector2(x, y);
            rect.sizeDelta = new Vector2(width, height);
            rect.localRotation = Quaternion.Euler(0, 0, angle);
        }

        private static InkPanel Cut(Transform parent, string name, Color color, float x, float y,
            float width, float height, float slant = 0, float angle = 0)
        {
            RectTransform rect = Group(parent, name);
            Place(rect, x, y, width, height, angle);
            InkPanel panel = rect.gameObject.AddComponent<InkPanel>();
            panel.raycastTarget = false;
            panel.color = color;
            panel.Slant = slant;
            return panel;
        }

        private Text Label(Transform parent, string name, string content, int fontSize, Color color,
            float x, float y, float width, float height, float angle = 0)
        {
            RectTransform rect = Group(parent, name);
            Place(rect, x, y, width, height, angle);
            Text txt = rect.gameObject.AddComponent<Text>();
            txt.raycastTarget = false;
            txt.font = _font;
            txt.text = content;
            txt.fontSize = fontSize;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.color = color;
            txt.fontStyle = FontStyle.BoldAndItalic;
            txt.resizeTextForBestFit = true;
            txt.resizeTextMinSize = 14;
            txt.resizeTextMaxSize = fontSize;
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
