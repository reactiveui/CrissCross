// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>ReactiveTreeViewModel</c>.</summary>
public sealed partial class ReactiveTreeViewModelPropertyTests
{
    /// <summary>The roots of the tree are kept in the order they were added.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Children_KeepTheOrder() =>
        await Assert.That(PropertyCheck.Holds(
            Gen.String.Array[0, 8],
            static names =>
            {
                using var model = new ReactiveTreeViewModel();
                var items = Array.ConvertAll(names, static name => new TestTreeItem(name));
                foreach (var item in items)
                {
                    model.Children.Add(item);
                }

                return model.Children.SequenceEqual(items);
            })).IsGreaterThan(0);
}
