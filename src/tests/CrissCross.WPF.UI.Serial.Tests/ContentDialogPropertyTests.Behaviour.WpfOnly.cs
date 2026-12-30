// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Size = System.Windows.Size;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Size = System.Windows.Size;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks showing, closing and sizing of <c>ContentDialog</c>.</summary>
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>The room offered when measuring.</summary>
    private const double Room = 2000;

    /// <summary>Verifies the dialog takes its size from its content, inside the maximum width.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MeasureOverride_SizesTheDialogFromItsContent()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var side = Gen.Int[100, 800];
            Gen.Select(side, side, Gen.Int[0, 20], Gen.Int[0, 20], Drawn.Of).Sample(
                static (width, height, margin, padding) =>
                {
                    var root = new FrameworkElementFactory(typeof(Border));
                    root.SetValue(FrameworkElement.WidthProperty, (double)width);
                    root.SetValue(FrameworkElement.HeightProperty, (double)height);
                    var dialog = new ExposedContentDialog
                    {
                        Template = new(typeof(ContentDialog)) { VisualTree = root },
                        DialogMargin = new(margin),
                        Padding = new(padding),
                        DialogMaxWidth = Room,
                        DialogMaxHeight = Room,
                    };
                    _ = dialog.ApplyTemplate();
                    var room = new Size(Room, Room);
                    var desired = dialog.ExposedMeasureOverride(room);
                    var extra = (padding + padding) - (margin + margin);
                    var sized = desired == new Size(width, height)
                        && DoubleComparison.AreClose(dialog.DialogWidth, width + extra)
                        && DoubleComparison.AreClose(dialog.DialogHeight, height + extra);

                    const double Half = 2D;
                    var narrow = width / Half;
                    dialog.DialogMaxWidth = narrow;
                    _ = dialog.ExposedMeasureOverride(room);
                    var limited = DoubleComparison.AreClose(dialog.DialogWidth, narrow);

                    var low = height / Half;
                    dialog.DialogMaxWidth = Room;
                    dialog.DialogMaxHeight = low;
                    _ = dialog.ExposedMeasureOverride(room);
                    return sized && limited && DoubleComparison.AreClose(dialog.DialogHeight, low);
                },
                iter: 20,
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies an open dialog refuses to be shown again, so the first wait still ends.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShowAsync_RefusesADialogThatIsOpen()
    {
        var dialog = new ExposedContentDialog(new ContentPresenter());
        var first = dialog.ShowAsync(CancellationToken.None);
        var second = dialog.ShowAsync(CancellationToken.None);
        var isFirstStillOpen = !first.IsCompleted;
        dialog.Hide(ContentDialogResult.Primary);
        await Assert.That(isFirstStillOpen && second.Exception?.InnerException is InvalidOperationException).IsTrue();
    }

    /// <summary>Verifies the events carry their values and can be removed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Events_CanBeAddedAndRemoved() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ExposedContentDialog(new ContentPresenter()),
            Gen.Enum<ContentDialogResult>(),
            static (dialog, result) =>
            {
                var seen = 0;
                EventHandler<RoutedEventArgs> opened = (_, args) => seen += args.RoutedEvent == ContentDialog.OpenedEvent ? 1 : 0;
                EventHandler<ContentDialogClosedEventArgs> closed = (_, args) =>
                    seen += args.Result == result && args.RoutedEvent == ContentDialog.ClosedEvent ? 1 : 0;
                EventHandler<ContentDialogClosingEventArgs> closing = (_, args) =>
                    seen += args.Result == result && args.RoutedEvent == ContentDialog.ClosingEvent ? 1 : 0;
                EventHandler<ContentDialogButtonClickEventArgs> clicked = (_, args) =>
                    seen += args.RoutedEvent == ContentDialog.ButtonClickedEvent ? 1 : 0;
                dialog.Opened += opened;
                dialog.Closed += closed;
                dialog.Closing += closing;
                dialog.ButtonClicked += clicked;
                dialog.RaiseEvent(new(ContentDialog.OpenedEvent));
                dialog.ExposedOnClosed(result);
                dialog.Hide(result);
                dialog.Opened -= opened;
                dialog.Closed -= closed;
                dialog.Closing -= closing;
                dialog.ButtonClicked -= clicked;
                dialog.ExposedOnClosed(result);
                dialog.Hide();
                dialog.ExposedOnButtonClick(ContentDialogButton.Close);
                dialog.ExposedOnLoaded();
                dialog.RaiseEvent(new(FrameworkElement.LoadedEvent));
                const int Raised = 3;
                return seen == Raised && dialog.ContentPresenter is not null && dialog.ExposedTcs is null;
            })).IsTrue();
}
