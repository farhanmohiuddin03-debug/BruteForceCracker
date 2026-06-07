using System;
using System.Text;

namespace BruteForceCracker
{
    public class BruteForceCombinationGenerator
    {
        private readonly string _charset;
        private readonly int _maxLength;
        private readonly long[] _lengthCounts;
        private readonly long _totalCombinations;

        public BruteForceCombinationGenerator(string charset, int maxLength)
        {
            _charset = charset;
            _maxLength = maxLength;
            _lengthCounts = new long[maxLength + 1];
            long total = 0;
            long power = 1;
            for (int len = 1; len <= maxLength; len++)
            {
                power *= _charset.Length;
                _lengthCounts[len] = power;
                total += power;
            }
            _totalCombinations = total;
        }

        public long TotalCombinations => _totalCombinations;

        // Map a linear index (0-based) to a combination string.
        // Index 0..TotalCombinations-1.
        public string GetCombination(long index)
        {
            if (index < 0 || index >= _totalCombinations)
                throw new ArgumentOutOfRangeException(nameof(index));

            // Find which length this index belongs to
            int length = 1;
            long offset = 0;
            while (length <= _maxLength && index >= _lengthCounts[length])
            {
                index -= _lengthCounts[length];
                length++;
            }

            // Now index is within the block for this length
            // Convert to base-N representation (N = charset length)
            char[] result = new char[length];
            long divisor = (long)Math.Pow(_charset.Length, length - 1);
            for (int pos = 0; pos < length; pos++)
            {
                int charIdx = (int)(index / divisor);
                result[pos] = _charset[charIdx];
                index %= divisor;
                divisor /= _charset.Length;
            }
            return new string(result);
        }
    }
}