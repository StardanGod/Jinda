using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ArrowPlus.Ads;
using ArrowPlus.Core;
using ArrowPlus.Levels;
using ArrowPlus.Save;

namespace ArrowPlus.UI
{
    /// <summary>Builds the whole UI at runtime (works in any empty scene) and runs the screens.</summary>
    public sealed class GameApp : MonoBehaviour
    {
        const int PerPage = 20;
        IAdService ads = new MockAdService();   // replace with a real rewarded-ad SDK adapter
        Font font; Canvas canvas; GameObject home, game, overlay;
        int page; int level; Session session; BoardGraphic board;
        Text levelText, leftText, hintCount, wandCount; List<Image> drops = new List<Image>();
        Text overlayTitle, overlayInfo; Button overlayNext, overlayRetry, overlayLast;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot() { if (FindObjectOfType<GameApp>() == null) new GameObject("ArrowPlus").AddComponent<GameApp>(); }

        void Awake()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.Portrait;
            font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (FindObjectOfType<Camera>() == null) { var c = new GameObject("Cam").AddComponent<Camera>(); c.backgroundColor = Theme.Bg; c.clearFlags = CameraClearFlags.SolidColor; }
            if (FindObjectOfType<EventSystem>() == null) { var e = new GameObject("Events"); e.AddComponent<EventSystem>(); e.AddComponent<StandaloneInputModule>(); }
            var cg = new GameObject("Canvas"); canvas = cg.AddComponent<Canvas>(); canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var sc = cg.AddComponent<CanvasScaler>(); sc.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; sc.referenceResolution = new Vector2(1080, 1920); sc.matchWidthOrHeight = .5f;
            cg.AddComponent<GraphicRaycaster>();
            Fill(Panel(cg.transform, "Bg", Theme.Bg));
            page = (Mathf.Clamp(SaveData.Unlocked, 1, 1000) - 1) / PerPage;
            BuildHome(); BuildGame(); BuildOverlay();
            ShowHome();
        }

        // ---------- helpers ----------
        RectTransform Rect(Transform p, string n) { var g = new GameObject(n, typeof(RectTransform)); g.transform.SetParent(p, false); return g.GetComponent<RectTransform>(); }
        RectTransform Panel(Transform p, string n, Color c) { var r = Rect(p, n); r.gameObject.AddComponent<Image>().color = c; return r; }
        void Fill(RectTransform r) { r.anchorMin = Vector2.zero; r.anchorMax = Vector2.one; r.offsetMin = r.offsetMax = Vector2.zero; }
        void Place(RectTransform r, float x0, float y0, float x1, float y1) { r.anchorMin = new Vector2(x0, y0); r.anchorMax = new Vector2(x1, y1); r.offsetMin = r.offsetMax = Vector2.zero; }
        Text Label(Transform p, string txt, int size, Color c, TextAnchor a = TextAnchor.MiddleCenter)
        { var r = Rect(p, "Text"); var t = r.gameObject.AddComponent<Text>(); t.font = font; t.text = txt; t.fontSize = size; t.color = c; t.alignment = a; t.raycastTarget = false; Fill(r); return t; }
        Button Btn(Transform p, string txt, Color bg, Color fg, int size, UnityEngine.Events.UnityAction act)
        { var r = Panel(p, "Btn", bg); var b = r.gameObject.AddComponent<Button>(); b.targetGraphic = r.GetComponent<Image>(); b.onClick.AddListener(act); Label(r, txt, size, fg); return b; }

