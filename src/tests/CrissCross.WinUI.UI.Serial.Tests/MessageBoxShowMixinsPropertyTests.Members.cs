// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>MessageBoxShowMixins</c>.</summary>
public sealed partial class MessageBoxShowMixinsPropertyTests
{
    /// <summary>The listening window is told of each busy change until it stops listening.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListenForBusyAndIsBusyAndStopListening_TellTheListenerUntilItStops() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Select(Gen.Bool, Gen.String[Gen.Char.AlphaNumeric, 0, 4], Gen.Bool, Drawn.Of).Array[1, 5],
            static (_, steps) =>
            {
                var listener = new Listener { Name = $"busy{Guid.NewGuid():N}" };
                var requester = new Requester(listener.Name);
                var told = new List<CallBusyAndMessage>();
                var expected = new List<CallBusyAndMessage>();
                listener.ListenForBusy((call, busy, message) => told.Add(new (call, busy, message)));
                foreach (var (busy, message, withMessage) in steps)
                {
                    if (withMessage)
                    {
                        requester.IsBusy("load", busy, message);
                    }
                    else
                    {
                        requester.IsBusy("load", busy);
                    }

                    expected.Add(new ("load", busy, withMessage ? message : string.Empty));
                }

                listener.StopListening();
                requester.IsBusy("load", true);
                listener.Close();
                return told.SequenceEqual(expected);
            })).IsTrue();

    /// <summary>A custom request reaches the newest handler of the window that was asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ListenForCustomMessages_AnswersWithTheHandler() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<int>(),
            Gen.Enum<CustomMessageBoxResult>(),
            static (_, answer) =>
            {
                var listener = new Listener { Name = $"custom{Guid.NewGuid():N}" };
                var reply = Task.FromResult(answer);
                listener.ListenForCustomMessages(_ => reply);
                var asked = new Requester(listener.Name).MessageBoxShow((CustomMessageBoxRequest)null!);
                listener.StopListening();
                listener.Close();
                return ReferenceEquals(asked, reply);
            })).IsTrue();
}
