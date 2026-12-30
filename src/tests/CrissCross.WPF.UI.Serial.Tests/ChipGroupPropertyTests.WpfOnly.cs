// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>ChipGroup</c>.</summary>
public sealed class ChipGroupPropertyTests
{
    /// <summary>A chip group accepts its state being cleared.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GroupState_CanBeCleared()
    {
        var group = new ChipGroup { GroupState = new([new("key", "text")]) };
        group.GroupState = null;
        await Assert.That(group.GroupState is null).IsTrue();
    }
}
