using System;

namespace ForceRest
{
    public static class MathChallenge
    {
        private static readonly Random Rng = new();

        public static (string Question, long Answer) Generate(int level)
        {
            switch (level)
            {
                case 0: // 普通：4位 × 4位
                {
                    long a = Rng.Next(1000, 10000);
                    long b = Rng.Next(1000, 10000);
                    return ($"{a} × {b}", a * b);
                }
                case 2: // 地狱：6位 × 6位 × 4位
                {
                    long a = Rng.Next(100000, 1000000);
                    long b = Rng.Next(100000, 1000000);
                    long c = Rng.Next(1000, 10000);
                    return ($"{a} × {b} × {c}", a * b * c);
                }
                default: // 困难：6位 × 6位
                {
                    long a = Rng.Next(100000, 1000000);
                    long b = Rng.Next(100000, 1000000);
                    return ($"{a} × {b}", a * b);
                }
            }
        }

        public static string LevelName(int level) => level switch
        {
            0 => "普通",
            2 => "地狱",
            _ => "困难"
        };
    }
}
