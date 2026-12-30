// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif
using static CrissCross.Avalonia.UI.Tests.ValueTypesPropertyFixtures;
using Border = Avalonia.Controls.Border;
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <c>ColorState</c>.</summary>
public sealed partial class ColorStatePropertyTests
{
    /// <summary>Checks the automation geometry, and a page request, hold and compare what they are given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
    [Test]
    public async Task Records_HoldAndCompareTheirValues()
    {
        Gen.Select(Gen.Double, Gen.Double, Gen.Double, Gen.Double, Gen.String, Drawn.Of).Sample(
            static (a, b, c, d, message) =>
            {
                var (left, top, width, height) = new WindowsAutomationRect(a, b, c, d);
                var (x, y) = new WindowsAutomationPoint(a, b);
                var request = new PageNavigationRequest<Border> { DataContext = message };
                var same = request with { };
                return Same([left, top, width, height, x, y], [a, b, c, d, a, b])
                    && request.PageType == typeof(Border)
                    && request == same
                    && request.Equals(same)
                    && request.Equals((object)same)
                    && (request != same) is false
                    && request.GetHashCode() == same.GetHashCode()
                    && request != (request with { DataContext = null })
                    && request.ToString().Contains(nameof(Border), StringComparison.Ordinal);
            },
            threads: 1);

        await Assert.That(new PageNavigationRequest<Border>().DataContext).IsNull();
    }
}
