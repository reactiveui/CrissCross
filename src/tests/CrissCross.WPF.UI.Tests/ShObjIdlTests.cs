// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Media;
using CsCheck;
using SystemBorder = System.Windows.Controls.Border;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Animations;
using CrissCross.Reactive.WPF.UI.Interop;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Animations;
using CrissCross.WPF.UI.Interop;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the calls <c>ShObjIdl</c> makes without a taskbar.</summary>
public sealed class ShObjIdlTests
{
    /// <summary>The result of Windows when there is no such interface.</summary>
    private const int NoInterface = unchecked((int)0x80004002);

    /// <summary>Without a taskbar list nothing is called.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Use_WithoutATaskbarList_CallsNothing()
    {
        var calls = 0;

        var used = ShObjIdl.Use(null, 0, (_, _) => calls++);

        await Assert.That(used).IsFalse();
        await Assert.That(calls).IsEqualTo(0);
    }

    /// <summary>A missing interface is an answer, not a failure.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HasTaskbarInterface_WithoutTheInterface_IsFalse() =>
        await Assert.That(ShObjIdl.HasTaskbarInterface(NoInterface)).IsFalse();

    /// <summary>An amount past the total is cut to the total.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BoundProgress_PastTheTotal_IsTheTotal()
    {
        const int total = 2;
        BoundedProgress expected = new(ShObjIdl.ProgressFlag.TBPF_NORMAL, total, total);

        await Assert.That(ShObjIdl.BoundProgress(ShObjIdl.ProgressFlag.TBPF_NORMAL, total + 1, total)).IsEqualTo(expected);
    }
}
