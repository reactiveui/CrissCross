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

/// <summary>Properties of <see cref="WindowsAutomationRect"/>.</summary>
[SupportedOSPlatform("windows")]
public sealed class WindowsAutomationRectPropertyTests
{
    /// <summary>A few values, so that equal rectangles are often generated.</summary>
    private static readonly Gen<double> Side = Gen.Int[0, 2].Select(static v => (double)v);

    /// <summary>A rectangle.</summary>
    private static readonly Gen<WindowsAutomationRect> Rectangles =
        Gen.Select(Side, Side, Side, Side, Drawn.Of).Select(static (left, top, width, height) => new WindowsAutomationRect(left, top, width, height));

    /// <summary>Checks rectangles are equal exactly when their four parts are.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Equality_FollowsTheFourParts()
    {
        Gen.Select(Rectangles, Rectangles, Drawn.Of).Sample(
            static (first, second) =>
            {
                var (left, top, width, height) = first;
                var same = left.CompareTo(second.Left) == 0
                    && top.CompareTo(second.Top) == 0
                    && width.CompareTo(second.Width) == 0
                    && height.CompareTo(second.Height) == 0;
                return first.X.CompareTo(left) == 0
                    && first.Y.CompareTo(top) == 0
                    && first.Equals(second) == same
                    && first.Equals((object)second) == same
                    && (first == second) == same
                    && (first != second) != same
                    && (!same || first.GetHashCode() == second.GetHashCode())
                    && first.ToString().Contains(nameof(WindowsAutomationRect.Width), StringComparison.Ordinal);
            },
            threads: 1);

        await Assert.That(new WindowsAutomationRect(1, 1, 1, 1).Equals(null)).IsFalse();
    }
}
