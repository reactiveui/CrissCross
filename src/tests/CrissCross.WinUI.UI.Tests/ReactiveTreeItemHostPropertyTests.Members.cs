// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using ReactiveTreeItemHost = CrissCross.Reactive.WinUI.UI.Controls.ReactiveTreeItemHost;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ReactiveTreeItemHost = CrissCross.WinUI.UI.Controls.ReactiveTreeItemHost;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>ReactiveTreeItemHost</c>.</summary>
public sealed partial class ReactiveTreeItemHostPropertyTests
{
    /// <summary>The item is kept in its dependency property.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ItemProperty_HoldsTheItem() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ReactiveTreeItemHost(),
            Gen.String.Null(),
            static (host, name) =>
            {
                var item = name is null ? null : new TestTreeItem(name);
                host.Item = item;
                return ReferenceEquals(host.GetValue(ReactiveTreeItemHost.ItemProperty), item);
            })).IsTrue();
}
