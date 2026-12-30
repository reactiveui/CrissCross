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

/// <summary>Children of <c>ReactiveTreeViewModel</c>.</summary>
public sealed partial class ReactiveTreeViewModelPropertyTests
{
    /// <summary>The children start empty and keep what is added, in order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Children_KeepTheAddedItemsInOrder() =>
        await Assert.That(static () => Gen.String.Array[0, 8].Sample(static names =>
        {
            using ReactiveTreeViewModel model = new();
            var empty = model.Children.Count == 0;
            foreach (var name in names)
            {
                model.Children.Add(new NamedTreeItem(name));
            }

            if (!empty || model.Children.Count != names.Length)
            {
                return false;
            }

            for (var i = 0; i < names.Length; i++)
            {
                if (!Equals(model.Children[i].ViewModel, names[i]))
                {
                    return false;
                }
            }

            return true;
        })).ThrowsNothing();
}
