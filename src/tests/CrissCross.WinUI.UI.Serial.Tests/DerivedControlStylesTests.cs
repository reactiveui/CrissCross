// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Canvas = Microsoft.UI.Xaml.Controls.Canvas;
using RelativePanel = Microsoft.UI.Xaml.Controls.RelativePanel;

#if REACTIVE_SHIM
using DerivedControlStyles = CrissCross.Reactive.WinUI.UI.DerivedControlStyles;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using DerivedControlStyles = CrissCross.WinUI.UI.DerivedControlStyles;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks when a subclass takes the style of its library control.</summary>
public sealed class DerivedControlStylesTests
{
    /// <summary>An implicit style of the application for the exact type wins over the style of the library control.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Apply_WithAnImplicitStyleOfTheApplication_LeavesTheElementAlone()
    {
        var library = new Style(typeof(FrameworkElement));
        var element = new RelativePanel();
        using var shared = new ApplicationResourceOverride(typeof(Canvas), library);
        Style? withImplicit;
        using (new ApplicationResourceOverride(typeof(RelativePanel), new Style(typeof(RelativePanel))))
        {
            DerivedControlStyles.Apply(element, typeof(Canvas));
            withImplicit = element.Style;
        }

        DerivedControlStyles.Apply(element, typeof(Canvas));

        await Assert.That(withImplicit).IsNull();
        await Assert.That(element.Style).IsSameReferenceAs(library);
    }
}
