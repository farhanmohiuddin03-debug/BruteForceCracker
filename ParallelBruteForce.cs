using System;
using System.Threading;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Collections.Generic;

namespace BruteForceCracker
{
    public class ParallelBruteForce
    {
        private readonly string _targetHash;
        private readonly BruteForceCombinationGenerator _generator;
        private readonly int _maxThreads;
        private CancellationTokenSource? _cts;
        private Task? _mainTask;
        private readonly object _foundLock = new object();
        private bool _found;
        private long _attempts;
        private Stopwatch? _stopwatch;

        public event Action<string, TimeSpan>? PasswordFound;
        public event Action<long, long, TimeSpan>? ProgressUpdated; // attempts, total, elapsed
        public event Action<TimeSpan>? AttackCompleted;

        public ParallelBruteForce(string targetHash, string charset, int maxLength, int maxThreads)
        {
            _targetHash = targetHash;
            _generator = new BruteForceCombinationGenerator(charset, maxLength);
            _maxThreads = Math.Max(1, maxThreads);
        }

        public bool IsRunning => _mainTask != null && !_mainTask.IsCompleted;

        public void Start()
        {
            if (IsRunning) return;

            _cts = new CancellationTokenSource();
            _found = false;
            _attempts = 0;
            _stopwatch = Stopwatch.StartNew();

            _mainTask = Task.Run(() => RunAttack(_cts.Token));
        }

        public void Stop()
        {
            _cts?.Cancel();
        }

        private void RunAttack(CancellationToken token)
        {
            long total = _generator.TotalCombinations;
            int threadCount = Math.Min(_maxThreads, Environment.ProcessorCount - 1);
            if (threadCount < 1) threadCount = 1;

            // Partition the search space into contiguous ranges
            var partitions = new List<(long start, long end)>();
            long rangeSize = total / threadCount;
            long remainder = total % threadCount;
            long currentStart = 0;
            for (int i = 0; i < threadCount; i++)
            {
                long length = rangeSize + (i < remainder ? 1 : 0);
                partitions.Add((currentStart, currentStart + length));
                currentStart += length;
            }

            var tasks = new Task[threadCount];
            var tokenSource = _cts;

            for (int i = 0; i < threadCount; i++)
            {
                var (start, end) = partitions[i];
                tasks[i] = Task.Run(() => ProcessRange(start, end, token, tokenSource), token);
            }

            Task.WhenAll(tasks).ContinueWith(_ =>
            {
                _stopwatch?.Stop();
                AttackCompleted?.Invoke(_stopwatch?.Elapsed ?? TimeSpan.Zero);
            });
        }

        private void ProcessRange(long start, long end, CancellationToken token, CancellationTokenSource cts)
        {
            for (long idx = start; idx < end && !token.IsCancellationRequested; idx++)
            {
                string candidate = _generator.GetCombination(idx);
                if (PasswordHasher.Verify(candidate, _targetHash))
                {
                    lock (_foundLock)
                    {
                        if (!_found)
                        {
                            _found = true;
                            cts.Cancel(); // stop all other threads immediately
                            _stopwatch?.Stop();
                            PasswordFound?.Invoke(candidate, _stopwatch?.Elapsed ?? TimeSpan.Zero);
                        }
                    }
                    return;
                }

                // Update progress every 1000 attempts (reduce UI overhead)
                long attemptsSoFar = Interlocked.Increment(ref _attempts);
                if (attemptsSoFar % 1000 == 0)
                {
                    ProgressUpdated?.Invoke(attemptsSoFar, _generator.TotalCombinations, _stopwatch?.Elapsed ?? TimeSpan.Zero);
                }
            }
        }
    }
}