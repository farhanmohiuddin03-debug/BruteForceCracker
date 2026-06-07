using System;
using System.Diagnostics;

namespace BruteForceCracker
{
    public class SequentialBruteForce
    {
        private readonly string _targetHash;
        private readonly BruteForceCombinationGenerator _generator;

        public SequentialBruteForce(string targetHash, string charset, int maxLength)
        {
            _targetHash = targetHash;
            _generator = new BruteForceCombinationGenerator(charset, maxLength);
        }

        public (bool found, string password, TimeSpan elapsed) Run()
        {
            long total = _generator.TotalCombinations;
            Stopwatch sw = Stopwatch.StartNew();

            for (long idx = 0; idx < total; idx++)
            {
                string candidate = _generator.GetCombination(idx);
                if (PasswordHasher.Verify(candidate, _targetHash))
                {
                    sw.Stop();
                    return (true, candidate, sw.Elapsed);
                }
            }

            sw.Stop();
            return (false, string.Empty, sw.Elapsed);
        }
    }
}