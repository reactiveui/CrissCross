// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
#else
using CrissCross.WPF.UI;
#endif
using MessageBoxButton = System.Windows.MessageBoxButton;
using MessageBoxResult = System.Windows.MessageBoxResult;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>MessageBoxShowMixins</c>.</summary>
public sealed class MessageBoxShowMixinsPropertyTests
{
    /// <summary>The number of windows sharing a name.</summary>
    private const int Windows = 3;

    /// <summary>The number of things a step may do: listen, close or stop listening.</summary>
    private const int Actions = 3;

    /// <summary>The step that stops listening.</summary>
    private const int Stop = 2;

    /// <summary>The longest run of openings and closings tried.</summary>
    private const int LongestRun = 8;

    /// <summary>Verifies each window's newest listener receives its requests.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_ReachesTheWindowsListener()
    {
        var listener = new Listener { Name = $"window{Guid.NewGuid():N}" };
        var requester = new Requester(listener.Name);
        List<StandardMessageBoxRequest> requests = [];
        listener.ListenForMessages(static _ => Task.FromResult(MessageBoxResult.No));
        listener.ListenForMessages(request =>
        {
            requests.Add(request);
            return Task.FromResult(MessageBoxResult.Yes);
        });
        var answers = await requester.MessageBoxShow("a") == MessageBoxResult.Yes
            && await requester.MessageBoxShow("b", "t") == MessageBoxResult.Yes
            && await requester.MessageBoxShow("c", "t", MessageBoxButton.YesNo) == MessageBoxResult.Yes;
        var custom = 0;
        listener.ListenForCustomMessages(static _ => Task.FromResult(CustomMessageBoxResult.None));
        listener.ListenForCustomMessages(_ =>
        {
            custom++;
            return Task.FromResult(CustomMessageBoxResult.None);
        });
        _ = await requester.MessageBoxShow((CustomMessageBoxRequest)null!);
        const int Requests = 3;
        await Assert.That(answers && custom == 1 && requests.Count == Requests
            && requests[0].Equals(new("a", string.Empty, MessageBoxButton.OK))
            && requests[1].Equals(new("b", "t", MessageBoxButton.OK))
            && requests[^1].Equals(new("c", "t", MessageBoxButton.YesNo))).IsTrue();
    }

    /// <summary>Verifies requests without a listener or an owner are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_WithoutAListener_Throws()
    {
        Gen.String.Sample(static owner =>
        {
            var requester = new Requester(string.IsNullOrWhiteSpace(owner) ? owner : $"nobody{owner}");
            try
            {
                _ = requester.MessageBoxShow("a").IsCompleted;
                return false;
            }
            catch (InvalidOperationException)
            {
                return !string.IsNullOrWhiteSpace(owner);
            }
            catch (ArgumentException)
            {
                return string.IsNullOrWhiteSpace(owner);
            }
        });
        await Assert.That(static () => new Requester("nobody").MessageBoxShow((CustomMessageBoxRequest)null!))
            .Throws<InvalidOperationException>();
    }

