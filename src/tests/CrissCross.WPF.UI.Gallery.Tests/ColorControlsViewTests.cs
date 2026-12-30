// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.WPF.UI.Gallery.ViewModels;
using CrissCross.WPF.UI.Gallery.Views;
using IViewFor = ReactiveUI.Binding.IViewFor;

namespace CrissCross.WPF.UI.Gallery.Tests;

/// <summary>Verifies the view model dependency property of the color controls page.</summary>
public sealed class ColorControlsViewTests
{
    /// <summary>Verifies that typed and untyped assignments share the dependency property and binding root.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task ViewModel_WhenReplaced_PreservesDependencyPropertyAndInterfaceContract()
    {
        var view = new ColorControlsView();
        var first = new ColorControlsViewModel();
        var replacement = new ColorControlsViewModel();
        var context = new object();
        IViewFor untyped = view;
        var initiallyNull = untyped.ViewModel is null;
        view.DataContext = context;
        view.ViewModel = first;
        var typedAssignment = ReferenceEquals(view.GetValue(ColorControlsView.ViewModelProperty), first)
            && ReferenceEquals(view.BindingRoot, first)
            && ReferenceEquals(untyped.ViewModel, first);
        untyped.ViewModel = replacement;
        var untypedAssignment = ReferenceEquals(view.ViewModel, replacement)
            && ReferenceEquals(view.BindingRoot, replacement);
        untyped.ViewModel = null;

        var snapshot = Drawn.Of(initiallyNull, typedAssignment, untypedAssignment, view.GetValue(ColorControlsView.ViewModelProperty) is null, ReferenceEquals(view.DataContext, context));

        await Assert.That(snapshot.First).IsTrue();
        await Assert.That(snapshot.Second).IsTrue();
        await Assert.That(snapshot.Third).IsTrue();
        await Assert.That(snapshot.Fourth).IsTrue();
        await Assert.That(snapshot.Fifth).IsTrue();
    }
}
