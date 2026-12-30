// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="WindowsNativeProvider"/>.</summary>
public sealed class WindowsNativeProviderPropertyTests
{
    /// <summary>Checks an object that is not a wrapped host passes both ways as itself.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OrdinaryObjects_PassThrough() =>
        await Assert.That(static () => Gen.String.Sample(static text =>
            ReferenceEquals(WindowsNativeProvider.Unwrap(text), text)
            && ReferenceEquals(WindowsNativeProvider.Native<string>(text), text)
            && ReferenceEquals(WindowsNativeProvider.Public<string>(text), text))).ThrowsNothing();
}
