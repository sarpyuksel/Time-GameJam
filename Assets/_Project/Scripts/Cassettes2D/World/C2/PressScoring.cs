using System.Collections.Generic;
using UnityEngine;

namespace Jam.Cassettes2D
{
    /// <summary>Bir teslimin puan dökümü (B-06).</summary>
    public readonly struct PressResult
    {
        public PressResult(int matched, bool perfect, bool clean, bool late, int mult, int layerPoints, int bonus, int penalty)
        {
            Matched = matched;
            Perfect = perfect;
            Clean = clean;
            Late = late;
            Mult = mult;
            LayerPoints = layerPoints;
            Bonus = bonus;
            Penalty = penalty;
        }

        public int Matched { get; }
        public bool Perfect { get; }
        public bool Clean { get; }
        public bool Late { get; }
        public int Mult { get; }
        public int LayerPoints { get; }
        public int Bonus { get; }
        public int Penalty { get; }
        public int Total => Late ? 0 : Mathf.Max(0, LayerPoints + Bonus - Penalty);
    }

    /// <summary>
    /// Paint Press puanlaması (B-06), zorlaştırılmış: hata cezası 40 → 60, hız bonusu kalan süreye göre,
    /// süre biterse sipariş 0 puan ve seri bozulur.
    /// </summary>
    public static class PressScoring
    {
        public const int LayerPoints = 100;
        public const int PerfectBonus = 250;
        public const int CleanBonus = 120;
        public const int MaxSpeedBonus = 150;
        public const int MistakePenalty = 60;
        public const int MaxMultiplier = 4;

        public static PressResult Settle(PressOrder order, IReadOnlyList<PressLayer> committed, int mistakes,
            float timeLeft, float timeLimit, bool late, ref int streak)
        {
            int n = order.Layers.Length;
            int matched = 0;
            for (int i = 0; i < committed.Count && i < n; i++)
            {
                if (!committed[i].Matches(order.Layers[i])) break;
                matched++;
            }

            bool perfect = matched == n && !late;
            bool clean = perfect && mistakes == 0;
            streak = clean ? streak + 1 : 0;
            int mult = streak >= 2 ? Mathf.Min(streak, MaxMultiplier) : 1;
            int speed = clean && timeLimit > 0f ? Mathf.RoundToInt(MaxSpeedBonus * Mathf.Clamp01(timeLeft / timeLimit)) : 0;
            int bonus = Mathf.RoundToInt(((perfect ? PerfectBonus : 0) + (clean ? CleanBonus + speed : 0)) * mult);
            return new PressResult(matched, perfect, clean, late, mult, matched * LayerPoints, bonus, mistakes * MistakePenalty);
        }

        /// <summary>Tur yıldızı: 0 = geçemedi, 1 = geçti, 2 = hepsi doğru, 3 = hepsi hatasız.</summary>
        public static int Stars(bool passed, bool allPerfect, bool allClean) =>
            !passed ? 0 : allClean ? 3 : allPerfect ? 2 : 1;
    }
}
