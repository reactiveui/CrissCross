// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

#if REACTIVE_SHIM
using LibraryButton = CrissCross.Reactive.WinUI.UI.Controls.Button;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using LibraryButton = CrissCross.WinUI.UI.Controls.Button;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that a subclass of a control over a WinUI control shows with the themed look.</summary>
public sealed partial class ButtonTests
{
    /// <summary>The content of each button.</summary>
    private const string Text = "Text";

    /// <summary>Verifies that a subclass that only code names looks like the themed button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CodeOnlySubclass_ShowsTheThemedLook()
    {
        var themed = await ShownLook.Of(new LibraryButton { Content = Text });
        var derived = await ShownLook.Of(new CodeOnlyButton { Content = Text });
        var framework = await ShownLook.Of(new Microsoft.UI.Xaml.Controls.Button { Content = Text });

        await Assert.That(derived).IsEqualTo(themed);
        await Assert.That(derived).IsNotEqualTo(framework);
    }

    /// <summary>Verifies that a bindable subclass looks like the themed button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableSubclass_ShowsTheThemedLook()
    {
        var themed = await ShownLook.Of(new LibraryButton { Content = Text });
        var derived = await ShownLook.Of(new BoundButton { Content = Text });

        await Assert.That(derived).IsEqualTo(themed);
    }

    /// <summary>Verifies that a subclass of a subclass looks like the themed button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubclassOfSubclass_ShowsTheThemedLook()
    {
        var themed = await ShownLook.Of(new LibraryButton { Content = Text });
        var derived = await ShownLook.Of(new LeafButton { Content = Text });

        await Assert.That(derived).IsEqualTo(themed);
    }

    /// <summary>Verifies that a style for the subclass that is based on the library style applies.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubclassWithOwnStyle_ShowsThatStyle()
    {
        const double height = 77D;
        var derived = new CodeOnlyButton { Content = Text };
        var style = new Style(derived.GetType()) { BasedOn = (Style)Application.Current.Resources["DefaultUiButtonStyle"] };
        style.Setters.Add(new Setter(FrameworkElement.MinHeightProperty, height));
        derived.Style = style;

        var look = await ShownLook.Of(derived);

        await Assert.That(derived.MinHeight).IsEqualTo(height);
        await Assert.That(look).Contains("template=True");
    }

    /// <summary>A subclass that no markup names.</summary>
    private sealed class CodeOnlyButton : LibraryButton;

    /// <summary>A subclass marked for data binding.</summary>
    [Bindable]
    private sealed partial class BoundButton : LibraryButton;

    /// <summary>A subclass with a subclass.</summary>
    private class MiddleButton : LibraryButton;

    /// <summary>A subclass of a subclass.</summary>
    private sealed class LeafButton : MiddleButton;
}
