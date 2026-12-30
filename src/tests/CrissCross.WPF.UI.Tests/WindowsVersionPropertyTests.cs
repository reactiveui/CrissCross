// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Win32;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Win32;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Property tests for <c>WindowsVersion</c>.</summary>
public sealed class WindowsVersionPropertyTests
{
    /// <summary>The oldest Windows that .NET runs on.</summary>
    private const int OldestMajor = 10;

    /// <summary>Every read gives the same version, which is at least Windows 10.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Read_IsStable() =>
        await Assert.That(static () => Gen.Int[0, 100].Sample(static _ =>
        {
            var version = WindowsVersion.Read();
            return version == WindowsVersion.Read() && version.Major >= OldestMajor;
        })).ThrowsNothing();
}
