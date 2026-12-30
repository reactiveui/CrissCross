// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using TUnit.Core.Executors;

namespace CrissCross.WinUI.Plot.Tests;

/// <summary>Tests for the WinUI <see cref="RightPropertiesView"/>.</summary>
[TestExecutor<WinUiTestExecutor>]
public sealed class RightPropertiesViewTests
{
    /// <summary>The name the view model is given.</summary>
    private const string Named = "Named";

    /// <summary>The name typed into the editor.</summary>
    private const string Typed = "Typed";

    /// <summary>The line width the view model is given.</summary>
    private const double ModelWidth = 3;

    /// <summary>The line width typed into the editor.</summary>
    private const double TypedWidth = 5;

    /// <summary>How far apart two line widths may be and still count as the same.</summary>
    private const double WidthTolerance = 1e-9;

    /// <summary>Checks a new view has its editors and takes a view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NewView_HasItsEditors()
    {
        RightPropertiesView view = new();
        IViewFor untyped = view;
        RightPropertiesViewModel model = new();
        untyped.ViewModel = model;

        await Assert.That(ReferenceEquals(view.ViewModel, model)).IsTrue();
        await Assert.That(ReferenceEquals(untyped.ViewModel, model)).IsTrue();
        await Assert.That(ReferenceEquals(view.BindingRoot, model)).IsTrue();
        await Assert.That(view.ItemNameTextBox).IsNotNull();
        await Assert.That(view.LineWidthNumberBox.Minimum).IsEqualTo(0D);
        await Assert.That(view.ColorsComboBox).IsNotNull();
        await Assert.That(view.VisibilityComboBox).IsNotNull();
        await Assert.That((string)view.SaveButton.Content).IsEqualTo("Save");
    }

    /// <summary>Checks an empty number box counts as a line width of zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task LineWidthOf_TakesAnEmptyBoxAsZero()
    {
        await Assert.That(RightPropertiesView.LineWidthOf(double.NaN)).IsEqualTo(0D);
        await Assert.That(RightPropertiesView.LineWidthOf(TypedWidth)).IsEqualTo(TypedWidth);
    }

    /// <summary>Checks a shown view makes its view model, lists its choices and saves through its command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownView_MakesItsViewModel()
    {
        var saves = false;
        var lists = false;
        var shown = await Shown((view, model) =>
        {
            saves = ReferenceEquals(view.SaveButton.Command, model.SaveConfiguration);
            lists = ReferenceEquals(view.ColorsComboBox.ItemsSource, model.LineColors) && ReferenceEquals(view.VisibilityComboBox.ItemsSource, model.Visibilities);
            return Task.CompletedTask;
        });

        await Assert.That(shown).IsTrue();
        await Assert.That(saves).IsTrue();
        await Assert.That(lists).IsTrue();
    }

    /// <summary>Checks the name editor shows the name of the view model, and the view model takes what is typed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownView_KeepsTheNameTheSame()
    {
        var modelToEditor = false;
        var editorToModel = false;
        _ = await Shown(async (view, model) =>
        {
            model.ItemName = Named;
            modelToEditor = await TestWindow.WaitUntil(() => view.ItemNameTextBox.Text == Named);
            view.ItemNameTextBox.Text = Typed;
            editorToModel = await TestWindow.WaitUntil(() => model.ItemName == Typed);
        });

        await Assert.That(modelToEditor).IsTrue();
        await Assert.That(editorToModel).IsTrue();
    }

    /// <summary>Checks the line width editor shows the width of the view model, and the view model takes what is typed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownView_KeepsTheLineWidthTheSame()
    {
        var modelToEditor = false;
        var editorToModel = false;
        _ = await Shown(async (view, model) =>
        {
            model.LineWidth = ModelWidth;
            modelToEditor = await TestWindow.WaitUntil(() => IsWidth(view.LineWidthNumberBox.Value, ModelWidth));
            view.LineWidthNumberBox.Value = TypedWidth;
            editorToModel = await TestWindow.WaitUntil(() => IsWidth(model.LineWidth, TypedWidth));
        });

        await Assert.That(modelToEditor).IsTrue();
        await Assert.That(editorToModel).IsTrue();
    }

    /// <summary>Checks a line width box that is emptied gives the view model a width of zero.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownView_TakesAnEmptiedLineWidthAsZero()
    {
        var typed = false;
        var emptied = false;
        _ = await Shown(async (view, model) =>
        {
            view.LineWidthNumberBox.Value = TypedWidth;
            typed = await TestWindow.WaitUntil(() => IsWidth(model.LineWidth, TypedWidth));
            view.LineWidthNumberBox.Value = double.NaN;
            emptied = await TestWindow.WaitUntil(() => IsWidth(model.LineWidth, 0));
        });

        await Assert.That(typed).IsTrue();
        await Assert.That(emptied).IsTrue();
    }

    /// <summary>Checks the color and visibility lists show the choices of the view model, and the view model takes what is chosen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownView_KeepsTheChoicesTheSame()
    {
        var colorChosen = false;
        var colorShown = false;
        var visibilityChosen = false;
        var visibilityShown = false;
        _ = await Shown(async (view, model) =>
        {
            view.ColorsComboBox.SelectedIndex = 1;
            colorChosen = await TestWindow.WaitUntil(() => model.LineColor == model.LineColors[1]);
            model.LineColor = model.LineColors[0];
            colorShown = await TestWindow.WaitUntil(() => view.ColorsComboBox.SelectedIndex == 0);

            view.VisibilityComboBox.SelectedIndex = 1;
            visibilityChosen = await TestWindow.WaitUntil(() => model.ItemVisibility == model.Visibilities[1]);
            model.ItemVisibility = model.Visibilities[0];
            visibilityShown = await TestWindow.WaitUntil(() => view.VisibilityComboBox.SelectedIndex == 0);
        });

        await Assert.That(colorChosen).IsTrue();
        await Assert.That(colorShown).IsTrue();
        await Assert.That(visibilityChosen).IsTrue();
        await Assert.That(visibilityShown).IsTrue();
    }

    /// <summary>Tells whether a line width is the one expected, to within a rounding error.</summary>
    /// <param name="actual">The line width.</param>
    /// <param name="expected">The expected line width.</param>
    /// <returns>Whether they match.</returns>
    private static bool IsWidth(double actual, double expected) => Math.Abs(actual - expected) < WidthTolerance;

    /// <summary>Shows a view in a window, waits for its view model and runs a check with both.</summary>
    /// <param name="check">The check.</param>
    /// <returns>Whether the view made its view model.</returns>
    private static async Task<bool> Shown(Func<RightPropertiesView, RightPropertiesViewModel, Task> check)
    {
        RightPropertiesView view = new();
        var made = false;
        await TestWindow.Show(view, async () =>
        {
            made = await TestWindow.WaitUntil(() => view.ViewModel is not null);
            if (!made)
            {
                return;
            }

            await check(view, view.ViewModel!);
        });
        return made;
    }
}
