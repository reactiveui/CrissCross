// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a <see cref="HandlerList{T}"/> releases.</summary>
public sealed class HandlerListTests
{
    /// <summary>A release for a host that is not registered is not kept.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task SetRelease_ForAnUnknownHost_IsIgnored()
    {
        var handlers = new HandlerList<Action>();
        var host = new object();
        var released = 0;

        handlers.SetRelease(host, () => released++);
        _ = handlers.Set(host, static () => { });
        handlers.Remove(host);

        await Assert.That(released).IsEqualTo(0);
    }
}
