using System.Collections.Generic;

namespace PsigenVision.Utilities
{
    public class FastUniqueList<T>
    {
        /*
        Pattern A: A List<T> + HashSet<T> (Fastest Iteration, Moderate Memory)

        If iteration speed is your #1 priority and you don't mind storing references twice, pair them together in a tiny wrapper.
        • How it works: Keep a List<T> for contiguous for-loop iteration and a HashSet<T> strictly as a lookup guard on Add and Remove.
        • Memory impact: For reference types, a List<T> only stores an 8-byte pointer per element—very cheap.
        • Pro-tip for removals: To keep Remove at \(O(1)\) without shifting the whole List<T>, use Swap-Back removal: overwrite the removed element with the last element in the list, then RemoveAt(lastIndex).

         */

        /// <summary>
        /// Stores the unique items in a contiguous list for fast indexed access and iteration.
        /// Kept in sync with the lookup set; removal may reorder elements by swapping with the last item.
        /// </summary>
        private readonly List<T> list = new();

        /// <summary>
        /// Tracks the items currently contained in the collection for constant-time uniqueness checks.
        /// Kept in sync with the backing list and used to determine whether add or remove operations should proceed.
        /// </summary>
        private readonly HashSet<T> set = new();

        /// <summary>
        /// Gets the number of unique items currently stored in the collection.
        /// </summary>
        public int Count => list.Count;

        /// <summary>
        /// Refers to the current instance of the containing type.
        /// </summary>
        public T this[int index] => list[index]; // Enables zero-overhead for-loops

        /// <summary>
        /// Adds the specified item to the collection if it is not already present.
        /// </summary>
        /// <param name="item">The item to add.</param>
        /// <returns>
        /// <see langword="true" /> if the item was added; <see langword="false" /> if the item was already present.
        /// </returns>
        public bool Add(T item)
        {
            if (!set.Add(item)) return false;
            list.Add(item);
            return true;
        }

        /// <summary>
        /// Removes the specified item from the collection if it is present.
        /// </summary>
        /// <param name="item">The item to remove.</param>
        /// <returns>
        /// <see langword="true" /> if the item was removed; <see langword="false" /> if the item was not found.
        /// </returns>
        public bool Remove(T item)
        {
            if (!set.Remove(item)) return false;
            int index = list.IndexOf(item);
            int lastIndex = list.Count - 1;
            list[index] = list[lastIndex];
            list.RemoveAt(lastIndex);
            return true;
        }
    }
}