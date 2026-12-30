// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.Versioning;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;

#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="WindowsAutomationPoint"/>.</summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsAutomationPointPropertyTests
{
    /// <summary>A point with few values, so that equal points are often generated.</summary>
    private static readonly Gen<WindowsAutomationPoint> Points =
        Gen.Select(Gen.Int[0, 2], Gen.Int[0, 2], Drawn.Of).Select(static (x, y) => new WindowsAutomationPoint(x, y));

    /// <summary>Checks points are equal exactly when both coordinates are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_FollowsBothCoordinates()
    {
        Gen.Select(Points, Points, Drawn.Of).Sample(
            static (first, second) =>
            {
                var (x, y) = first;
                var same = x.CompareTo(second.X) == 0
                    && y.CompareTo(second.Y) == 0;
                return first.Equals(second) == same
                    && first.Equals((object)second) == same
                    && (first == second) == same
                    && (first != second) != same
                    && (!same || first.GetHashCode() == second.GetHashCode())
                    && first.ToString().Contains(nameof(WindowsAutomationPoint.Y), StringComparison.Ordinal);
            },
            threads: 1);

        await Assert.That(new WindowsAutomationPoint(1, 1).Equals(null)).IsFalse();
    }
}
