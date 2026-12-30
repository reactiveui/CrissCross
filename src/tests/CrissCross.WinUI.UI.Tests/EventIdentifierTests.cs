// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>EventIdentifier</c>.</summary>
public sealed class EventIdentifierTests
{
    /// <summary>The identifier moves with the clock and tells whether it is the current one.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task EventIdentifier_TellsTheCurrentIdentifier()
    {
        var identifier = new EventIdentifier();
        var next = identifier.GetNext();

        await Assert.That(identifier.IsEqual(next)).IsTrue();
        identifier.Current = next - 1;
        await Assert.That(identifier.IsEqual(next)).IsFalse();
        await Assert.That(identifier.Current).IsEqualTo(next - 1);
    }
}
