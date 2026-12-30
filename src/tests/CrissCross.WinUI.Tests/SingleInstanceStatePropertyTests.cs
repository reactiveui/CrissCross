// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Threading;
using CsCheck;
using Microsoft.UI.Xaml;
using Windows.Foundation;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI;
#else
using CrissCross.WinUI;
#endif

namespace CrissCross.WinUI.Tests;

/// <summary>Checks the value that holds a claim on the primary instance.</summary>
/// <remarks>A window only comes from a native UI thread, so these sequences leave it empty.</remarks>
public sealed class SingleInstanceStatePropertyTests
{
    /// <summary>The longest sequence of changes.</summary>
    private const int MaximumSteps = 10;

    /// <summary>Checks a new handler leaves the claim alone and never changes an earlier value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Changes_KeepTheClaim()
    {
        using var claim = new EventWaitHandle(false, EventResetMode.AutoReset);

        await Assert.That(() => Gen.Bool.Array[0, MaximumSteps].Sample(changes =>
        {
            SingleInstanceState state = new(claim, null, null, null);
            TypedEventHandler<object, WindowEventArgs>? held = null;
            foreach (var change in changes)
            {
                var earlier = state;
                TypedEventHandler<object, WindowEventArgs>? next = change ? static (_, _) => { } : null;
                state = state with { ClosedHandler = next };
                if (!ReferenceEquals(earlier.ClosedHandler, held) || state != new SingleInstanceState(claim, null, next, null))
                {
                    return false;
                }

                held = next;
            }

            return true;
        })).ThrowsNothing();
    }
}