        // ---------- home / level select (10 chapters x 100 levels, 20 per page) ----------
        Text homeHeader; List<Button> levelButtons = new List<Button>(); List<Text> levelLabels = new List<Text>();
        void BuildHome()
        {
            home = Panel(canvas.transform, "Home", Theme.Bg).gameObject; Fill(home.GetComponent<RectTransform>());
            var t = Label(home.transform, Strings.Title, 96, Theme.Ink); Place(t.rectTransform, .05f, .86f, .95f, .96f);
            homeHeader = Label(home.transform, "", 44, Theme.Ink); Place(homeHeader.rectTransform, .15f, .80f, .85f, .86f);
            var prev = Btn(home.transform, "<", Theme.Board, Theme.Ink, 56, () => { page = Mathf.Max(0, page - 1); RefreshHome(); }); Place(prev.GetComponent<RectTransform>(), .04f, .80f, .14f, .86f);
            var next = Btn(home.transform, ">", Theme.Board, Theme.Ink, 56, () => { page = Mathf.Min(1000 / PerPage - 1, page + 1); RefreshHome(); }); Place(next.GetComponent<RectTransform>(), .86f, .80f, .96f, .86f);
            var grid = Rect(home.transform, "Grid"); Place(grid, .04f, .06f, .96f, .78f);
            var gl = grid.gameObject.AddComponent<GridLayoutGroup>(); gl.constraint = GridLayoutGroup.Constraint.FixedColumnCount; gl.constraintCount = 4; gl.spacing = new Vector2(16, 16);
            gl.cellSize = new Vector2(220, 170); gl.childAlignment = TextAnchor.UpperCenter;
            for (int i = 0; i < PerPage; i++)
            {
                int idx = i; var b = Btn(grid, "", Theme.Board, Theme.Ink, 40, () => StartLevel(page * PerPage + idx + 1));
                levelButtons.Add(b); levelLabels.Add(b.GetComponentInChildren<Text>());
            }
        }
        void RefreshHome()
        {
            int first = page * PerPage + 1; int chapter = (first - 1) / 100 + 1;
            homeHeader.text = Strings.Chapter + chapter + "   ·   " + first + "–" + (first + PerPage - 1);
            for (int i = 0; i < PerPage; i++)
            {
                int lv = first + i; bool open = lv <= SaveData.Unlocked;
                levelButtons[i].interactable = open;
                levelButtons[i].GetComponent<Image>().color = open ? Theme.Board : Theme.LostDrop;
                levelLabels[i].text = open ? lv + "\n<size=26>" + LevelRepository.Tier(lv) + "</size>" : lv.ToString();
                levelLabels[i].supportRichText = true;
            }
        }
        void ShowHome() { game.SetActive(false); overlay.SetActive(false); home.SetActive(true); RefreshHome(); }

        // ---------- game screen ----------
        void BuildGame()
        {
            game = Panel(canvas.transform, "Game", Theme.Bg).gameObject; Fill(game.GetComponent<RectTransform>());
            var back = Btn(game.transform, Strings.Back, Theme.Board, Theme.Ink, 56, ShowHome); Place(back.GetComponent<RectTransform>(), .03f, .91f, .14f, .97f);
            var dr = Rect(game.transform, "Drops"); Place(dr, .16f, .91f, .60f, .97f);
            var hl = dr.gameObject.AddComponent<HorizontalLayoutGroup>(); hl.spacing = 14; hl.childAlignment = TextAnchor.MiddleLeft; hl.childForceExpandWidth = hl.childForceExpandHeight = false;
            for (int i = 0; i < Session.StartLives; i++) { var d = Rect(dr, "Drop").gameObject.AddComponent<Image>(); d.rectTransform.sizeDelta = new Vector2(48, 48); var le = d.gameObject.AddComponent<LayoutElement>(); le.preferredWidth = le.preferredHeight = 48; drops.Add(d); }
            levelText = Label(game.transform, "", 40, Theme.Ink, TextAnchor.MiddleRight); Place(levelText.rectTransform, .55f, .91f, .97f, .97f);
            var bp = Panel(game.transform, "BoardPanel", Theme.Board); Place(bp, .04f, .30f, .96f, .30f + .92f * 0f + .0f);
            bp.anchorMin = new Vector2(.04f, .26f); bp.anchorMax = new Vector2(.96f, .88f);
            var bg = Rect(bp, "Board"); Fill(bg); bg.offsetMin = new Vector2(12, 12); bg.offsetMax = new Vector2(-12, -12);
            board = bg.gameObject.AddComponent<BoardGraphic>(); board.OnArrowTapped = OnTap;
            leftText = Label(game.transform, "", 34, Theme.Ink); Place(leftText.rectTransform, .04f, .20f, .96f, .25f);
            var hint = Btn(game.transform, "", Theme.Hint, Theme.Ink, 40, OnHint); Place(hint.GetComponent<RectTransform>(), .05f, .06f, .35f, .17f); hintCount = hint.GetComponentInChildren<Text>();
            var wand = Btn(game.transform, "", Theme.Purple, Color.white, 40, OnWand); Place(wand.GetComponent<RectTransform>(), .37f, .06f, .63f, .17f); wandCount = wand.GetComponentInChildren<Text>();
            var undo = Btn(game.transform, Strings.UndoAd, Theme.Board, Theme.Ink, 36, OnUndo); Place(undo.GetComponent<RectTransform>(), .65f, .06f, .95f, .17f);
        }

        void StartLevel(int lv)
        {
            level = lv; session = new Session(LevelRepository.Create(lv)); board.Board = session.Board; board.HighlightId = -1; board.FlashId = -1;
            home.SetActive(false); overlay.SetActive(false); game.SetActive(true); RefreshGame(); board.SetVerticesDirty();
        }

