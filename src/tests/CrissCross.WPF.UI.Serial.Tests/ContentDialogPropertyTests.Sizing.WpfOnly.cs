// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using Border = System.Windows.Controls.Border;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks how <c>ContentDialog</c> gives way when its content cannot be made smaller.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>The side of content that keeps its size.</summary>
    private const double Side = 300D;

    /// <summary>The margin that makes the dialog smaller than its content.</summary>
    private const double Margin = 100D;

    /// <summary>A limit that the content cannot fit raises the other limit instead of cutting the content.</summary>
    /// <param name="maxWidth">The maximum width.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(50D)]
    [Arguments(150D)]
    public async Task MeasureOverride_RaisesALimitTheContentCannotFit(double maxWidth)
    {
        const double MaxHeight = 50D;
        var root = new FrameworkElementFactory(typeof(Border));
        root.SetValue(FrameworkElement.WidthProperty, Side);
        root.SetValue(FrameworkElement.HeightProperty, Side);
        var dialog = new ExposedContentDialog
        {
            Template = new(typeof(ContentDialog)) { VisualTree = root },
            DialogMargin = new(Margin),
            Padding = new(0),
            DialogMaxWidth = maxWidth,
            DialogMaxHeight = MaxHeight,
        };
        _ = dialog.ApplyTemplate();
        _ = dialog.ExposedMeasureOverride(new(Side, Side));
        await Assert.That(dialog.DialogMaxWidth > maxWidth || dialog.DialogMaxHeight > MaxHeight).IsTrue();
    }

    /// <summary>A dialog made without a presenter still reports that it opened once it loads.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Loaded_ReportsTheDialogOpened()
    {
        var dialog = new ExposedContentDialog();
        var opened = 0;
        dialog.Opened += (_, _) => opened++;
        dialog.RaiseEvent(new(FrameworkElement.LoadedEvent));
        dialog.ExposedSetCompletion(new(TaskCreationOptions.RunContinuationsAsynchronously));
        await Assert.That(opened).IsEqualTo(1);
        await Assert.That(dialog.ExposedTcs is not null).IsTrue();
    }
}
