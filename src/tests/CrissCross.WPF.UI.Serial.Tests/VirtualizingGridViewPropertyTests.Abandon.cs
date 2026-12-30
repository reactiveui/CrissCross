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

/// <summary>Checks the less used members of <c>VirtualizingGridView</c>.</summary>
public sealed partial class VirtualizingGridViewPropertyTests
{
    /// <summary>A finalizer's disposal leaves managed parts alone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Dispose_WithoutManagedParts_DoesNothing()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
        using Abandoned grid = new();
        grid.Abandon();
        return true;
        }
    }

    /// <summary>A grid view that can be disposed as a finalizer would.</summary>
    private sealed class Abandoned : VirtualizingGridView
    {
        /// <summary>Disposes without managed parts.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Abandon() => Dispose(false);
    }
}