        void RefreshGame()
        {
            levelText.text = Strings.Level + level + "  ·  " + LevelRepository.Tier(level);
            for (int i = 0; i < drops.Count; i++) drops[i].color = i < session.Lives ? Theme.Drop : Theme.LostDrop;
            leftText.text = session.Board.AliveCount + Strings.ArrowsLeft;
            hintCount.text = Strings.Hint + "  " + SaveData.Hints; wandCount.text = Strings.Wand + "  " + SaveData.Wands;
            board.SetVerticesDirty();
        }

        void OnTap(int id)
        {
            if (session == null || session.Over) return;
            board.HighlightId = -1;
            var a = session.Board.Arrows[id];
            var r = session.Tap(id, out int blocker);
            if (r == TapResult.Cleared) { board.SlideOut(a); Buzz(20); }
            else if (r == TapResult.Blocked) { board.FlashId = id; board.FlashT = .35f; Buzz(60); }
            RefreshGame();
            if (session.Won) { SaveData.OnLevelWon(level); ShowOverlay(true); }
            else if (session.Failed) ShowOverlay(false);
        }

        void OnHint()
        {
            if (session == null || session.Over || SaveData.Hints <= 0) { if (session != null && !session.Over) ads.ShowRewarded(Placements.Hint, ok => { if (ok) { SaveData.Hints++; RefreshGame(); } }); return; }
            var a = session.Hint(); if (a == null) return; SaveData.Hints--; board.HighlightId = a.Id; RefreshGame();
        }

        void OnWand()
        {
            if (session == null || session.Over) return;
            if (SaveData.Wands <= 0) { ads.ShowRewarded(Placements.Wand, ok => { if (ok) { SaveData.Wands++; RefreshGame(); } }); return; }
            var a = session.Wand(); if (a == null) return; SaveData.Wands--; board.SlideOut(a); board.HighlightId = -1; RefreshGame();
            if (session.Won) { SaveData.OnLevelWon(level); ShowOverlay(true); }
        }

        void OnUndo()
        {
            if (session == null || !session.CanUndo) return;
            ads.ShowRewarded(Placements.Undo, ok => { if (ok && session.Undo()) { board.HighlightId = -1; RefreshGame(); } });
        }

        // ---------- win / fail overlay ----------
        void BuildOverlay()
        {
            overlay = Panel(canvas.transform, "Overlay", new Color(.12f, .16f, .27f, .72f)).gameObject; Fill(overlay.GetComponent<RectTransform>());
            var card = Panel(overlay.transform, "Card", Theme.Board); Place(card, .08f, .30f, .92f, .70f);
            overlayTitle = Label(card, "", 60, Theme.Ink); Place(overlayTitle.rectTransform, .05f, .72f, .95f, .95f);
            overlayInfo = Label(card, "", 34, Theme.Ink); Place(overlayInfo.rectTransform, .05f, .50f, .95f, .72f);
            overlayNext = Btn(card, Strings.Next, Theme.Success, Color.white, 44, () => StartLevel(Mathf.Min(1000, level + 1))); Place(overlayNext.GetComponent<RectTransform>(), .10f, .05f, .90f, .25f);
            overlayRetry = Btn(card, Strings.Retry, Theme.Drop, Color.white, 44, () => StartLevel(level)); Place(overlayRetry.GetComponent<RectTransform>(), .10f, .05f, .90f, .25f);
            overlayLast = Btn(card, Strings.LastChance, Theme.Amber, Theme.Ink, 34, OnLastChance); Place(overlayLast.GetComponent<RectTransform>(), .10f, .28f, .90f, .48f);
        }

        void ShowOverlay(bool won)
        {
            overlay.SetActive(true);
            overlayTitle.text = won ? Strings.Cleared : Strings.OutOfDrops;
            string info = "";
            if (won) { if (level % 10 == 0) info += Strings.Chest + "\n"; if (level % 25 == 0) info += Strings.Wand25 + "\n"; if (level % 50 == 0) info += Strings.Badge + "\n"; if (level % 100 == 0) info += Strings.Celebrate; }
            overlayInfo.text = info;
            overlayNext.gameObject.SetActive(won && level < 1000); overlayRetry.gameObject.SetActive(!won); overlayLast.gameObject.SetActive(!won);
        }

        void OnLastChance()
        {
            ads.ShowRewarded(Placements.LastChance, ok => { if (ok && session.LastChance()) { overlay.SetActive(false); RefreshGame(); } });
        }

        void Buzz(int ms)
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            if (SaveData.Haptics) Handheld.Vibrate();
#endif
        }
    }
}
