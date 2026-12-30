// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.Tests;
#else
namespace CrissCross.WPF.Tests;
#endif

/// <summary>Properties of the native window style helpers.</summary>
public sealed class NativeMethodsPropertyTests
{
    /// <summary>The extended style bit that lists a window as an application.</summary>
    private const uint ApplicationWindow = 0x00040000U;

    /// <summary>The extended style bit that marks a tool window.</summary>
    private const uint ToolWindow = 0x00000080U;

    /// <summary>Verifies any style gains the tool bit, loses the application bit and keeps every other bit.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ToToolWindowStyle_AnyStyle_ChangesOnlyTheTwoAltTabBits()
    {
        var checkedInputs = 0;
        Gen.UInt.Sample(
            style =>
            {
                _ = Interlocked.Increment(ref checkedInputs);
                var result = NativeMethods.ToToolWindowStyle(style);
                return (result & ToolWindow) != 0
                    && (result & ApplicationWindow) == 0
                    && (result & ~(ToolWindow | ApplicationWindow)) == (style & ~(ToolWindow | ApplicationWindow))
                    && NativeMethods.ToToolWindowStyle(result) == result;
            },
            iter: 1000);

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }
}
