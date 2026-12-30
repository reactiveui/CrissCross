// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>PageRegistrations</c> against a model of one registration.</summary>
public sealed class PageRegistrationsPropertyTests
{
    /// <summary>Unregistering says whether the page was registered, and the registration is then gone.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Unregister_SaysWhetherThePageWasRegistered() =>
        await Assert.That(static () => Gen.Bool.Array[1, 12].Sample(
            static registers =>
            {
                _ = PageRegistrations.Unregister(typeof(OwnPage));
                var registered = false;
                foreach (var register in registers)
                {
                    if (register)
                    {
                        PageRegistrations.Register(static _ => new OwnPage());
                        registered = true;
                        continue;
                    }

                    if (PageRegistrations.Unregister(typeof(OwnPage)) != registered)
                    {
                        return false;
                    }

                    registered = false;
                }

                return true;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>A page that only this test registers.</summary>
    private sealed class OwnPage
    {
        /// <summary>Gets the name of the page.</summary>
        internal string Name { get; init; } = nameof(OwnPage);
    }
}