    /// <summary>Verifies busy reports are accepted and listening is ignored for objects outside the tree.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Busy_IsAccepted()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var listener = new Listener();
            listener.ListenForBusy(static (_, _, _) => { });
            var requester = new Requester("busy");
            requester.IsBusy("call", true);
            requester.IsBusy("call", false, "done");
            new PlainListener().ListenForMessages(static _ => Task.FromResult(MessageBoxResult.None));
            new PlainListener().ListenForCustomMessages(static _ => Task.FromResult(CustomMessageBoxResult.None));
            return true;
        }
    }

    /// <summary>Verifies a listener no window shows stops hearing about work when told to.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task StopListening_RemovesAListenerWithNoWindow()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Bool.Array[1, LongestRun].Sample(
                static steps =>
                {
                    PlainListener listener = new();
                    var requester = new Requester("busy");
                    var heard = 0;
                    var listening = false;
                    var expected = 0;
                    foreach (var listen in steps)
                    {
                        if (listen)
                        {
                            listener.ListenForBusy((_, _, _) => heard++);
                        }
                        else
                        {
                            listener.StopListening();
                        }

                        listening = listen;
                        requester.IsBusy("call", true);
                        expected += listening ? 1 : 0;
                        if (heard != expected)
                        {
                            return false;
                        }
                    }

                    listener.StopListening();
                    return true;
                },
                threads: 1);
            return true;
        }
    }

    /// <summary>Verifies the newest listener of the open windows with a name answers, and closed windows are forgotten.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Listeners_FollowTheirWindows() =>
        await Assert.That(AnswerInTurn()).IsTrue();

    /// <summary>A listener that gives no task answers nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_AnswersNoneWhenTheListenerGivesNoTask()
    {
        var listener = new Listener { Name = $"quiet{Guid.NewGuid():N}" };
        var requester = new Requester(listener.Name);
        listener.ListenForMessages(static _ => null!);
        listener.ListenForCustomMessages(static _ => null!);
        await Assert.That(await requester.MessageBoxShow("a") == MessageBoxResult.None
            && await requester.MessageBoxShow((CustomMessageBoxRequest)null!) == CustomMessageBoxResult.None).IsTrue();
    }

    /// <summary>A busy report without any handler is dropped.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ReportBusy_WithoutAHandler_DoesNothing() =>
        await Assert.That(static () => MessageBoxShowMixins.ReportBusy([], "call", true, "message")).ThrowsNothing();

    /// <summary>A sender reaches its own window past newer listeners, and a listener that stops is not asked again.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task MessageBoxShow_PassesOverOtherWindowsAndForgetsAStoppedListener()
    {
        await Assert.That(await HoldsAsync()).IsTrue();

        static async Task<bool> HoldsAsync()
        {
            var older = new Listener { Name = $"older{Guid.NewGuid():N}" };
            var newer = new Listener { Name = $"newer{Guid.NewGuid():N}" };
            older.ListenForCustomMessages(static _ => Task.FromResult(CustomMessageBoxResult.Custom0));
            newer.ListenForCustomMessages(static _ => Task.FromResult(CustomMessageBoxResult.Custom1));
            var requester = new Requester(older.Name);
            var answer = await requester.MessageBoxShow((CustomMessageBoxRequest)null!);
            older.StopListening();
            newer.StopListening();
            try
            {
                _ = await requester.MessageBoxShow((CustomMessageBoxRequest)null!);
                return false;
            }
            catch (InvalidOperationException)
            {
                return answer == CustomMessageBoxResult.Custom0;
            }
        }
    }

    /// <summary>Drives listeners and checks the newest open one answers.</summary>
    /// <returns>True; a failure throws.</returns>
    private static bool AnswerInTurn()
    {
        Gen.Select(Gen.Int[0, Windows - 1], Gen.Int[0, Actions - 1], Drawn.Of).Array[1, LongestRun].Sample(
            static steps =>
            {
                var name = $"window{Guid.NewGuid():N}";
                var requester = new Requester(name);
                var windows = new Listener?[Windows];
                List<int> order = [];
                var answered = -1;
                foreach (var (index, action) in steps)
                {
                    if (action == Stop)
                    {
                        windows[index]?.StopListening();
                        _ = order.Remove(index);
                    }
                    else if (action == Stop - 1)
                    {
                        windows[index]?.Close();
                        windows[index] = null;
                        _ = order.Remove(index);
                    }
                    else
                    {
                        var window = windows[index] ??= new Listener { Name = name };
                        window.ListenForMessages(_ =>
                        {
                            answered = index;
                            return Task.FromResult(MessageBoxResult.OK);
                        });
                        _ = order.Remove(index);
                        order.Add(index);
                    }

                    answered = -1;
                    var refused = false;
                    try
                    {
                        _ = requester.MessageBoxShow("a").IsCompleted;
                    }
                    catch (InvalidOperationException)
                    {
                        refused = true;
                    }

                    if (order.Count == 0 ? !refused : refused || answered != order[^1])
                    {
                        throw new InvalidOperationException($"Window {answered} answered; open and newest last: {string.Join(',', order)}.");
                    }
                }

                foreach (var window in windows)
                {
                    window?.Close();
                }
            },
            iter: 40,
            threads: 1);
        return true;
    }

    /// <summary>A window that listens for messages.</summary>
    private sealed class Listener : Window, IListenForMessages;

    /// <summary>A listener that is not part of the tree.</summary>
    private sealed class PlainListener : IListenForMessages
    {
        /// <inheritdoc/>
        public string Name { get; set; } = string.Empty;
    }

    /// <summary>A sender of messages.</summary>
    /// <param name="Owner">The window name.</param>
    private sealed record Requester(string Owner) : ICanShowMessages;
}
