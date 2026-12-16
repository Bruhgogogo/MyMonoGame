using System;
using System.Collections.Generic;

namespace MonoEngine.MonoUtils
{
    /// <summary>
    /// Extension utilities for List&lt;T&gt;, providing O(1) swap-remove and shuffle operations.
    /// </summary>
    public static class ListEx
    {
        /// <summary>
        /// Removes the element at the specified index by swapping it with the last element, avoiding O(n) shift.
        /// </summary>
        /// <typeparam name="T">The element type of the list.</typeparam>
        /// <param name="list">The target list.</param>
        /// <param name="index">The zero-based index of the element to remove.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when index is out of range.</exception>
        public static void SwapAndRemove<T>(this List<T> list, int index)
        {
            int lastIndex = list.Count - 1;

            if (index < 0 || index > lastIndex)
            {
                throw new ArgumentOutOfRangeException(nameof(index));
            }

            if (index == lastIndex)
            {
                list.RemoveAt(lastIndex);
                return;
            }

            list[index] = list[lastIndex];
            list.RemoveAt(lastIndex);
        }

        /// <summary>
        /// Shuffles the list in-place using the specified MonoRandom instance for deterministic results.
        /// </summary>
        /// <typeparam name="T">The element type of the list.</typeparam>
        /// <param name="list">The target list.</param>
        /// <param name="random">The seeded random instance used for shuffling.</param>
        /// <exception cref="ArgumentNullException">Thrown when list or random is null.</exception>
        public static void Shuffle<T>(this List<T> list, MonoRandom random)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            if (random == null)
            {
                throw new ArgumentNullException(nameof(random));
            }

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.NextInteger(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        /// <summary>
        /// Shuffles the list in-place using a thread-safe shared random source.
        /// </summary>
        /// <typeparam name="T">The element type of the list.</typeparam>
        /// <param name="list">The target list.</param>
        /// <exception cref="ArgumentNullException">Thrown when list is null.</exception>
        public static void Shuffle<T>(this List<T> list)
        {
            if (list == null)
            {
                throw new ArgumentNullException(nameof(list));
            }

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}