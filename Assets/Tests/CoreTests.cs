// Unity Test Framework (EditMode) tests for the core rules.
using NUnit.Framework;
using System.Collections.Generic;
using ArrowPlus.Core;
using ArrowPlus.Levels;

public class CoreTests
{
    static Arrow A(int id, Dir d, params int[] rc)
    {
        int n = rc.Length / 2; var a = new Arrow { Id = id, Dir = d, Rows = new int[n], Cols = new int[n] };
        for (int i = 0; i < n; i++) { a.Rows[i] = rc[2 * i]; a.Cols[i] = rc[2 * i + 1]; }
        return a;
    }
    // arrow 0 at (1,0)-(1,1) heading R is blocked by arrow 1 at (1,3); arrow 1 heads U and is free.
    static Session Make() => new Session(new Board(5, new List<Arrow> { A(0, Dir.R, 1, 0, 1, 1), A(1, Dir.U, 1, 3) }));

    [Test] public void FreeTapClears() { var s = Make(); Assert.AreEqual(TapResult.Cleared, s.Tap(1, out _)); Assert.AreEqual(5, s.Lives); }
    [Test] public void BlockedTapLosesOneLife() { var s = Make(); Assert.AreEqual(TapResult.Blocked, s.Tap(0, out int b)); Assert.AreEqual(1, b); Assert.AreEqual(4, s.Lives); }
    [Test] public void WinWhenEmpty() { var s = Make(); s.Tap(1, out _); s.Tap(0, out _); Assert.IsTrue(s.Won); }
    [Test] public void FailAtZeroLives() { var s = Make(); for (int i = 0; i < 5; i++) s.Tap(0, out _); Assert.IsTrue(s.Failed); Assert.IsTrue(s.LastChance()); Assert.AreEqual(2, s.Lives); }
    [Test] public void HintIsAlwaysSafe() { var s = Make(); Assert.IsTrue(s.Board.IsFree(s.Hint())); }
    [Test] public void UndoRestoresArrowNotLife() { var s = Make(); s.Tap(0, out _); s.Tap(1, out _); Assert.IsTrue(s.Undo()); Assert.IsFalse(s.Board.Arrows[1].Removed); Assert.AreEqual(4, s.Lives); }

    [Test] public void All1000LevelsExistAndAreSolvable()
    {
        Assert.AreEqual(1000, LevelRepository.Count);
        for (int lv = 1; lv <= 1000; lv++)
        {
            var s = new Session(LevelRepository.Create(lv));
            Arrow a; int guard = 0;
            while ((a = s.Hint()) != null && guard++ < 10000) Assert.AreEqual(TapResult.Cleared, s.Tap(a.Id, out _));
            Assert.IsTrue(s.Won, "level " + lv + " not solvable");
            Assert.AreEqual(5, s.Lives);
        }
    }
}
