// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ReactiveTreeView</c>.</summary>
#if CRISSCROSS_WINUI
public sealed class ReactiveTreeViewPropertyTests
#else
public sealed partial class ReactiveTreeViewPropertyTests
#endif
{
    /// <summary>Verifies ViewModel reads the same as its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_AgreesWithItsDependencyProperty() =>
        await Assert.That(await UiProperty.Agrees(
            static () => new ReactiveTreeView(),
            ReactiveTreeView.ViewModelProperty,
            static owner => owner.ViewModel)).IsTrue();

    /// <summary>A tree view takes its view model through the plain interface, and the locator makes one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_IsTakenThroughThePlainInterface()
    {
        using var model = new ReactiveTreeViewModel();
        var tree = new ReactiveTreeView();
        IViewFor view = tree;
        view.ViewModel = model;
        var made = Splat.AppLocator.Current.GetService<IViewFor<ReactiveTreeViewModel>>();
        await Assert.That(ReferenceEquals(view.ViewModel, model) && made is ReactiveTreeView).IsTrue();
    }
}
