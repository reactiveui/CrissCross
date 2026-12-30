// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI;
using CrissCross.Reactive.Avalonia.UI.Animations;
using CrissCross.Reactive.Avalonia.UI.Appearance;
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Reactive.Avalonia.UI.Converters;
using CrissCross.Reactive.Avalonia.UI.Extensions;
using CrissCross.Reactive.Avalonia.UI.Storage;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="HyperlinkButton"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class HyperlinkButtonPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>Checks <c>NavigateUri</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NavigateUri_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new HyperlinkButton()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.NavigateUri = value;
                return EqualityComparer<string>.Default.Equals(
                    target.NavigateUri,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(HyperlinkButton.NavigateUriProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(HyperlinkButton.NavigateUriProperty.Name).IsEqualTo(nameof(HyperlinkButton.NavigateUri));
    }

    /// <summary>Checks a hyperlink with no address, or one that is not an address, does nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Hyperlink_WithoutAUsableAddress_DoesNothing()
    {
        var button = new ClickableHyperlinkButton();
        button.Press();
        button.NavigateUri = "not an address";
        button.Press();

        await Assert.That(button.NavigateUri).IsEqualTo("not an address");
    }

    /// <summary>A hyperlink button that can be clicked from a test.</summary>
    private sealed class ClickableHyperlinkButton : HyperlinkButton
    {
        /// <summary>Clicks the button.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Press() => OnClick();
    }
}
