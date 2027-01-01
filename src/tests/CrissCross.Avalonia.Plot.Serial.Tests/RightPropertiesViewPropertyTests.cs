// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Threading;
using CrissCross.Plot.Shared.Tests;
using CsCheck;

namespace CrissCross.Avalonia.Plot.Tests;

/// <summary>Properties of the series properties editor.</summary>
public sealed class RightPropertiesViewPropertyTests
{
    /// <summary>The number of random runs.</summary>
    private const int Iterations = 40;

    /// <summary>The widest line tried.</summary>
    private const int WidestLine = 20;

    /// <summary>The longest wait for the editors to catch up, in seconds.</summary>
    private const int TimeoutSeconds = 5;

    /// <summary>The number of kinds of step.</summary>
    private const int Actions = 7;

    /// <summary>The most steps in a run.</summary>
    private const int Steps = 12;

    /// <summary>More view model changes than one step can cause.</summary>
    private const int MostChanges = 100;

    /// <summary>The choice that an app adds.</summary>
    private const string Added = "History";

    /// <summary>Verifies the editors and their model stay equal whichever side is edited.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Editors_MirrorTheModel() =>
        await Assert.That(static () => Gen.Select(Gen.String[1, 8], Gen.Int[0, WidestLine], Gen.Int[0, 8], Gen.Int[0, 1], Drawn.Of).Sample(
            static (name, width, color, visibility) =>
            {
                var view = new RightPropertiesView();
                var model = view.ViewModel!;

                // Model to editors.
                model.ItemName = name;
                model.LineWidth = width;
                var shown = string.Equals(view.ItemNameTextBox.Text, name, StringComparison.Ordinal) && view.LineWidthNumberBox.Value == width;

                // Editors to model.
                view.ItemNameTextBox.Text = $"{name}!";
                view.LineWidthNumberBox.Value = width + 1;
                view.ColorsComboBox.SelectedIndex = color;
                view.VisibilityComboBox.SelectedIndex = visibility;
                var taken = string.Equals(model.ItemName, $"{name}!", StringComparison.Ordinal)
                    && model.LineWidth.CompareTo(width + 1) == 0
                    && string.Equals(model.LineColor, view.ColorsComboBox.SelectedItem as string, StringComparison.Ordinal)
                    && string.Equals(model.ItemVisibility, view.VisibilityComboBox.SelectedItem as string, StringComparison.Ordinal);
                view.LineWidthNumberBox.Value = null;
                return QueuedWork.Run(shown && taken && model.LineWidth.CompareTo(0) == 0 && ReferenceEquals(view.BindingRoot, model));
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies no order of choosing, setting and adding choices leaves the editors and the model changing each other.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Selections_SettleInsteadOfChangingForever() =>
        await Assert.That(() => Gen.Select(Gen.Int[0, Actions - 1], Gen.OneOf("Red", "Flow", "Gray", "7", string.Empty), Drawn.Of).Array[1, Steps].Sample(
            static steps =>
            {
                var view = new RightPropertiesView();
                var model = view.ViewModel!;
                var changes = 0;
                model.PropertyChanged += (_, args) =>
                {
                    changes++;
                    if (changes > MostChanges)
                    {
                        throw new InvalidOperationException("The editors and the view model keep changing each other.");
                    }

                    // An app that keeps a history of choices adds to the list while one is being made.
                    if (changes > 1 || args.PropertyName != nameof(model.LineColor))
                    {
                        return;
                    }

                    model.LineColors.Add(Added);
                };
                foreach (var (action, text) in steps)
                {
                    changes = 0;
                    Act(view, action, text);
                    Dispatcher.UIThread.RunJobs();
                }

                return true;
            },
            iter: Iterations * Steps,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies an app can add to the choices as one is chosen. The selector failed when its choices
    /// were replaced inside its own selection change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task Selection_WhileTheAppAddsAChoiceIsKept()
    {
        var view = new RightPropertiesView();
        var model = view.ViewModel!;
        model.PropertyChanged += (_, args) =>
        {
            if (args.PropertyName != nameof(model.LineColor) || model.LineColors.Contains(Added))
            {
                return;
            }

            model.LineColors.Add(Added);
        };
        view.ColorsComboBox.SelectedIndex = 1;
        Dispatcher.UIThread.RunJobs();
        var observed = new SelectionWhileTheAppAddsAChoiceIsKeptObservation(model.LineColor, view.ColorsComboBox.SelectedItem as string, view.ColorsComboBox.ItemCount, model.LineColors.Count);

        await Assert.That(observed.Shown).IsEqualTo(observed.LineColor);
        await Assert.That(observed.ItemCount).IsEqualTo(observed.Count);
    }

    /// <summary>Verifies the editors follow whichever model was given last, and no earlier one, however often the model is replaced.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartUiTestExecutor>]
    public async Task OnPropertyChanged_FollowsOnlyTheNewestViewModel() =>
        await Assert.That(static () => Gen.String[1, 8].Array[1, Steps].Sample(
            static names =>
            {
                var view = new RightPropertiesView();
                var earlier = view.ViewModel!;
                List<RightPropertiesViewModel> models = [earlier];
                try
                {
                    var isRight = true;
                    foreach (var name in names)
                    {
                        RightPropertiesViewModel newest = new() { ItemName = name };
                        models.Add(newest);
                        view.ViewModel = newest;
                        isRight &= ShowsName(view, name);

                        // A change to a property that is not the model leaves the editors following it.
                        view.Tag = name;
                        earlier.ItemName = $"{name}?";
                        isRight &= ShowsName(view, name);
                        newest.ItemName = $"{name}!";
                        isRight &= ShowsName(view, $"{name}!");
                        earlier = newest;
                    }

                    return isRight;
                }
                finally
                {
                    foreach (var model in models)
                    {
                        model.Dispose();
                    }
                }
            },
            iter: Iterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the editors follow a replaced model, new choices and changes made off the UI thread.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [TUnit.Core.Executors.TestExecutor<ChartDispatcherTestExecutor>]
    public async Task ViewModel_CanBeReplaced()
    {
        var view = new RightPropertiesView();
        var first = view.ViewModel!;
        const string Replacement = "Second";
        const string FromAnotherThread = "Background";
        using var second = new RightPropertiesViewModel { ItemName = Replacement };
        view.ViewModel = second;
        var followed = string.Equals(view.ItemNameTextBox.Text, Replacement, StringComparison.Ordinal);
        first.ItemName = "Stale";
        var ignoredOld = string.Equals(view.ItemNameTextBox.Text, Replacement, StringComparison.Ordinal);
        second.LineColors.Add("Black");
        await Task.Run(() => second.LineColors.Add("White"));
        await WaitForChoices(view, second.LineColors.Count);
        var choices = view.ColorsComboBox.ItemCount;
        await Task.Run(() => second.ItemName = FromAnotherThread);
        Dispatcher.UIThread.RunJobs();
        var posted = string.Equals(view.ItemNameTextBox.Text, FromAnotherThread, StringComparison.Ordinal);

        // A refresh still queued when the model is removed does nothing.
        view.ItemNameTextBox.Text = Replacement;
        view.ViewModel = null;
        Dispatcher.UIThread.RunJobs();
        view.ItemNameTextBox.Text = "Ignored";
        var untouched = string.Equals(second.ItemName, Replacement, StringComparison.Ordinal);
        var observed = new ViewModelCanBeReplacedObservation(followed, ignoredOld, choices == second.LineColors.Count, posted, untouched);

        await Assert.That(observed).IsEqualTo(new(true, true, true, true, true));
    }

    /// <summary>Lets queued work run, then gets whether the name editor shows a name.</summary>
    /// <param name="view">The editor.</param>
    /// <param name="name">The name.</param>
    /// <returns>Whether the editor shows it.</returns>
    private static bool ShowsName(RightPropertiesView view, string name)
    {
        Dispatcher.UIThread.RunJobs();
        return string.Equals(view.ItemNameTextBox.Text, name, StringComparison.Ordinal);
    }

    /// <summary>Waits until the color editor offers a number of choices, or five seconds pass.</summary>
    /// <param name="view">The editor.</param>
    /// <param name="count">The number of choices.</param>
    /// <returns>A task that completes when the editor has caught up or the time is over.</returns>
    private static async Task WaitForChoices(RightPropertiesView view, int count)
    {
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(TimeoutSeconds));
        using var timer = new PeriodicTimer(TimeSpan.FromMilliseconds(1));
        while (view.ColorsComboBox.ItemCount != count && !timeout.IsCancellationRequested)
        {
            _ = await timer.WaitForNextTickAsync(CancellationToken.None);
            Dispatcher.UIThread.RunJobs();
        }
    }

    /// <summary>Uses the editors or the model in one way.</summary>
    /// <param name="view">The view.</param>
    /// <param name="action">The kind of use.</param>
    /// <param name="text">The text to set.</param>
    private static void Act(RightPropertiesView view, int action, string text)
    {
        var model = view.ViewModel!;
        Action[] actions =
        [
            () => view.ColorsComboBox.SelectedItem = text,
            () => view.ColorsComboBox.SelectedIndex = text.Length,
            () => view.VisibilityComboBox.SelectedItem = text,
            () => model.LineColor = text,
            () => model.ItemVisibility = text,
            () => model.LineColors.Add(text),
            () => model.LineColors.Clear(),
        ];
        actions[action]();
    }
}
