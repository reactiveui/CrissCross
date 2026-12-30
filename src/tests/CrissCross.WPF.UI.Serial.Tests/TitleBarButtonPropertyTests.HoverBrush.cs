// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;
#else
namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Properties of the hover brush of the title bar button.</summary>
public sealed partial class TitleBarButtonPropertyTests
{
    /// <summary>The hover brush is held by its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MouseOverBackgroundProperty_HoldsTheHoverBrush()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Byte, Gen.Byte, Gen.Byte, Drawn.Of).Sample(
                static (red, green, blue) =>
                {
                    TitleBarButton button = new();
                    SolidColorBrush brush = new(System.Windows.Media.Color.FromRgb(red, green, blue));
                    button.MouseOverBackground = brush;
                    return ReferenceEquals(button.GetValue(TitleBarButton.MouseOverBackgroundProperty), brush);
                },
                threads: 1,
                iter: 20);
            return true;
        }
    }
}
