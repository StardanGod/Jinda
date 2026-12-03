using System;

namespace ArrowPlus.Ads
{
    /// <summary>Rewarded ads only, always started by the player. Swap MockAdService for a real SDK
    /// (needs Shubham's ad account / app ids, not yet provided). No interstitials, no forced ads.</summary>
    public interface IAdService
    {
        /// <summary>Plays an unskippable rewarded ad; callback true only if fully watched.</summary>
        void ShowRewarded(string placement, Action<bool> onDone);
    }

    public sealed class MockAdService : IAdService
    {
        // Development stand-in: grants the reward immediately so the flows can be tested.
        public void ShowRewarded(string placement, Action<bool> onDone) => onDone(true);
    }

    public static class Placements { public const string LastChance = "last_chance", Undo = "undo", Hint = "hint", Wand = "wand"; }
}
