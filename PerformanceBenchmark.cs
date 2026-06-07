using System;
using System.Windows.Forms;

namespace BruteForceCracker
{
    public static class PerformanceBenchmark
    {
        public static void RunAndLog(string targetHash, string charset, int maxLength, int maxThreads, Action<string> log)
        {
            // Single‑thread test
            log("Starting single‑thread brute force...");
            var seq = new SequentialBruteForce(targetHash, charset, maxLength);
            var (seqFound, seqPwd, seqTime) = seq.Run();
            if (!seqFound) log("Single‑thread: password NOT found (should not happen)");
            else log($"Single‑thread: found '{seqPwd}' in {seqTime.TotalMilliseconds:F2} ms");

            // Multi‑thread test
            log("Starting multi‑thread brute force...");
            bool mtFound = false;
            string mtPwd = "";
            TimeSpan mtTime = TimeSpan.Zero;
            using (var mre = new System.Threading.ManualResetEventSlim(false))
            {
                var parallel = new ParallelBruteForce(targetHash, charset, maxLength, maxThreads);
                parallel.PasswordFound += (pwd, elapsed) =>
                {
                    mtFound = true;
                    mtPwd = pwd;
                    mtTime = elapsed;
                    mre.Set();
                };
                parallel.AttackCompleted += _ => mre.Set();
                parallel.Start();
                mre.Wait();
                parallel.Stop();
            }

            if (!mtFound) log("Multi‑thread: password NOT found");
            else log($"Multi‑thread: found '{mtPwd}' in {mtTime.TotalMilliseconds:F2} ms");

            double speedup = mtTime.TotalMilliseconds > 0 ? seqTime.TotalMilliseconds / mtTime.TotalMilliseconds : 0;
            log($"Performance gain: {speedup:F2}x faster using {maxThreads} threads");
        }
    }
}