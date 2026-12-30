// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <c>MessageBoxShowMixins</c> with windows that listen.</summary>
/// <remarks>The handlers are kept for the whole app, so these tests run one at a time.</remarks>
public sealed partial class MessageBoxShowMixinsTests
{
    /// <summary>The listener of the requested name answers, and nobody answers once it stops.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_ReachesTheListenerUntilItStops()
    {
        var check = static async () =>
        {
            var listener = new Listener { Name = $"shown{Guid.NewGuid():N}" };
            var requester = new Requester(listener.Name);
            try
            {
                listener.ListenForMessages(static request => Task.FromResult(
                    string.Equals(request.Message, "text", StringComparison.Ordinal) ? MessageBoxResult.Yes : MessageBoxResult.No));
                listener.ListenForCustomMessages(static _ => Task.FromResult(CustomMessageBoxResult.Custom1));

                var answered = await requester.MessageBoxShow("text") == MessageBoxResult.Yes
                    && await requester.MessageBoxShow("other", "title") == MessageBoxResult.No
                    && await requester.MessageBoxShow((CustomMessageBoxRequest)null!) == CustomMessageBoxResult.Custom1;
                listener.StopListening();
                try
                {
                    _ = await requester.MessageBoxShow("text");
                    return false;
                }
                catch (InvalidOperationException)
                {
                    return answered;
                }
            }
            finally
            {
                listener.StopListening();
                listener.Close();
            }
        };
        await Assert.That(await check()).IsTrue();
    }

    /// <summary>A window that listens.</summary>
    private sealed class Listener : Window, IListenForMessages
    {
        /// <inheritdoc />
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>A sender of messages.</summary>
    /// <param name="Owner">The name of the listener.</param>
    private sealed record Requester(string Owner) : ICanShowMessages;
}
