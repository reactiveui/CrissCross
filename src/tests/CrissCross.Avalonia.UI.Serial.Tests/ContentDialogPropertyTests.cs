// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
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
using ReactiveUI;
#else
using CrissCross.Avalonia.UI;
using CrissCross.Avalonia.UI.Animations;
using CrissCross.Avalonia.UI.Appearance;
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
using CrissCross.Avalonia.UI.Converters;
using CrissCross.Avalonia.UI.Extensions;
using CrissCross.Avalonia.UI.Storage;
using ReactiveUI;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Properties of <see cref="ContentDialog"/>.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed partial class ContentDialogPropertyTests
{
    /// <summary>The number of values each property is given.</summary>
    private const int Samples = 20;

    /// <summary>The largest number generated.</summary>
    private const int Largest = 1000;

    /// <summary>Checks each listener hears the opening once for every time it is raised, until it leaves.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Opened_ReachesListenersUntilTheyLeave()
    {
        var dialog = new ContentDialog();
        var heard = 0;

        Gen.Int[1, 3].Sample(
            times =>
            {
                heard = 0;
                dialog.Opened += Hear;
                RaiseAll(times);
                dialog.Opened -= Hear;
                RaiseAll(times);
                return heard == times;
            },
            threads: 1);

        dialog.Closing += Ignore;
        dialog.Closing -= Ignore;
        dialog.Closed += Ignore;
        dialog.Closed -= Ignore;
        dialog.ButtonClicked += Ignore;
        dialog.ButtonClicked -= Ignore;
        await Assert.That(heard).IsGreaterThan(0);

        void Hear(object? sender, global::Avalonia.Interactivity.RoutedEventArgs args) => heard += ReferenceEquals(sender, args.Source) ? 1 : 0;

        void RaiseAll(int times)
        {
            for (var index = 0; index < times; index++)
            {
                dialog.RaiseEvent(new(ContentDialog.OpenedEvent));
            }
        }

        static void Ignore(object? sender, global::Avalonia.Interactivity.RoutedEventArgs args) => args.Handled = sender is not null;
    }

    /// <summary>Checks <c>Title</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Title_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.String.Select(static value => (object)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.Title = value;
                return EqualityComparer<object?>.Default.Equals(
                    target.Title,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.TitleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.TitleProperty.Name).IsEqualTo(nameof(ContentDialog.Title));
    }

    /// <summary>Checks <c>PrimaryButtonText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PrimaryButtonText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.PrimaryButtonText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.PrimaryButtonTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.PrimaryButtonTextProperty.Name).IsEqualTo(nameof(ContentDialog.PrimaryButtonText));
    }

    /// <summary>Checks <c>SecondaryButtonText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SecondaryButtonText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.SecondaryButtonText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.SecondaryButtonTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.SecondaryButtonTextProperty.Name).IsEqualTo(nameof(ContentDialog.SecondaryButtonText));
    }

    /// <summary>Checks <c>CloseButtonText</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonText_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.String,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CloseButtonText = value;
                return EqualityComparer<string>.Default.Equals(
                    target.CloseButtonText,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.CloseButtonTextProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.CloseButtonTextProperty.Name).IsEqualTo(nameof(ContentDialog.CloseButtonText));
    }

    /// <summary>Checks <c>PrimaryButtonCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PrimaryButtonCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.PrimaryButtonCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.PrimaryButtonCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.PrimaryButtonCommandProperty.Name).IsEqualTo(nameof(ContentDialog.PrimaryButtonCommand));
    }

    /// <summary>Checks <c>SecondaryButtonCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SecondaryButtonCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.SecondaryButtonCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.SecondaryButtonCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.SecondaryButtonCommandProperty.Name).IsEqualTo(nameof(ContentDialog.SecondaryButtonCommand));
    }

    /// <summary>Checks <c>CloseButtonCommand</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonCommand_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Const(static () => (ICommand)ReactiveCommand.Create(static () => { })),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CloseButtonCommand = value;
                return EqualityComparer<ICommand?>.Default.Equals(
                    target.CloseButtonCommand,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.CloseButtonCommandProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.CloseButtonCommandProperty.Name).IsEqualTo(nameof(ContentDialog.CloseButtonCommand));
    }

    /// <summary>Checks <c>IsPrimaryButtonEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsPrimaryButtonEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsPrimaryButtonEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsPrimaryButtonEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.IsPrimaryButtonEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.IsPrimaryButtonEnabledProperty.Name).IsEqualTo(nameof(ContentDialog.IsPrimaryButtonEnabled));
    }

    /// <summary>Checks <c>IsSecondaryButtonEnabled</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsSecondaryButtonEnabled_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsSecondaryButtonEnabled = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsSecondaryButtonEnabled,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.IsSecondaryButtonEnabledProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.IsSecondaryButtonEnabledProperty.Name).IsEqualTo(nameof(ContentDialog.IsSecondaryButtonEnabled));
    }

    /// <summary>Checks <c>DefaultButton</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultButton_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.OneOf(Enum.GetValues<ContentDialogButton>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DefaultButton = value;
                return EqualityComparer<ContentDialogButton>.Default.Equals(
                    target.DefaultButton,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.DefaultButtonProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.DefaultButtonProperty.Name).IsEqualTo(nameof(ContentDialog.DefaultButton));
    }

    /// <summary>Checks <c>PrimaryButtonAppearance</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task PrimaryButtonAppearance_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.OneOf(Enum.GetValues<ControlAppearance>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.PrimaryButtonAppearance = value;
                return EqualityComparer<ControlAppearance>.Default.Equals(
                    target.PrimaryButtonAppearance,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.PrimaryButtonAppearanceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.PrimaryButtonAppearanceProperty.Name).IsEqualTo(nameof(ContentDialog.PrimaryButtonAppearance));
    }

    /// <summary>Checks <c>SecondaryButtonAppearance</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SecondaryButtonAppearance_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.OneOf(Enum.GetValues<ControlAppearance>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.SecondaryButtonAppearance = value;
                return EqualityComparer<ControlAppearance>.Default.Equals(
                    target.SecondaryButtonAppearance,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.SecondaryButtonAppearanceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.SecondaryButtonAppearanceProperty.Name).IsEqualTo(nameof(ContentDialog.SecondaryButtonAppearance));
    }

    /// <summary>Checks <c>CloseButtonAppearance</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CloseButtonAppearance_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.OneOf(Enum.GetValues<ControlAppearance>()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.CloseButtonAppearance = value;
                return EqualityComparer<ControlAppearance>.Default.Equals(
                    target.CloseButtonAppearance,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.CloseButtonAppearanceProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.CloseButtonAppearanceProperty.Name).IsEqualTo(nameof(ContentDialog.CloseButtonAppearance));
    }

    /// <summary>Checks <c>DialogWidth</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogWidth_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DialogWidth = value;
                return EqualityComparer<double>.Default.Equals(
                    target.DialogWidth,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.DialogWidthProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.DialogWidthProperty.Name).IsEqualTo(nameof(ContentDialog.DialogWidth));
    }

    /// <summary>Checks <c>DialogHeight</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogHeight_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DialogHeight = value;
                return EqualityComparer<double>.Default.Equals(
                    target.DialogHeight,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.DialogHeightProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.DialogHeightProperty.Name).IsEqualTo(nameof(ContentDialog.DialogHeight));
    }

    /// <summary>Checks <c>DialogMaxWidth</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogMaxWidth_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DialogMaxWidth = value;
                return EqualityComparer<double>.Default.Equals(
                    target.DialogMaxWidth,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.DialogMaxWidthProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.DialogMaxWidthProperty.Name).IsEqualTo(nameof(ContentDialog.DialogMaxWidth));
    }

    /// <summary>Checks <c>DialogMaxHeight</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogMaxHeight_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Int[0, Largest].Select(static value => (double)value),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DialogMaxHeight = value;
                return EqualityComparer<double>.Default.Equals(
                    target.DialogMaxHeight,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.DialogMaxHeightProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.DialogMaxHeightProperty.Name).IsEqualTo(nameof(ContentDialog.DialogMaxHeight));
    }

    /// <summary>Checks <c>DialogMargin</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DialogMargin_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Int[0, Largest].Select(static value => new global::Avalonia.Thickness(value)),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.DialogMargin = value;
                return EqualityComparer<global::Avalonia.Thickness>.Default.Equals(
                    target.DialogMargin,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.DialogMarginProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.DialogMarginProperty.Name).IsEqualTo(nameof(ContentDialog.DialogMargin));
    }

    /// <summary>Checks <c>IsFooterVisible</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsFooterVisible_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Bool,
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.IsFooterVisible = value;
                return EqualityComparer<bool>.Default.Equals(
                    target.IsFooterVisible,
                    value)
                    && EqualityComparer<object?>.Default.Equals(
                        target.GetValue(ContentDialog.IsFooterVisibleProperty),
                        value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(ContentDialog.IsFooterVisibleProperty.Name).IsEqualTo(nameof(ContentDialog.IsFooterVisible));
    }

    /// <summary>Checks <c>ContentPresenter</c> gives back whatever it is set to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ContentPresenter_GivesBackWhatIsSet()
    {
        Gen.Select(
            Gen.Const(static () => new ContentDialog()),
            Gen.Const(static () => new global::Avalonia.Controls.Presenters.ContentPresenter()),
            Drawn.Of).Sample(
            static (target, value) =>
            {
                target.ContentPresenter = value;
                return EqualityComparer<global::Avalonia.Controls.Presenters.ContentPresenter?>.Default.Equals(
                    target.ContentPresenter,
                    value);
            },
            iter: Samples,
            threads: 1);

        await Assert.That(nameof(ContentDialog.ContentPresenter)).IsNotEmpty();
    }
}
