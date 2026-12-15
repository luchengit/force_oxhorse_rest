using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace ForceRest
{
    /// <summary>
    /// 解锁题目生成器。全部为"高等代数"风格随机题，普通计算器无法直接算出：
    /// 1. 大数幂的末 N 位（模幂，计算器精度不够，需纸笔反复平方法）
    /// 2. 3×3 矩阵特征值（需手算行列式并因式分解特征多项式）
    /// 3. 同余方程组（中国剩余定理，计算器没有这个功能）
    /// </summary>
    public static class MathChallenge
    {
        private static readonly Random Rng = new();

        private static readonly int[] TwoDigitPrimes =
        {
            11, 13, 17, 19, 23, 29, 31, 37, 41, 43, 47,
            53, 59, 61, 67, 71, 73, 79, 83, 89, 97
        };

        // level: 0=普通 1=困难 2=地狱
        public static (string Question, long Answer) Generate(int level)
        {
            return Rng.Next(3) switch
            {
                0 => PowerLastDigits(level),
                1 => EigenvalueProblem(level),
                _ => CrtProblem(level)
            };
        }

        public static string LevelName(int level) => level switch
        {
            0 => "普通",
            2 => "地狱",
            _ => "困难"
        };

        // ============ 题型一：大数幂的末 N 位 ============
        private static (string, long) PowerLastDigits(int level)
        {
            long baseNum;
            long exp;
            int digits;

            if (level == 0)
            {
                baseNum = Rng.Next(2, 10);
                exp = Rng.Next(100, 1000);
                digits = 4;
            }
            else if (level == 1)
            {
                baseNum = Rng.Next(11, 100);
                exp = Rng.Next(1000, 10000);
                digits = 6;
            }
            else
            {
                baseNum = Rng.Next(11, 1000);
                exp = Rng.Next(10000, 100000);
                digits = 8;
            }
            if (baseNum % 10 == 0) baseNum++;

            long mod = (long)Math.Pow(10, digits);
            long answer = (long)BigInteger.ModPow(baseNum, exp, mod);

            string q = $"求 {baseNum}^{exp} 的末 {digits} 位数字\n" +
                       $"（普通计算器算不出，可用模运算反复平方法；直接输入末 {digits} 位，" +
                       $"不足 {digits} 位有多少写多少）";
            return (q, answer);
        }

        // ============ 题型二：3×3 矩阵特征值 ============
        // 用友矩阵（companion matrix）构造：其特征多项式恰为 (x-r1)(x-r2)(x-r3)，
        // 特征值为精确整数，便于判卷；求解者需手算三阶行列式并因式分解。
        private static (string, long) EigenvalueProblem(int level)
        {
            int lo = level == 0 ? 1 : level == 1 ? 10 : 100;
            int hi = level == 0 ? 9 : level == 1 ? 99 : 999;

            var rs = new HashSet<int>();
            while (rs.Count < 3) rs.Add(Rng.Next(lo, hi + 1));
            var sorted = rs.OrderBy(x => x).ToList();
            long r1 = sorted[0], r2 = sorted[1], r3 = sorted[2];

            long s1 = r1 + r2 + r3;
            long s2 = r1 * r2 + r1 * r3 + r2 * r3;
            long s3 = r1 * r2 * r3;

            string q = "已知矩阵\n" +
                       $"A = [  0    0   {s3} ]\n" +
                       $"    [  1    0  {-s2} ]\n" +
                       $"    [  0    1   {s1} ]\n" +
                       "求 A 的最大特征值\n" +
                       "（提示：手算 det(A - λE) 得特征多项式，再因式分解）";
            return (q, r3);
        }

        // ============ 题型三：同余方程组（中国剩余定理） ============
        private static (string, long) CrtProblem(int level)
        {
            int count = level == 0 ? 2 : level == 1 ? 3 : 4;
            var primes = TwoDigitPrimes.OrderBy(_ => Rng.Next()).Take(count).ToList();

            long m = 1;
            var parts = new List<string>();
            var remainders = new List<long>();
            foreach (var p in primes)
            {
                long r = Rng.Next(0, p);
                remainders.Add(r);
                parts.Add($"x ≡ {r} (mod {p})");
                m *= p;
            }

            // 逐项合并同余方程，得到最小非负整数解
            long x = remainders[0], curM = primes[0];
            for (int i = 1; i < count; i++)
            {
                long p = primes[i], r = remainders[i];
                long t = 0;
                while ((x + curM * t - r) % p != 0) t++;
                x += curM * t;
                curM *= p;
            }
            long answer = x == 0 ? m : x; // 要求最小"正"整数解

            string q = "求最小正整数 x，同时满足：\n" +
                       string.Join("\n", parts) + "\n" +
                       "（提示：中国剩余定理 CRT）";
            return (q, answer);
        }
    }
}
