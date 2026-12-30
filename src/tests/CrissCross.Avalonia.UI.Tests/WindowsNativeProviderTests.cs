// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Tests for <see cref="WindowsNativeProvider"/>.</summary>
public sealed class WindowsNativeProviderTests
{
    /// <summary>Checks an object the provider did not give is refused, and nothing stays nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Public_RefusesAForeignObject()
    {
        await Assert.That(static () => WindowsNativeProvider.Public<IWindowsTextRangeProvider>(new())).Throws<ArgumentException>();
        await Assert.That(WindowsNativeProvider.Native<string>(null)).IsNull();
    }
}
