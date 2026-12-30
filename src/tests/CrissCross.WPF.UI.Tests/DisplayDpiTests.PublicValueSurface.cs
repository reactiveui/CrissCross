// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Configuration;
using CrissCross.Reactive.WPF.UI.Hardware;
using CrissCross.Reactive.WPF.UI.TaskBar;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Configuration;
using CrissCross.WPF.UI.Hardware;
using CrissCross.WPF.UI.TaskBar;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks <c>DisplayDpi</c>.</summary>
public sealed class DisplayDpiTests
{
    /// <summary>The scaled display DPI value.</summary>
    private const double ScaledDpi = 1.5D;

    /// <summary>The baseline display DPI value.</summary>
    private const double BaselineDpi = 2D;

    /// <summary>The absolute horizontal DPI value.</summary>
    private const int AbsoluteDpiX = 144;

    /// <summary>The absolute vertical DPI value.</summary>
    private const int AbsoluteDpiY = 192;

    /// <summary>The tracked property name.</summary>
    private const string PropertyName = "Name";

    /// <summary>The tracked property value.</summary>
    private const string PropertyValue = "value";

    /// <summary>The tracked property fallback value.</summary>
    private const string FallbackValue = "fallback";

    /// <summary>The dialog title.</summary>
    private const string DialogTitle = "Title";

    /// <summary>The dialog body.</summary>
    private const string DialogBody = "Body";

    /// <summary>The dialog close-button text.</summary>
    private const string DialogCloseText = "Close";

    /// <summary>The dialog primary-button text.</summary>
    private const string DialogPrimaryText = "Save";

    /// <summary>The dialog secondary-button text.</summary>
    private const string DialogSecondaryText = "Cancel";

    /// <summary>Verifies DPI constructors and immutable configuration records preserve their values.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DpiAndConfigurationValues_PreserveProjectedState()
    {
        DisplayDpi scaled = new(ScaledDpi, BaselineDpi);
        DisplayDpi absolute = new(AbsoluteDpiX, AbsoluteDpiY);
        PropertyOperationData operation = new(PropertyName, PropertyValue) { Cancel = true, };
        TrackedPropertyInfo tracked = new(
            static target => target,
            static (_, _) => { },
            true,
            FallbackValue);
        SimpleContentDialogCreateOptions dialog = new(DialogTitle, DialogBody, DialogCloseText) { PrimaryButtonText = DialogPrimaryText, SecondaryButtonText = DialogSecondaryText, };
        ThemeChangedEventArgs theme = new(ApplicationTheme.Dark, Colors.CornflowerBlue);

        await Assert.That(scaled.DpiX).IsEqualTo(AbsoluteDpiX);
        await Assert.That(scaled.DpiY).IsEqualTo(AbsoluteDpiY);
        await Assert.That(absolute.DpiScaleX).IsEqualTo(ScaledDpi);
        await Assert.That(absolute.DpiScaleY).IsEqualTo(BaselineDpi);
        await Assert.That(operation.Cancel).IsTrue();
        await Assert.That(operation.Property).IsEqualTo(PropertyName);
        await Assert.That(tracked.IsDefaultSpecified).IsTrue();
        await Assert.That(tracked.DefaultValue).IsEqualTo(FallbackValue);
        await Assert.That(dialog.PrimaryButtonText).IsEqualTo(DialogPrimaryText);
        await Assert.That(dialog.SecondaryButtonText).IsEqualTo(DialogSecondaryText);
        await Assert.That(theme.CurrentApplicationTheme).IsEqualTo(ApplicationTheme.Dark);
        await Assert.That(theme.SystemAccent).IsEqualTo(Colors.CornflowerBlue);
    }
}
