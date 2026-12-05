using System;
using System.Collections.Generic;
using System.Linq;
using Toolbox.Datas;

namespace Toolbox.Utilities
{
    /// <summary>
    /// This class contains multiple mathematical function
    /// </summary>
    public class MathUtilities
    {
        /// <summary>
        /// This method return the list of the prime number, from 1 to max
        /// </summary>
        /// <param name="max">We compute prime until this number</param>
        /// <returns>The list of the prime number from 1 to max</returns>
        public static List<long> Primes(long max)
        {
            List<long> primes = new List<long>();
            for (int i = 2; i <= max; i++)
                if (!primes.Any(p => i % p == 0))
                    primes.Add(i);
            return primes;
        }

        /// <summary>
        /// Give Least Common Multiples of the given numbers
        /// </summary>
        /// <param name="numbers">List of numbers to compute LCM</param>
        /// <returns>The list of LCM of given numbers</returns>
        public static long LCM(List<long> numbers)
        {
            if (numbers.Count == 0)     // If the number list is empty, we can't compute LCM.
            {
                return 0;
            }
            List<(long, long)> factors = new List<(long, long)>();
            for (int i = 0; i < numbers.Count; i++)
            {
                List<(long, long)> factor = Factor(Math.Abs(numbers[i]));
                for (int j = 0; j < factor.Count; j++)
                {
                    if (factors.Exists(x => x.Item1 == factor[j].Item1))
                    {
                        int ind = factors.FindIndex(x => x.Item1 == factor[j].Item1);
                        if (factors[ind].Item2 < factor[j].Item2)
                        {
                            factors[ind] = factor[j];
                        }
                    }
                    else
                    {
                        factors.Add(factor[j]);
                    }
                }

            }
            long ppcm = 1;
            for (int i = 0; i < factors.Count; i++)
            {
                ppcm *= (long)System.Math.Pow(factors[i].Item1, factors[i].Item2); ;
            }
            return ppcm;
        }

        /// <summary>
        /// Give the list of the prime factor of one number
        /// </summary>
        /// <param name="number">the number that we want to facorize</param>
        /// <returns>The list of the prime factor of the given number</returns>
        public static List<(long, long)> Factor(long number)
        {
            List<(long, long)> factor = new List<(long, long)>();
            List<long> primes = Primes(number);
            long actual = number;
            for (int i = 0; i < primes.Count; i++)
            {
                if (actual % primes[i] == 0)
                {
                    int exp = 1;
                    actual = actual / primes[i];
                    while (actual % primes[i] == 0)
                    {
                        exp++;
                        actual = actual / primes[i];
                    }
                    factor.Add((primes[i], exp));
                }
                if (actual <= 1)
                {
                    break;
                }
            }
            return factor;
        }

        public static Coord2D<float> GetMiddle(Coord2D<float> pointA, Coord2D<float> pointB)
        {
            return new Coord2D<float>((pointA.X + pointB.X) / 2, (pointA.Y + pointB.Y) / 2);
        }

        /// <summary>
        /// Convert given number in base 10 to it's representation in base 8
        /// </summary>
        /// <param name="decimalNumber">The number in base 10</param>
        /// <returns>The number in base 8</returns>
        public static long ConvertDecimalToBase8(long decimalNumber)
        {
            long base8Number = 0;
            long placeValue = 1;
            while (decimalNumber > 0)
            {
                long remainder = decimalNumber % 8;
                base8Number += remainder * placeValue;
                decimalNumber /= 8;
                placeValue *= 10;
            }
            return base8Number;
        }
    }
    
}
