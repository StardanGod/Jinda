using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using ArrowPlus.Core;

namespace ArrowPlus.UI
{
    /// <summary>Draws the board (flat 2D) and turns taps into arrow ids. Tap area is wider than the drawn arrow.</summary>
    public sealed class BoardGraphic : MaskableGraphic, IPointerClickHandler
    {
        public Board Board;
        public System.Action<int> OnArrowTapped;
        public int HighlightId = -1;          // hint
        public int FlashId = -1; public float FlashT;  // blocked flash
        readonly Dictionary<int, float> sliding = new Dictionary<int, float>(); // arrow id -> progress 0..1
        public override bool raycastTarget { get => true; set { } }

        static readonly Color[] Palette = {
            Theme.Ink, Theme.Teal, Theme.Coral, Theme.Purple, Theme.Amber };

        public void SlideOut(Arrow a) { sliding[a.Id] = 0f; }

        void Update()
        {
            if (Board == null) return;
            bool dirty = false;
            if (sliding.Count > 0)
            {
                var done = new List<int>();
                foreach (var k in new List<int>(sliding.Keys)) { sliding[k] += Time.unscaledDeltaTime * 2.6f; if (sliding[k] >= 1f) done.Add(k); }
                foreach (var k in done) sliding.Remove(k);
                dirty = true;
            }
            if (FlashT > 0) { FlashT -= Time.unscaledDeltaTime; dirty = true; if (FlashT <= 0) FlashId = -1; }
            if (dirty || HighlightId >= 0) SetVerticesDirty();
        }

        protected override void OnPopulateMesh(VertexHelper vh)
        {
            vh.Clear();
            if (Board == null) return;
            var rect = GetPixelAdjustedRect();
            float s = Mathf.Min(rect.width, rect.height); float cell = s / Board.Size;
            Vector2 origin = new Vector2(rect.center.x - s / 2f, rect.center.y + s / 2f);
            Vector2 C(float r, float c) => new Vector2(origin.x + (c + .5f) * cell, origin.y - (r + .5f) * cell);

            foreach (var a in Board.Arrows)
            {
                float prog = 0f; bool anim = sliding.TryGetValue(a.Id, out prog);
                if (a.Removed && !anim) continue;
                Board.Step(a.Dir, out int dr, out int dc);
                float shift = anim ? prog * (Board.Size + a.Rows.Length + 1) : 0f;
                if (!a.Removed) shift = 0f;
                float shake = (a.Id == FlashId && FlashT > 0) ? Mathf.Sin(FlashT * 60f) * cell * .12f : 0f;
                Color col = Palette[a.Colour % Palette.Length];
                if (a.Id == HighlightId) col = Theme.Hint;
                if (a.Id == FlashId && FlashT > 0) col = Theme.Coral;
                if (anim) col.a = 1f - prog * .6f;
                float th = cell * Theme.LineWidth;
                for (int i = 0; i < a.Rows.Length; i++)
                {
                    Vector2 p = C(a.Rows[i] + dr * shift, a.Cols[i] + dc * shift) + new Vector2(shake, 0);
                    Quad(vh, p, th, th, col);
                    if (i > 0)
                    {
                        Vector2 q = C(a.Rows[i - 1] + dr * shift, a.Cols[i - 1] + dc * shift) + new Vector2(shake, 0);
                        Seg(vh, q, p, th, col);
                    }
                }
                // arrowhead: triangle on the last cell pointing in a.Dir
                Vector2 h = C(a.HeadRow + dr * shift, a.HeadCol + dc * shift) + new Vector2(shake, 0);
                Vector2 f = new Vector2(dc, -dr); Vector2 n = new Vector2(-f.y, f.x);
                float hs = cell * Theme.HeadSize * .5f;
                Tri(vh, h + f * hs, h - f * hs * .6f + n * hs, h - f * hs * .6f - n * hs, col);
            }
        }

        static void Quad(VertexHelper vh, Vector2 c, float w, float h, Color col)
        {
            int i = vh.currentVertCount;
            vh.AddVert(c + new Vector2(-w / 2, -h / 2), col, Vector2.zero); vh.AddVert(c + new Vector2(-w / 2, h / 2), col, Vector2.zero);
            vh.AddVert(c + new Vector2(w / 2, h / 2), col, Vector2.zero); vh.AddVert(c + new Vector2(w / 2, -h / 2), col, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2); vh.AddTriangle(i, i + 2, i + 3);
        }
        static void Seg(VertexHelper vh, Vector2 a, Vector2 b, float th, Color col)
        {
            Vector2 d = (b - a).normalized, n = new Vector2(-d.y, d.x) * th / 2; int i = vh.currentVertCount;
            vh.AddVert(a - n, col, Vector2.zero); vh.AddVert(a + n, col, Vector2.zero); vh.AddVert(b + n, col, Vector2.zero); vh.AddVert(b - n, col, Vector2.zero);
            vh.AddTriangle(i, i + 1, i + 2); vh.AddTriangle(i, i + 2, i + 3);
        }
        static void Tri(VertexHelper vh, Vector2 a, Vector2 b, Vector2 c, Color col)
        {
            int i = vh.currentVertCount; vh.AddVert(a, col, Vector2.zero); vh.AddVert(b, col, Vector2.zero); vh.AddVert(c, col, Vector2.zero); vh.AddTriangle(i, i + 1, i + 2);
        }

        public void OnPointerClick(PointerEventData e)
        {
            if (Board == null) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, e.position, e.pressEventCamera, out Vector2 lp);
            var rect = GetPixelAdjustedRect();
            float s = Mathf.Min(rect.width, rect.height); float cell = s / Board.Size;
            float col = (lp.x - (rect.center.x - s / 2f)) / cell - .5f, row = ((rect.center.y + s / 2f) - lp.y) / cell - .5f;
            int best = -1; float bd = .8f; // wider than the drawn arrow: easier to hit small arrows
            foreach (var a in Board.Arrows)
            {
                if (a.Removed) continue;
                for (int i = 0; i < a.Rows.Length; i++)
                {
                    float d = Mathf.Sqrt((a.Rows[i] - row) * (a.Rows[i] - row) + (a.Cols[i] - col) * (a.Cols[i] - col));
                    if (d < bd) { bd = d; best = a.Id; }
                }
            }
            if (best >= 0) OnArrowTapped?.Invoke(best);
        }
    }
}
