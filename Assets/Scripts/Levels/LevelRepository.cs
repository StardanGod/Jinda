using System;
using System.Collections.Generic;
using UnityEngine;
using ArrowPlus.Core;

namespace ArrowPlus.Levels
{
    [Serializable] class ArrowDto { public int id; public int[] cells; public string dir; public int colour; }
    [Serializable] class LevelDto { public int level; public int grid; public List<ArrowDto> arrows; }
    [Serializable] class LevelFile { public int version; public List<LevelDto> levels; }

    public static class LevelRepository
    {
        public const int ExpectedLevels = 1000;
        static LevelFile file;

        static void Load()
        {
            if (file != null) return;
            var ta = Resources.Load<TextAsset>("levels_boards");
            if (ta == null) throw new Exception("levels_boards.json missing from Assets/Resources");
            file = JsonUtility.FromJson<LevelFile>(ta.text);
            if (file.levels.Count != ExpectedLevels) throw new Exception("Expected 1000 levels, found " + file.levels.Count);
        }

        static string[] tiers;
        /// <summary>Tier name (Easy..Extreme) from levels_specs.csv, column 2.</summary>
        public static string Tier(int level)
        {
            if (tiers == null)
            {
                var ta = Resources.Load<TextAsset>("levels_specs");
                var lines = ta.text.Split('\n');
                tiers = new string[ExpectedLevels + 1];
                for (int i = 1; i < lines.Length && i <= ExpectedLevels; i++) tiers[i] = lines[i].Split(',')[1];
            }
            return tiers[level];
        }

        public static int Count { get { Load(); return file.levels.Count; } }

        /// <summary>Builds a fresh board for level 1..1000 (new objects each call).</summary>
        public static Board Create(int level)
        {
            Load();
            var dto = file.levels[level - 1];
            var list = new List<Arrow>();
            foreach (var a in dto.arrows)
            {
                int n = a.cells.Length / 2;
                var arrow = new Arrow { Id = a.id, Rows = new int[n], Cols = new int[n], Colour = a.colour,
                                        Dir = (Dir)Enum.Parse(typeof(Dir), a.dir) };
                for (int i = 0; i < n; i++) { arrow.Rows[i] = a.cells[2 * i]; arrow.Cols[i] = a.cells[2 * i + 1]; }
                list.Add(arrow);
            }
            return new Board(dto.grid, list);
        }
    }
}
