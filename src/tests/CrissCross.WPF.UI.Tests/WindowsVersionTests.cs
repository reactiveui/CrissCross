// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Win32;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Win32;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Tests for <c>WindowsVersion</c>.</summary>
public sealed class WindowsVersionTests
{
    /// <summary>The version is the one the runtime reports.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_IsTheRuntimesVersion() =>
        await Assert.That(WindowsVersion.Read()).IsEqualTo(Environment.OSVersion.Version);
}
