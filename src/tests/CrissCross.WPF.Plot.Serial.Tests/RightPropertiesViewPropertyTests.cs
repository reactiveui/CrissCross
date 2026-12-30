// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Threading;
using CsCheck;

namespace CrissCross.WPF.Plot.Tests;

/// <summary>Checks the rules of the line panel view over generated input.</summary>
public sealed class RightPropertiesViewPropertyTests
{
    /// <summary>The widest generated line.</summary>
    private const double Widest = 20;

    /// <summary>Checks the view holds the view model it was last given, through either property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_BindingRoot_ViewModelProperty_HoldTheLastModel()
    {
        var done = await ChartGen.Holds(
            Gen.Bool.Array[1, ChartGen.Longest],
            static changes =>
            {
                var view = new RightPropertiesView();
                var isSame = RightPropertiesView.ViewModelProperty.Name == nameof(RightPropertiesView.ViewModel);
                foreach (var usesInterface in changes)
                {
                    var model = new RightPropertiesViewModel();
                    if (usesInterface)
                    {
                        ((IViewFor)view).ViewModel = model;
                    }
                    else
                    {
                        view.ViewModel = model;
                    }

                    isSame = isSame
                        && ReferenceEquals(view.ViewModel, model)
                        && ReferenceEquals(view.BindingRoot, model)
                        && ReferenceEquals(((IViewFor)view).ViewModel, model)
                        && ReferenceEquals(view.GetValue(RightPropertiesView.ViewModelProperty), model);
                }

                return isSame;
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the editors of a shown panel and its view model stay in step both ways.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Editors_FollowTheViewModelAndBack()
    {
        var done = await ChartGen.Holds(
            Gen.Select(ChartGen.Name, Gen.Double[1, Widest], Gen.Int[0, 1], Gen.Int[0, 1], Drawn.Of),
            static input =>
            {
                var (name, width, color, visibility) = input;
                var view = new RightPropertiesView();
                Window window = new() { Content = view };
                window.Show();
                try
                {
                    view.Dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
                    var model = view.ViewModel!;
                    model.ItemName = name;
                    model.LineWidth = width;
                    var isShown = view.ItemNameTextBox.Text == name && view.LineWidthNumberBox.Value?.CompareTo(width) == 0;
                    view.ItemNameTextBox.Text = name + name;
                    view.ColorsComboBox.ItemsSource = model.LineColors;
                    view.VisibilityComboBox.ItemsSource = model.Visibilities;
                    view.ColorsComboBox.SelectedIndex = color;
                    view.VisibilityComboBox.SelectedIndex = visibility;
                    return isShown && model.ItemName == name + name
                        && model.LineColor == (string)view.ColorsComboBox.SelectedItem
                        && model.ItemVisibility == (string)view.VisibilityComboBox.SelectedItem;
                }
                finally
                {
                    window.Close();
                }
            });

        await Assert.That(done).IsTrue();
    }

    /// <summary>Checks the save button of a shown panel runs the save command of its view model.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SaveButton_RunsTheSaveCommand()
    {
        var view = new RightPropertiesView();
        Window window = new() { Content = view };
        window.Show();
        bool bound;
        try
        {
            view.Dispatcher.Invoke(static () => { }, DispatcherPriority.ApplicationIdle);
            bound = ReferenceEquals(view.SaveBtn.Command, view.ViewModel!.SaveConfiguration);
        }
        finally
        {
            window.Close();
        }

        await Assert.That(bound).IsTrue();
    }
}
