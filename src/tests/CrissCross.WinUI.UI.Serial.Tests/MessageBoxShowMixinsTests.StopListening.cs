// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks that <c>MessageBoxShowMixins</c> removes the handlers of an object that no window shows.</summary>
/// <remarks>The handlers are kept for the whole app, so these tests run one at a time.</remarks>
public sealed partial class MessageBoxShowMixinsTests
{
    /// <summary>A busy handler of a listener with no window is called until the listener stops.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task StopListening_RemovesTheBusyHandler()
    {
        var listener = new UnshownListener();
        var requester = new UnshownRequester();
        var calls = 0;
        listener.ListenForBusy((_, _, _) => calls++);

        requester.IsBusy("load", true);
        listener.StopListening();
        requester.IsBusy("load", false);

        await Assert.That(calls).IsEqualTo(1);
    }

    /// <summary>A listener that is not an element.</summary>
    private sealed class UnshownListener : IListenForMessages
    {
        /// <inheritdoc />
        public string Name { get; set; } = nameof(UnshownListener);
    }

    /// <summary>A view model that asks the unshown listener for messages.</summary>
    private sealed class UnshownRequester : ICanShowMessages
    {
        /// <inheritdoc />
        public string Owner => nameof(UnshownListener);
    }
}
