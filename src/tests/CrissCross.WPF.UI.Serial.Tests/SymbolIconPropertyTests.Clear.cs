// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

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

/// <summary>Checks the less used members of <c>SymbolIcon</c>.</summary>
public sealed partial class SymbolIconPropertyTests
{
    /// <summary>A subclass can forget the block.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TextBlock_CanBeCleared()
    {
        Forgetful icon = new();
        icon.Clear();
        await Assert.That(icon.Cleared).IsTrue();
    }

    /// <summary>A symbol icon that can forget its block.</summary>
    private sealed class Forgetful : SymbolIcon
    {
        /// <summary>Gets a value indicating whether there is no block.</summary>
        internal bool Cleared => TextBlock is null;

        /// <summary>Forgets the block.</summary>
        internal void Clear() => TextBlock = null;
    }
}
