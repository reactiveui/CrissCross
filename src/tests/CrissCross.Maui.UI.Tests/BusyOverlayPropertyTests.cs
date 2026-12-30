// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the busy overlay shows the operation it is given.</summary>
public sealed class BusyOverlayPropertyTests
{
    /// <summary>Gets a generator of operations, often missing or without a title.</summary>
    private static readonly Gen<BusyOperation?> _operations = Gen.Int[0, 5].SelectMany(static pick =>
        pick < 1
            ? Gen.Const((BusyOperation?)null)
            : Gen.Select(Text, Text, Gen.Double[0, 1].Nullable(), Gen.Bool, static (title, message, progress, cancel) =>
            (BusyOperation?)new BusyOperation(title ?? string.Empty, message, progress, cancel ? new RecordingCommand() : null)));

    /// <summary>Checks each bindable property and its CLR property see the same value and default.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindableProperties_MatchTheirProperties()
    {
        var checks = BindablePropertyCheck.Holds(_operations, BusyOverlay.OperationProperty, static (BusyOverlay c) => c.Operation, static (c, v) => c.Operation = v)
            + BindablePropertyCheck.Holds(Gen.Bool, BusyOverlay.IsBusyProperty, static (BusyOverlay c) => c.IsBusy, static (c, v) => c.IsBusy = v);

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the template follows each new operation and busy state.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Operation_UpdatesTemplateAndDescription()
    {
        var checks = PropertyCheck.Holds(Gen.Select(_operations, _operations, Drawn.Of), static input =>
        {
            var (first, second) = input;
            var overlay = new BusyOverlay { Operation = first };
            var initially = Shows(overlay, first);
            overlay.Operation = second;
            var updated = Shows(overlay, second);
            overlay.IsBusy = !overlay.IsBusy;
            return initially
                && updated
                && SemanticProperties.GetDescription(overlay) == BusyOverlay.Describe(overlay.IsBusy, second);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a template applied again starts from the current operation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ControlTemplate_AppliedAgain_ShowsTheOperation()
    {
        var checks = PropertyCheck.Holds(_operations, static operation =>
        {
            var overlay = new BusyOverlay { Operation = operation };
            var template = overlay.ControlTemplate;
            overlay.ControlTemplate = null;
            overlay.ControlTemplate = template;
            return Shows(overlay, operation);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the description is idle unless busy, then the title and any message.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Describe_NamesTheOperationOnlyWhileBusy()
    {
        var checks = PropertyCheck.Holds(Gen.Select(Gen.Bool, _operations, Drawn.Of), static input =>
        {
            var (busy, operation) = input;
            var title = string.IsNullOrWhiteSpace(operation?.Title) ? "Working" : operation!.Title;
            var expected = string.IsNullOrWhiteSpace(operation?.Message) ? title : $"{title} {operation!.Message}";
            return BusyOverlay.Describe(busy, operation) == (busy ? expected : "Idle")
                && BusyOverlay.DisplayTitle(operation?.Title) == title;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks the view converters only work towards the view.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Converters_ConvertOneWay()
    {
        var culture = CultureInfo.InvariantCulture;
        var text = BusyOverlay.OneWayConverter.HasText.Convert("x", typeof(bool), null, culture);
        var blank = BusyOverlay.OneWayConverter.HasText.Convert(1, typeof(bool), null, culture);
        var inverted = BusyOverlay.OneWayConverter.IsNotTrue.Convert(true, typeof(bool), null, culture);
        var title = BusyOverlay.OneWayConverter.Title.Convert(" ", typeof(string), null, culture);

        await Assert.That((bool)text).IsTrue();
        await Assert.That((bool)blank).IsFalse();
        await Assert.That((bool)inverted).IsFalse();
        await Assert.That((bool)BusyOverlay.OneWayConverter.IsNotTrue.Convert(false, typeof(bool), null, culture)).IsTrue();
        await Assert.That((bool)BusyOverlay.OneWayConverter.IsNotTrue.Convert(null, typeof(bool), null, culture)).IsTrue();
        await Assert.That((bool)BusyOverlay.OneWayConverter.IsNotTrue.Convert("true", typeof(bool), null, culture)).IsTrue();
        await Assert.That(title).IsEqualTo("Working");
        await Assert.That(() => BusyOverlay.OneWayConverter.Title.ConvertBack(title, typeof(string), null, culture)).Throws<NotSupportedException>();
    }

    /// <summary>Checks the template shows the operation.</summary>
    /// <param name="overlay">The overlay.</param>
    /// <param name="operation">The operation it was given.</param>
    /// <returns>Whether every part agrees with the operation.</returns>
    private static bool Shows(BusyOverlay overlay, BusyOperation? operation)
    {
        var activity = Find<ActivityIndicator>(overlay)[0];
        return overlay.IsBusy == (operation?.IsActive == true)
            && ShowsText(overlay, operation)
            && activity.IsRunning == (overlay.IsBusy && operation?.IsDeterminate != true)
            && (operation is null || ShowsControls(overlay, operation));
    }

    /// <summary>Checks the title and message labels.</summary>
    /// <param name="overlay">The overlay.</param>
    /// <param name="operation">The operation it was given.</param>
    /// <returns>Whether the labels agree with the operation.</returns>
    private static bool ShowsText(BusyOverlay overlay, BusyOperation? operation)
    {
        var labels = Find<Label>(overlay);
        return labels[0].Text == BusyOverlay.DisplayTitle(operation?.Title)
            && (labels[1].Text ?? string.Empty) == (operation?.Message ?? string.Empty);
    }

    /// <summary>Checks the progress, spinner and cancel button suit the operation.</summary>
    /// <param name="overlay">The overlay.</param>
    /// <param name="operation">The operation it was given.</param>
    /// <returns>Whether the controls agree with the operation.</returns>
    private static bool ShowsControls(BusyOverlay overlay, BusyOperation operation)
    {
        var button = Find<Button>(overlay)[0];
        return Find<ProgressBar>(overlay)[0].IsVisible == operation.IsDeterminate
            && Find<ActivityIndicator>(overlay)[0].IsVisible != operation.IsDeterminate
            && button.IsVisible == operation.IsCancellable
            && ReferenceEquals(button.Command, operation.CancelCommand);
    }
}
