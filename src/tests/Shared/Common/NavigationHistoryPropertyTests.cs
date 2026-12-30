// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive;
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the journal and the saved breadcrumb paths stay within their limit.</summary>
public sealed class NavigationHistoryPropertyTests
{
    /// <summary>The largest generated limit of the journal.</summary>
    private const int LargestLimit = 6;

    /// <summary>Verifies only the newest paths up to the limit are kept, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Save_KeepsTheNewestPaths()
    {
        const int Largest = 40;
        Gen.Select(Gen.Int[1, Largest], Gen.Int[0, Largest + Largest], Drawn.Of).Sample(static (limit, times) =>
        {
            List<int> saved = [];
            for (var i = 0; i < times; i++)
            {
                NavigationHistory.Save(saved, i, limit);
            }

            var expected = Math.Min(times, limit);
            if (saved.Count != expected)
            {
                return false;
            }

            for (var i = 0; i < expected; i++)
            {
                if (saved[i] != times - expected + i)
                {
                    return false;
                }
            }

            return true;
        });
        await Task.CompletedTask;
    }

    /// <summary>
    /// Verifies a trimmed journal behaves as a list that forgets its oldest entry, over random navigate, back, forward
    /// and clear.
    /// </summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimJournal_FollowsAListThatForgetsTheOldest()
    {
        const int Kinds = 4;
        const int Longest = 60;
        Gen.Select(Gen.Int[1, LargestLimit], Gen.Int[0, (Kinds * LargestLimit) - 1].Array[0, Longest], Drawn.Of)
            .Sample(static (limit, steps) =>
            {
                List<string> journal = [];
                var index = -1;
                var model = new ForgetfulJournal(limit);
                foreach (var step in steps)
                {
                    index = Step(journal, index, model, step % Kinds, step / Kinds, limit);
                    if (index != model.Position
                        || journal.Count != model.Count
                        || NavigationJournal.CanGoBack(journal, index) != model.CanGoBack
                        || NavigationJournal.CanGoForward(journal, index) != model.CanGoForward
                        || (index >= 0 && journal[index] != Id(model.Current)))
                    {
                        return false;
                    }
                }

                return true;
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies trimming never drops the current entry, wherever it is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TrimJournal_KeepsTheCurrentEntry()
    {
        const int Largest = 20;
        Gen.Select(Gen.Int[1, Largest], Gen.Int[0, Largest - 1], Gen.Int[1, LargestLimit], Drawn.Of)
            .Where(static (length, current, _) => current < length)
            .Sample(static (length, current, limit) =>
            {
                List<int> journal = [];
                for (var i = 0; i < length; i++)
                {
                    journal.Add(i);
                }

                var index = current;
                NavigationHistory.TrimJournal(journal, ref index, limit);
                return journal[index] == current && journal.Count == Math.Max(Math.Min(length, limit), length - current);
            });
        await Task.CompletedTask;
    }

    /// <summary>Verifies pruning keeps the entries that lead somewhere and the current one, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Prune_KeepsWhatLeadsSomewhereAndTheCurrentEntry()
    {
        const int Largest = 20;
        Gen.Select(Gen.Bool.Array[0, Largest], Gen.Int[-1, Largest - 1], Drawn.Of)
            .Where(static (kept, current) => current < kept.Length)
            .Sample(static (kept, current) =>
            {
                List<int> journal = [];
                List<int> expected = [];
                for (var i = 0; i < kept.Length; i++)
                {
                    journal.Add(i);
                    if (kept[i] || i == current)
                    {
                        expected.Add(i);
                    }
                }

                var index = current;
                NavigationHistory.Prune(journal, ref index, i => kept[i]);
                return System.Runtime.InteropServices.CollectionsMarshal.AsSpan(journal)
                    .SequenceEqual(System.Runtime.InteropServices.CollectionsMarshal.AsSpan(expected))
                    && (current < 0 ? index == current : journal[index] == current);
            });
        await Task.CompletedTask;
    }

    /// <summary>Gets the identifier of a page.</summary>
    /// <param name="page">The page.</param>
    /// <returns>The identifier.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static string Id(int page) => page.ToString(System.Globalization.CultureInfo.InvariantCulture);

    /// <summary>Applies one command to the journal and to the model.</summary>
    /// <param name="journal">The journal.</param>
    /// <param name="index">The journal's current index.</param>
    /// <param name="model">The model.</param>
    /// <param name="kind">Navigate, back, forward or clear.</param>
    /// <param name="page">The page navigated to.</param>
    /// <param name="limit">The most entries kept.</param>
    /// <returns>The journal's index afterwards.</returns>
    private static int Step(List<string> journal, int index, ForgetfulJournal model, int kind, int page, int limit)
    {
        switch (kind)
        {
            case 0:
                {
                    NavigationJournal.Record(journal, ref index, Id(page));
                    NavigationHistory.TrimJournal(journal, ref index, limit);
                    model.Visit(page);
                    return index;
                }

            case 1:
                {
                    _ = model.Back();
                    return NavigationJournal.TryMoveBack(journal, index, out var back, out _) ? back : index;
                }

            case 1 + 1:
                {
                    _ = model.Forward();
                    return NavigationJournal.TryMoveForward(journal, index, out var forward, out _) ? forward : index;
                }

            default:
                {
                    NavigationJournal.Clear(journal, ref index);
                    model.Clear();
                    return index;
                }
        }
    }
}
