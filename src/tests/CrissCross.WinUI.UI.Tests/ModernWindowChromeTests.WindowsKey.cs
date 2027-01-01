// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Windows.System;
using Windows.UI.Core;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how the window chrome reads the Windows keys.</summary>
public sealed partial class ModernWindowChromeTests
{
    /// <summary>Either Windows key counts as held, and a key that is only locked does not.</summary>
    /// <param name="left">The state of the left key.</param>
    /// <param name="right">The state of the right key.</param>
    /// <param name="expected">Whether a Windows key is down.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments(CoreVirtualKeyStates.None, CoreVirtualKeyStates.None, false)]
    [Arguments(CoreVirtualKeyStates.Locked, CoreVirtualKeyStates.Locked, false)]
    [Arguments(CoreVirtualKeyStates.Down, CoreVirtualKeyStates.None, true)]
    [Arguments(CoreVirtualKeyStates.None, CoreVirtualKeyStates.Down, true)]
    public async Task IsWindowsKeyDown_ReadsBothKeys(CoreVirtualKeyStates left, CoreVirtualKeyStates right, bool expected) =>
        await Assert.That(ModernWindowChrome.IsWindowsKeyDown(key => key == VirtualKey.LeftWindows ? left : right)).IsEqualTo(expected);
}
