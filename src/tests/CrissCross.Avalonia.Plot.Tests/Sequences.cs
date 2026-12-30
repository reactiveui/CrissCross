// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if PLOT_AVALONIA
namespace CrissCross.Avalonia.Plot.Tests;
#else
namespace CrissCross.WPF.Plot.Tests;
#endif

/// <summary>Provides the few list operations the property tests need.</summary>
internal static class Sequences
{
    /// <summary>Makes an array by converting each item.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <typeparam name="TResult">The result type.</typeparam>
    /// <param name="items">The items.</param>
    /// <param name="convert">The conversion, given each item and its position.</param>
    /// <returns>The converted items.</returns>
    internal static TResult[] Map<T, TResult>(IReadOnlyList<T> items, Func<T, int, TResult> convert)
    {
        var result = new TResult[items.Count];
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = convert(items[i], i);
        }

        return result;
    }

    /// <summary>Checks two lists hold equal items in the same order. NaN equals NaN.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="first">The first list.</param>
    /// <param name="second">The second list.</param>
    /// <returns>Whether they are the same.</returns>
    internal static bool Same<T>(IReadOnlyList<T> first, IReadOnlyList<T> second)
    {
        if (first.Count != second.Count)
        {
            return false;
        }

        for (var i = 0; i < first.Count; i++)
        {
            if (!EqualityComparer<T>.Default.Equals(first[i], second[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Checks every item passes.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items.</param>
    /// <param name="test">The check.</param>
    /// <returns>Whether all pass.</returns>
    internal static bool All<T>(IReadOnlyList<T> items, Predicate<T> test)
    {
        for (var i = 0; i < items.Count; i++)
        {
            if (!test(items[i]))
            {
                return false;
            }
        }

        return true;
    }

    /// <summary>Makes positions 0, 1, 2 and so on.</summary>
    /// <param name="count">How many.</param>
    /// <returns>The positions.</returns>
    internal static double[] Positions(int count)
    {
        var result = new double[count];
        for (var i = 0; i < result.Length; i++)
        {
            result[i] = i;
        }

        return result;
    }

    /// <summary>Builds a stream that emits the items to every subscriber, then completes.</summary>
    /// <typeparam name="T">The item type.</typeparam>
    /// <param name="items">The items.</param>
    /// <returns>The stream.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static IObservable<T> Stream<T>(T[] items) =>
        Observable.Create<T>(observer =>
        {
            foreach (var item in items)
            {
                observer.OnNext(item);
            }

            observer.OnCompleted();
            return new ActionDisposable(static () => { });
        });
}
