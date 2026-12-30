// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using NavigatedEventArgs = CrissCross.Reactive.WinUI.UI.Controls.NavigatedEventArgs;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigatedEventArgs = CrissCross.WinUI.UI.Controls.NavigatedEventArgs;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NavigatedEventArgs</c>.</summary>
public sealed class NavigatedEventArgsPropertyTests
{
    /// <summary>The arguments carry the page they were made for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Page_IsThePageNavigatedTo() =>
        await Assert.That(static () => Gen.String.Sample(
                static page => ReferenceEquals(new NavigatedEventArgs { Page = page }.Page, page),
                iter: 10,
                threads: 1)).ThrowsNothing();
}
