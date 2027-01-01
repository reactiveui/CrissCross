// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks the parts of the native automation boundary that run on every system.</summary>
public sealed class WindowsAutomationNativeTests
{
    /// <summary>Checks the native boundary can be loaded on a system without the Windows libraries it calls.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NativeBoundary_CanBeLoadedOnAnySystem() =>
        await Assert.That(static () => RuntimeHelpers.RunClassConstructor(typeof(WindowsAutomationNative).TypeHandle)).ThrowsNothing();

    /// <summary>Checks an array Windows could not make is reported, and one it made is passed on.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [System.Runtime.Versioning.SupportedOSPlatform("windows")]
    public async Task RequireArray_RefusesNoArray()
    {
        await Assert.That(NativeMethods.RequireArray(1)).IsEqualTo(1);
        await Assert.That(static () => NativeMethods.RequireArray(0)).Throws<InvalidOperationException>();
    }
}
