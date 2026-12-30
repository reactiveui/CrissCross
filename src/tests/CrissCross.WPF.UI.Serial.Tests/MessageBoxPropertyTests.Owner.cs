// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif
using MessageBox = CrissCross.
#if REACTIVELIST_REACTIVE
    Reactive.
#endif
    WPF.UI.Controls.MessageBox;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks when a message box can centre itself over its owner, and how it grows past its limits.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>An owner without a handle can be centered over when its place and size are both known.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanCenterOver_NeedsAPlaceAndASize()
    {
        Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (width, height, left, top) =>
            {
                const double Size = 100D;
                var owner = new Window { Width = width ? Size : double.NaN, Height = height ? Size : double.NaN };
                owner.Left = left ? 0 : double.NaN;
                owner.Top = top ? 0 : double.NaN;
                var seen = MessageBox.CanCenterOver(owner);
                owner.Close();
                return seen == (width && height && left && top);
            },
            threads: 1);
        await Assert.That(!MessageBox.CanCenterOver(null)).IsTrue();
    }

    /// <summary>An owner on screen needs no size of its own.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CanCenterOver_TakesAShownOwner()
    {
        const double OffScreen = -20_000D;
        var owner = new Window { Left = OffScreen, Top = OffScreen, ShowActivated = false, ShowInTaskbar = false };
        owner.Show();
        var seen = MessageBox.CanCenterOver(owner);
        owner.Close();
        await Assert.That(seen).IsTrue();
    }

    /// <summary>Content that widens once the height is cut raises the maximum width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResizeToContentSize_RaisesTheMaximumWidthForContentThatWidens()
    {
        const double Limit = 200D;
        const double Narrow = 50D;
        const double Wide = 400D;
        var content = new System.Windows.Controls.Border { Width = Narrow, Height = Wide };
        content.Measure(new(double.PositiveInfinity, double.PositiveInfinity));
        content.Width = Wide;
        var box = new ProbeMessageBox { MaxWidth = Limit, MaxHeight = Limit };
        box.Resize(content);
        await Assert.That(box.MaxWidth > Limit).IsTrue();
    }

    /// <summary>A button pressed on a box that was never shown only closes it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Buttons_OnABoxThatWasNeverShownCompleteNothing()
    {
        var box = new ProbeMessageBox();
        box.ForceClose();
        await Assert.That(box.Completion is null).IsTrue();
    }
}
