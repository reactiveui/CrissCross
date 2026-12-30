// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ReactiveTreeView = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeView;
using ReactiveTreeViewModel = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeViewModel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ReactiveTreeView = CrissCross.WinUI.UI.Controls.ReactiveTreeView;
using ReactiveTreeViewModel = CrissCross.WinUI.UI.Controls.ReactiveTreeViewModel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ReactiveTreeView</c>.</summary>
public sealed partial class ReactiveTreeViewPropertyTests
{
    /// <summary>The binding root is the view model of the tree.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindingRoot_IsTheViewModel() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ReactiveTreeView(),
            Gen.Bool,
            static (tree, set) =>
            {
                var model = set ? new ReactiveTreeViewModel() : null;
                tree.ViewModel = model;
                return ReferenceEquals(tree.BindingRoot, model);
            })).IsTrue();
}
