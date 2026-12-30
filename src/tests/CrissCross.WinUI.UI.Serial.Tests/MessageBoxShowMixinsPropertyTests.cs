// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks who <c>MessageBoxShowMixins</c> asks after any run of listening and stopping.</summary>
public sealed partial class MessageBoxShowMixinsPropertyTests
{
    /// <summary>The number of listeners.</summary>
    private const int Listeners = 3;

    /// <summary>The longest run of steps tried.</summary>
    private const int LongestRun = 8;

    /// <summary>The number of runs, each of which makes windows.</summary>
    private const int Runs = 20;

    /// <summary>Verifies each name is answered by the newest handler of its listener, and by none after it stops.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_AsksTheNewestHandlerOfTheName() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, Listeners - 1], Gen.Bool, Drawn.Of).Array[1, LongestRun].Sample(
                static steps =>
                {
                    var listeners = new Listener[Listeners];
                    for (var i = 0; i < Listeners; i++)
                    {
                        listeners[i] = new() { Name = $"listener{Guid.NewGuid():N}" };
                    }

                    var model = new int?[Listeners];
                    var answered = -1;
                    var right = true;
                    for (var step = 0; step < steps.Length; step++)
                    {
                        var (index, listen) = steps[step];
                        if (listen)
                        {
                            var tag = step;
                            listeners[index].ListenForMessages(_ =>
                            {
                                answered = tag;
                                return Task.FromResult(MessageBoxResult.OK);
                            });
                            model[index] = tag;
                        }
                        else
                        {
                            listeners[index].StopListening();
                            model[index] = null;
                        }

                        for (var i = 0; i < Listeners; i++)
                        {
                            answered = -1;
                            try
                            {
                                _ = new Requester(listeners[i].Name).MessageBoxShow("text").IsCompleted;
                            }
                            catch (InvalidOperationException)
                            {
                                answered = -1;
                            }

                            right &= answered == (model[i] ?? -1);
                        }
                    }

                    foreach (var listener in listeners)
                    {
                        listener.StopListening();
                        listener.Close();
                    }

                    return right;
                },
                iter: Runs,
                threads: 1)).ThrowsNothing();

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
