// Arrow Plus core rules. Pure C#: no UnityEngine, so it ports to iOS and can be unit tested.
using System;
using System.Collections.Generic;

namespace ArrowPlus.Core
{
    public enum Dir { U, D, L, R }
    public enum TapResult { Ignored, Cleared, Blocked }

    public sealed class Arrow
    {
        public int Id;
        public int[] Rows, Cols;   // path cells; the head is the last cell
        public Dir Dir;
        public int Colour;
        public bool Removed;
        public int HeadRow => Rows[Rows.Length - 1];
        public int HeadCol => Cols[Cols.Length - 1];
    }

    public sealed class Board
    {
        public readonly int Size;
        public readonly List<Arrow> Arrows;
        readonly int[,] occ;       // arrow id at cell, or -1

        public Board(int size, List<Arrow> arrows)
        {
            Size = size; Arrows = arrows;
            occ = new int[size, size];
            for (int r = 0; r < size; r++) for (int c = 0; c < size; c++) occ[r, c] = -1;
            foreach (var a in arrows) for (int i = 0; i < a.Rows.Length; i++) occ[a.Rows[i], a.Cols[i]] = a.Id;
        }

        public static void Step(Dir d, out int dr, out int dc)
        {
            dr = d == Dir.U ? -1 : d == Dir.D ? 1 : 0;
            dc = d == Dir.L ? -1 : d == Dir.R ? 1 : 0;
        }

        /// <summary>Id of the first alive arrow in this arrow's exit lane, or -1 if the lane is clear.</summary>
        public int Blocker(Arrow a)
        {
            Step(a.Dir, out int dr, out int dc);
            int r = a.HeadRow + dr, c = a.HeadCol + dc;
            while (r >= 0 && r < Size && c >= 0 && c < Size)
            {
                int id = occ[r, c];
                if (id >= 0 && id != a.Id) return id;
                r += dr; c += dc;
            }
            return -1;
        }

        public bool IsFree(Arrow a) => !a.Removed && Blocker(a) < 0;
        public int AliveCount { get { int n = 0; foreach (var a in Arrows) if (!a.Removed) n++; return n; } }
        public bool Won => AliveCount == 0;

        public void Remove(Arrow a)
        {
            a.Removed = true;
            for (int i = 0; i < a.Rows.Length; i++) occ[a.Rows[i], a.Cols[i]] = -1;
        }

        public void Restore(Arrow a)
        {
            a.Removed = false;
            for (int i = 0; i < a.Rows.Length; i++) occ[a.Rows[i], a.Cols[i]] = a.Id;
        }

        /// <summary>A currently safe arrow, preferring the one that unblocks the most others.</summary>
        public Arrow FindSafe()
        {
            Arrow best = null; int bestScore = -1;
            foreach (var a in Arrows)
            {
                if (!IsFree(a)) continue;
                int score = 0;
                foreach (var o in Arrows) if (!o.Removed && o != a && Blocker(o) == a.Id) score++;
                if (score > bestScore) { best = a; bestScore = score; }
            }
            return best;
        }
    }

    /// <summary>One play of one level: lives, undo, hint, wand. No timer.</summary>
    public sealed class Session
    {
        public const int StartLives = 5;
        public readonly Board Board;
        public int Lives { get; private set; } = StartLives;
        public bool Won => Board.Won;
        public bool Failed => Lives <= 0 && !Board.Won;
        public bool Over => Won || Failed;
        readonly Stack<Arrow> history = new Stack<Arrow>();

        public Session(Board board) { Board = board; }

        public TapResult Tap(int arrowId, out int blockerId)
        {
            blockerId = -1;
            if (Over || arrowId < 0 || arrowId >= Board.Arrows.Count) return TapResult.Ignored;
            var a = Board.Arrows[arrowId];
            if (a.Removed) return TapResult.Ignored;
            blockerId = Board.Blocker(a);
            if (blockerId < 0) { Board.Remove(a); history.Push(a); return TapResult.Cleared; }
            Lives--;
            return TapResult.Blocked;
        }

        public bool CanUndo => history.Count > 0 && !Won;
        /// <summary>Undo gives the arrow back; it does not give a life back. Caller gates it behind a rewarded ad.</summary>
        public bool Undo() { if (!CanUndo) return false; Board.Restore(history.Pop()); return true; }

        public Arrow Hint() => Over ? null : Board.FindSafe();

        /// <summary>Magic Wand: removes one safe arrow for free (not undoable).</summary>
        public Arrow Wand()
        {
            if (Over) return null;
            var a = Board.FindSafe();
            if (a != null) Board.Remove(a);
            return a;
        }

        /// <summary>Last chance (after a rewarded ad): +2 lives, only when failed.</summary>
        public bool LastChance() { if (!Failed) return false; Lives += 2; return true; }
    }
}
