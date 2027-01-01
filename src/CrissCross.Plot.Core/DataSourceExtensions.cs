// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
using System.Runtime.CompilerServices;
using CrissCross.Compat;
using CrissCross.Plot.Collections;

namespace CrissCross.Plot;

/// <summary>Adds searching and index ranges to plot data.</summary>
public static class DataSourceExtensions
{
    /// <summary>Extension members for <c>IDataSource</c>.</summary>
    /// <param name="dataSource">The data source to evaluate.</param>
    extension(IDataSource dataSource)
    {
        /// <summary>Creates a new <see cref="IndexRange"/></summary>
        /// <returns>an IndexRange representing a the minimum and maximum indexes to render.</returns>
        [MethodImpl(NumericConversion.ImplOptions)]
        public IndexRange GetRenderIndexRange()
        {
            if (dataSource is null || dataSource.Length == 0)
            {
                return IndexRange.None;
            }

            var min = Math.Min(dataSource.Length - 1, dataSource.MinRenderIndex);
            var max = Math.Min(dataSource.Length - 1, dataSource.MaxRenderIndex);
            return min > max || min < 0 || max < 0 ? IndexRange.None : new IndexRange(min, max);
        }

        /// <summary>Calculates the number of indexes that can be rendered from the data source.</summary>
        /// <returns>The number of indexes.</returns>
        [MethodImpl(NumericConversion.ImplOptions)]
        public int GetRenderIndexCount() =>
            Math.Max(0, Math.Min(dataSource.Length - 1, dataSource.MaxRenderIndex) - Math.Max(0, dataSource.MinRenderIndex) + 1);
    }

    /// <summary>Extension members for <c>IEnumerable&lt;T&gt;</c>.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="values">The collection to evaluate.</param>
    extension<T>(IEnumerable<T> values)
    {
        /// <summary>Check if a collection is in ascending order.</summary>
        /// <param name="comparer">The comparer to use. If not specified, uses Comparer{T}.Default (which is preferred)</param>
        /// <returns>True if the collection is ascending (and can therefore be used with BinarySearch and GetClosest). Otherwise false.</returns>
        /// <exception cref="ArgumentNullException">Thrown when <c>values?.GetEnumerator()</c> is <see langword="null"/>.</exception>
        public bool IsAscending(IComparer<T>? comparer)
        {
            // A span is read without an enumerator, which would be an object.
            if (values is IReadOnlyList<T> list && ListSpans.TryGetSpan(list, out var span))
            {
                return IsSpanAscending(span, comparer ?? GenericComparer<T>.Default);
            }

            using var enu = values?.GetEnumerator() ?? throw new ArgumentNullException(nameof(values));
            if (!enu.MoveNext())
            {
                return false;
            }

            comparer ??= GenericComparer<T>.Default;
            var prev = enu.Current;
            while (enu.MoveNext())
            {
                if (comparer.Compare(enu.Current, prev) < 0) // current >= prev = OK, current < prev Not OK
                {
                    return false;
                }

                prev = enu.Current;
            }

            return true;
        }
    }

    /// <summary>Extension members for <c>IReadOnlyList&lt;T&gt;</c>.</summary>
    /// <typeparam name="T">The element type.</typeparam>
    /// <param name="sortedList">The sorted list to search.</param>
    extension<T>(IReadOnlyList<T> sortedList)
    {
        /// <summary>Searches a range of elements in a sorted <see cref="IReadOnlyList{T}"/> for a value using a binary search algorithm.</summary>
        /// <param name="index">The starting index of the range to search.</param>
        /// <param name="length">The number of elements in the range to search.</param>
        /// <param name="value">The value to locate.</param>
        /// <returns>
        /// The zero-based index of the value in the list, if found;
        /// otherwise, a negative number that is the bitwise complement of the index
        /// of the next element that is larger than <paramref name="value"/>, or, if
        /// there is no larger element, the bitwise complement of <paramref name="index"/> + <paramref name="length"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if <c>sortedList</c> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="index"/> or <paramref name="length"/> are invalid for the list.</exception>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public int BinarySearch(int index, int length, T value) =>
            sortedList.BinarySearch(index, length, value, null);

