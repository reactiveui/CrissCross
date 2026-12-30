// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>The binding root of the tree.</summary>
public sealed partial class ReactiveTreeViewPropertyTests
{
    /// <summary>Binding starts from the view model the tree holds.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BindingRoot_IsTheViewModel()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Sample(
                static set =>
                {
                    ReactiveTreeView tree = new();
                    var model = set ? new ReactiveTreeViewModel() : null;
                    tree.ViewModel = model;
                    return ReferenceEquals(tree.BindingRoot, model) && model?.Children.Count is null or 0;
                },
                threads: 1,
                iter: 6);
            return true;
        }
    }
}
