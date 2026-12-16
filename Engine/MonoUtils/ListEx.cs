using System;
using System.Collections.Generic;

namespace MonoEngine.MonoUtils
{
    public static class ListEx
    {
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

        public static void Shuffle<T>(this List<T> list, MonoRandom random)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));
            if (random == null) throw new ArgumentNullException(nameof(random));

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = random.NextInteger(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        public static void Shuffle<T>(this List<T> list)
        {
            if (list == null) throw new ArgumentNullException(nameof(list));

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Random.Shared.Next(i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }
    }
}