        /// <summary>Searches a range of elements in a sorted <see cref="IReadOnlyList{T}"/> for a value using a binary search algorithm.</summary>
        /// <param name="index">The starting index of the range to search.</param>
        /// <param name="length">The number of elements in the range to search.</param>
        /// <param name="value">The value to locate.</param>
        /// <param name="comparer">
        /// The comparer implementation to use when comparing elements, or <see langword="null"/> to use the default comparer.
        /// </param>
        /// <returns>
        /// The zero-based index of the value in the list, if found;
        /// otherwise, a negative number that is the bitwise complement of the index
        /// of the next element that is larger than <paramref name="value"/>, or, if
        /// there is no larger element, the bitwise complement of <paramref name="index"/> + <paramref name="length"/>.
        /// </returns>
        /// <exception cref="ArgumentNullException">Thrown if <c>sortedList</c> is null.</exception>
        /// <exception cref="ArgumentOutOfRangeException">Thrown if <paramref name="index"/> or <paramref name="length"/> are invalid for the list.</exception>
        public int BinarySearch(
            int index,
            int length,
            T value,
            IComparer<T>? comparer)
        {
            ArgumentExceptionHelper.ThrowIfNull(sortedList);

            if (index < 0 || length < 0 || index + length > sortedList.Count)
            {
                throw new ArgumentOutOfRangeException();
            }

            comparer ??= Comparer<T>.Default;
            var low = index;
            var high = index + length - 1;

            while (low <= high)
            {
                var mid = low + ((high - low) >> 1);
                var cmp = comparer.Compare(sortedList[mid], value);
                if (cmp == 0)
                {
                    return mid;
                }

                if (cmp < 0)
                {
                    low = mid + 1;
                }
                else
                {
                    high = mid - 1;
                }
            }

            // Same semantics as Array.BinarySearch
            return ~low;
        }
    }

    /// <inheritdoc cref="Array.BinarySearch{T}(T[], int, int, T, IComparer{T})"/>
    /// <typeparam name="T">The type of values in the list.</typeparam>
    /// <typeparam name="TList">The type of the list.</typeparam>
    /// <param name="sortedList">The list to search.</param>
    extension<T, TList>(TList sortedList)
        where TList : IEnumerable<T>
    {
        /// <inheritdoc cref="Array.BinarySearch{T}(T[], int, int, T, IComparer{T})"/>
        [MethodImpl(NumericConversion.ImplOptions)]
        public int BinarySearch(int index, int length, T value, IComparer<T>? comparer)
        {
            ArgumentExceptionHelper.ThrowIfNull(sortedList);
            comparer ??= BinarySearchComparer.GetComparer<T>();

            return sortedList switch
            {
                List<T> listT => listT.BinarySearch(index, length, value, comparer),
                T[] arrayT => Array.BinarySearch(arrayT, index, length, value, comparer),
                CircularBuffer<T> circularBufferT => circularBufferT.BinarySearch(index, length, value, comparer),
                IReadOnlyList<T> readOnlyListT => readOnlyListT.BinarySearch(index, length, value, comparer),
                _ => throw new NotSupportedException($"unsupported {nameof(IList<>)}: {sortedList.GetType().Name}")
            };
        }
    }

    /// <summary>Finds the closest item of a sorted list.</summary>
    /// <typeparam name="TValue">The type of values in the collection.</typeparam>
    /// <typeparam name="TList">A type that implements IList or IReadOnlyList; List and arrays are preferred.</typeparam>
    /// <param name="sortedList">The collection to search. It must be in ascending order.</param>
    extension<TValue, TList>(TList sortedList)
        where TList : IEnumerable<TValue>
    {
        /// <summary>Gets the index of a value in a sorted list, or of the next larger item when the value is missing.</summary>
        /// <param name="value">The value to search for in the collection.</param>
        /// <param name="indexRange">The range of indexes to search.</param>
        /// <param name="comparer">The comparer, or <see langword="null"/> for the default one.</param>
        /// <returns>The index, which is the last one in the range when every item is smaller.</returns>
        public int GetClosestIndex(TValue value, IndexRange indexRange, IComparer<TValue>? comparer)
        {
            var index = DataSourceExtensions.BinarySearch(sortedList, indexRange.Min, indexRange.Length, value, comparer);

            // A missing value gives the bitwise complement of the position it would be inserted at.
            if (index < 0)
            {
                index = ~index;
            }

            return index > indexRange.Max ? indexRange.Max : index;
        }
    }

    /// <summary>Checks that items are in ascending order.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items.</param>
    /// <param name="comparer">The comparer.</param>
    /// <returns>Whether no item is less than the one before it. No items are not in order.</returns>
    internal static bool IsSpanAscending<T>(ReadOnlySpan<T> items, IComparer<T> comparer)
    {
        for (var index = 1; index < items.Length; index++)
        {
            if (comparer.Compare(items[index], items[index - 1]) < 0)
            {
                return false;
            }
        }

        return !items.IsEmpty;
    }
}
