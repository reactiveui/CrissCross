// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;

#if REACTIVE_SHIM
using LibraryPicker = CrissCross.Reactive.WinUI.UI.DateTimePicker;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using LibraryPicker = CrissCross.WinUI.UI.DateTimePicker;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that a subclass of a control of this library alone shows with the themed look.</summary>
public sealed partial class DateTimePickerTests
{
    /// <summary>Verifies that a subclass that only code names looks like the themed picker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CodeOnlySubclass_ShowsTheThemedLook()
    {
        var themed = await ShownLook.Of(new LibraryPicker());
        var derived = await ShownLook.Of(new CodeOnlyPicker());

        await Assert.That(themed).Contains("template=True");
        await Assert.That(derived).IsEqualTo(themed);
    }

    /// <summary>Verifies that a bindable subclass looks like the themed picker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableSubclass_ShowsTheThemedLook()
    {
        var themed = await ShownLook.Of(new LibraryPicker());
        var derived = await ShownLook.Of(new BoundPicker());

        await Assert.That(derived).IsEqualTo(themed);
    }

    /// <summary>Verifies that a subclass of a subclass looks like the themed picker.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubclassOfSubclass_ShowsTheThemedLook()
    {
        var themed = await ShownLook.Of(new LibraryPicker());
        var derived = await ShownLook.Of(new LeafPicker());

        await Assert.That(derived).IsEqualTo(themed);
    }

    /// <summary>Verifies that a style for the subclass that is based on the library style applies.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SubclassWithOwnStyle_ShowsThatStyle()
    {
        const double height = 77D;
        var derived = new CodeOnlyPicker();
        var style = new Style(derived.GetType()) { BasedOn = (Style)Application.Current.Resources["DefaultDateTimePickerStyle"] };
        style.Setters.Add(new Setter(FrameworkElement.MinHeightProperty, height));
        derived.Style = style;

        var look = await ShownLook.Of(derived);

        await Assert.That(derived.MinHeight).IsEqualTo(height);
        await Assert.That(look).Contains("template=True");
    }

    /// <summary>A subclass that no markup names.</summary>
    private sealed class CodeOnlyPicker : LibraryPicker;

    /// <summary>A subclass marked for data binding.</summary>
    [Bindable]
    private sealed partial class BoundPicker : LibraryPicker;

    /// <summary>A subclass with a subclass.</summary>
    private class MiddlePicker : LibraryPicker;

    /// <summary>A subclass of a subclass.</summary>
    private sealed class LeafPicker : MiddlePicker;
}
