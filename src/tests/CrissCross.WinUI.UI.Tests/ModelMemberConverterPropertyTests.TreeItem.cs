// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using ModelMemberConverter = CrissCross.Reactive.WinUI.UI.Converters.ModelMemberConverter;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using ModelMemberConverter = CrissCross.WinUI.UI.Converters.ModelMemberConverter;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the members that <c>ModelMemberConverter</c> reads from a tree item.</summary>
public sealed partial class ModelMemberConverterPropertyTests
{
    /// <summary>Only the children of a tree item are read.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_OfATreeItem_GivesOnlyItsChildren()
    {
        var item = new NamedTreeItem("item");

        await Assert.That(ModelMemberConverter.Read(item, "Children")).IsSameReferenceAs(item.Children.Items);
        await Assert.That(ModelMemberConverter.Read(item, "IsSelected")).IsNull();
    }
}
