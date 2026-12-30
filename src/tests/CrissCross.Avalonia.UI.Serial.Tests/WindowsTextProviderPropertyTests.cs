// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using Avalonia.Automation;
using Avalonia.Automation.Peers;
using Avalonia.Automation.Provider;
using Avalonia.Media;
using Avalonia.Platform;
using Avalonia.Threading;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.WindowsAutomationEdgePropertyFixtures;
using Window = Avalonia.Controls.Window;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>WindowsTextProvider</c>.</summary>
public sealed class WindowsTextProviderPropertyTests
{
    /// <summary>Checks overlapping and touching intervals join, and a position maps to the boundary at or beside it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [SupportedOSPlatform("windows")]
    [Test]
    public async Task VisibleIntervals_AreJoinedAndBounded()
    {
        Gen.Select(Gen.Int[0, FirstPattern % Unknown], Gen.Int[1, FirstPattern % Unknown], Drawn.Of).Array[0, FirstPattern % Unknown].Sample(
            static parts =>
            {
                var intervals = new List<DocumentRange>();
                var covered = new HashSet<int>();
                foreach (var (start, length) in parts)
                {
                    intervals.Add(new(start, start + length));
                    for (var position = start; position <= start + length; position++)
                    {
                        _ = covered.Add(position);
                    }
                }

                intervals.Sort(static (left, right) => left.Start == right.Start ? left.End.CompareTo(right.End) : left.Start.CompareTo(right.Start));
                var joined = WindowsTextProvider.Join(intervals);
                var positions = 0;
                var last = -1;
                foreach (var (start, end) in joined)
                {
                    if (start <= last)
                    {
                        return false;
                    }

                    positions += end - start + 1;
                    last = end;
                }

                return positions == covered.Count;
            },
            iter: Samples,
            threads: 1);

        Gen.Int[0, LastPattern - FirstPattern].Sample(
            static offset =>
            {
                List<int> boundaries = [0, 2, 5, 9, LastPattern - FirstPattern];
                var down = boundaries[WindowsTextProvider.GetBoundaryIndex(boundaries, offset, false)];
                var up = boundaries[WindowsTextProvider.GetBoundaryIndex(boundaries, offset, true)];
                return down <= offset && up >= offset && boundaries.Contains(offset) == (down == up);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(WindowsTextProvider.Join([]).Count).IsEqualTo(0);
    }
}
