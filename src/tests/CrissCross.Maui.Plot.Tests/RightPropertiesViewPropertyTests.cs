// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Maui.Plot.Tests;

/// <summary>Property tests of <see cref="RightPropertiesView"/>.</summary>
public sealed class RightPropertiesViewPropertyTests
{
    /// <summary>The number of kinds of step.</summary>
    private const int Actions = 10;

    /// <summary>The largest generated width, in hundredths.</summary>
    private const int LargestHundredths = 10_000;

    /// <summary>The hundredths in one.</summary>
    private const double Hundred = 100;

    /// <summary>The largest number of steps.</summary>
    private const int Steps = 12;

    /// <summary>More view model changes than one step can cause.</summary>
    private const int MostChanges = 100;

    /// <summary>The message of a run that would never end.</summary>
    private const string Endless = "The editors and the view model keep changing each other.";

    /// <summary>Gets a generator of typed or set text.</summary>
    private static Gen<string> Text { get; } = Gen.OneOf("Flow", "Red", "Invisible", "3.5", "-1", "NaN", "wide", "7");

    /// <summary>Checks the bindable view model property and the view model property are one value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task ViewModelProperty_StoresTheViewModel() =>
        await Assert.That(static () => Gen.Bool.Sample(
            static isBound =>
            {
                using var view = new RightPropertiesView();
                var model = new RightPropertiesViewModel();
                if (isBound)
                {
                    view.SetValue(RightPropertiesView.ViewModelProperty, model);
                }
                else
                {
                    view.ViewModel = model;
                }

                return ReferenceEquals(view.ViewModel, model)
                    && ReferenceEquals(view.GetValue(RightPropertiesView.ViewModelProperty), model);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks the editors follow the view model while it is watched, and typing reaches it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Editors_StayInStepWithTheViewModel() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Actions - 1], Text, Drawn.Of).Array[1, Steps].Sample(
            static steps =>
            {
                var view = new RightPropertiesView();
                foreach (var (action, text) in steps)
                {
                    Act(view, action, text);
                    PlotTestApp.Drain();
                }

                // Loading the view watches the model again and shows its current values.
                var model = view.ViewModel ?? new RightPropertiesViewModel();
                view.ViewModel = model;
                Load(view);
                var isShown = view.ItemNameTextBox.Text == model.ItemName
                    && ReferenceEquals(view.BindingRoot, model)
                    && view.ColorsComboBox.ItemsSource.Count == model.LineColors.Count
                    && view.VisibilityComboBox.ItemsSource.Count == model.Visibilities.Count;
                view.Dispose();
                return isShown;
            },
            iter: PlotGenerators.ChartIterations * Actions,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks choosing and setting values never leaves the editors and the view model changing each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Selections_SettleInsteadOfChangingForever() =>
        await Assert.That(() => Gen.Select(Gen.Int[0, Actions - 1], Text, Drawn.Of).Array[1, Steps].Sample(
            static steps =>
            {
                using var view = new RightPropertiesView();
                var changes = 0;
                view.ViewModel!.PropertyChanged += (_, _) =>
                {
                    changes++;
                    if (changes > MostChanges)
                    {
                        throw new InvalidOperationException(Endless);
                    }
                };
                foreach (var (action, text) in steps)
                {
                    changes = 0;
                    Act(view, action, text);
                    PlotTestApp.Drain();
                }

                return true;
            },
            iter: PlotGenerators.ChartIterations * Actions * Steps,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks setting the picker to a choice that it has not been given yet settles. This looped forever:
    /// the picker reported no choice and the new choice in turn, and each was written back to it.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Selection_OfAChoiceTheEditorDoesNotYetHaveSettles()
    {
        using var view = new RightPropertiesView();
        var model = view.ViewModel!;
        var changes = 0;
        model.PropertyChanged += (_, _) =>
        {
            changes++;
            if (changes > MostChanges)
            {
                throw new InvalidOperationException(Endless);
            }
        };
        Action[] steps =
        [
            () => view.VisibilityComboBox.SelectedItem = "7",
            () => model.LineColors.Add("Invisible"),
            () => view.ColorsComboBox.SelectedItem = "Red",
            () => model.LineColors.Add("Flow"),
            () => view.ColorsComboBox.SelectedItem = "Flow",
            () => model.LineColors.Add("wide"),
        ];
        foreach (var step in steps)
        {
            step();
            PlotTestApp.Drain();
        }

        var observed = new LineColorAndShown(model.LineColor, view.ColorsComboBox.SelectedItem as string);

        await Assert.That(observed.Shown).IsEqualTo(observed.LineColor);
    }

    /// <summary>Checks a choice made while an app's view model changes the list of choices settles.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Selection_SettlesWhenTheListChangesWithTheChoice() =>
        await Assert.That(() => Gen.Select(Gen.Int[0, Actions].Array[0, Actions], Gen.Int[-1, Actions], Gen.Bool, Drawn.Of).Sample(
            static (contents, chosen, fromApp) =>
            {
                using var view = new RightPropertiesView();
                var model = view.ViewModel!;
                model.LineColors.Clear();
                foreach (var choice in contents)
                {
                    model.LineColors.Add($"{choice}");
                }

                PlotTestApp.Drain();
                var changes = 0;
                model.PropertyChanged += (_, args) =>
                {
                    changes++;
                    if (changes > MostChanges)
                    {
                        throw new InvalidOperationException(Endless);
                    }

                    // The app keeps a history of choices, so each one adds to the list.
                    if (args.PropertyName != nameof(model.LineColor) || changes > 1)
                    {
                        return;
                    }

                    model.LineColors.Add($"{changes}");
                };
                if (fromApp)
                {
                    view.ColorsComboBox.SelectedItem = $"{chosen}";
                }
                else
                {
                    view.ColorsComboBox.SelectedIndex = chosen;
                }

                PlotTestApp.Drain();
                return true;
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks typed widths that make sense are used.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TypedWidth_IsUsedWhenItMakesSense() =>
        await Assert.That(static () => Gen.Int[1, int.MaxValue].Sample(
            static width =>
            {
                using var view = new RightPropertiesView();
                var model = view.ViewModel!;
                view.LineWidthNumberBox.Text = $"{width}";
                var typed = model.LineWidth;
                view.LineWidthNumberBox.Text = "-1";
                view.LineWidthNumberBox.Text = "Infinity";
                view.LineWidthNumberBox.Text = "wide";
                return PlotGenerators.IsNear(typed, width) && PlotGenerators.IsNear(model.LineWidth, width);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a width with a fraction is shown and read with the decimal separator of the culture.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task TypedFraction_IsShownAndReadInTheCulture() =>
        await Assert.That(static () => Gen.Int[1, LargestHundredths].Sample(
            static hundredths =>
            {
                using var typedInto = new RightPropertiesView();
                var model = typedInto.ViewModel!;
                var width = hundredths / Hundred;
                typedInto.LineWidthNumberBox.Text = width.ToString(CultureInfo.CurrentCulture);
                var read = model.LineWidth;

                Load(typedInto);
                model.LineWidth = read + 1;
                PlotTestApp.Drain();
                var shown = typedInto.LineWidthNumberBox.Text;
                Unload(typedInto);

                return PlotGenerators.IsNear(read, width) && shown == model.LineWidth.ToString(CultureInfo.CurrentCulture);
            },
            iter: PlotGenerators.ChartIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a change from elsewhere is shown later when the view has to be called on its own thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Changes_AreShownLaterWhenTheyMustBePosted()
    {
        using var view = new RightPropertiesView();
        var model = view.ViewModel!;
        Load(view);
        PlotTestApp.Drain();
        PlotTestApp.SetDispatch(true, true);
        model.ItemName = "Flow";
        var before = view.ItemNameTextBox.Text;
        PlotTestApp.Drain();
        var after = view.ItemNameTextBox.Text;

        // A change that arrives after the view stopped watching is dropped.
        model.ItemName = "Late";
        Unload(view);
        PlotTestApp.Drain();
        var observed = new BeforeAfterAndLate(before, after, view.ItemNameTextBox.Text);

        await Assert.That(observed.Before).IsNotEqualTo("Flow");
        await Assert.That(observed.After).IsEqualTo("Flow");
        await Assert.That(observed.Late).IsEqualTo("Flow");
    }

    /// <summary>Uses a view in one way.</summary>
    /// <param name="view">The view.</param>
    /// <param name="action">The kind of use.</param>
    /// <param name="text">The text to type or set.</param>
    private static void Act(RightPropertiesView view, int action, string text)
    {
        Action[] actions =
        [
            () => view.ItemNameTextBox.Text = text,
            () => view.LineWidthNumberBox.Text = text,
            () => view.ColorsComboBox.SelectedItem = text,
            () => view.VisibilityComboBox.SelectedItem = text,
            () => view.ViewModel = null,
            () => view.ViewModel = new(),
            () => Load(view),
            () => Unload(view),
            () => Set(view, text),
            () => view.ViewModel?.LineColors.Add(text),
        ];
        actions[action]();
    }

    /// <summary>Sets every value of the view model.</summary>
    /// <param name="view">The view.</param>
    /// <param name="text">The text to set.</param>
    private static void Set(RightPropertiesView view, string text)
    {
        if (view.ViewModel is not { } model)
        {
            return;
        }

        model.ItemName = text;
        model.LineColor = text;
        model.ItemVisibility = text;
        model.LineWidth = text.Length;
        model.Visibilities.Add(text);
    }

    /// <summary>Reports that the view is in a window.</summary>
    /// <param name="view">The view.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Load(RightPropertiesView view) => MauiViewEvents.Load(view);

    /// <summary>Reports that the view left its window.</summary>
    /// <param name="view">The view.</param>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void Unload(RightPropertiesView view)
    {
        MauiViewEvents.Load(view);
        MauiViewEvents.Unload(view);
    }
}
