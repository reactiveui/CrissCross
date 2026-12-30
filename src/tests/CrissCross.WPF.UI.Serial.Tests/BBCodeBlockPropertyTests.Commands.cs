// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Navigation;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks where a followed link goes: to a command, to the outside world or nowhere.</summary>
public sealed partial class BBCodeBlockPropertyTests
{
    /// <summary>The command a block is given.</summary>
    private enum Target
    {
        /// <summary>No command.</summary>
        None = 0,

        /// <summary>A command that runs.</summary>
        Willing = 1,

        /// <summary>A command that refuses.</summary>
        Refusing = 2,

        /// <summary>A routed command handled by the block.</summary>
        Routed = 3,

        /// <summary>A routed command that nothing handles.</summary>
        Unhandled = 4,
    }

    /// <summary>Verifies only safe addresses leave the block, and command links only run a willing command.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task FollowedLinks_GoOnlyWhereAllowed()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            string[] addresses = ["cmd://go", "cmd:", "http://example.org/", "https://example.org/", "mailto:someone@example.org", "ftp://example.org/"];
            Gen.Select(Gen.Int[0, addresses.Length - 1], Gen.Enum<Target>(), Gen.Bool, Gen.Bool, Drawn.Of).Sample(
                (index, target, open, listening) =>
                {
                    var address = addresses[index];
                    var willing = new RecordingCommand(true);
                    var routedRuns = 0;
                    var routed = new RoutedCommand();
                    var block = new BBCodeBlock { OpenExternalLinks = open };
                    _ = block.CommandBindings.Add(new(routed, (_, _) => routedRuns++));
                    block.Command = target switch
                    {
                        Target.Willing => willing,
                        Target.Refusing => new RecordingCommand(false),
                        Target.Routed => routed,
                        Target.Unhandled => new RoutedCommand(),
                        _ => null,
                    };
                    var asked = 0;
                    if (listening)
                    {
                        block.ExternalLinkRequested += (_, _) => asked++;
                    }

                    block.RaiseEvent(new RequestNavigateEventArgs(new(address), null) { RoutedEvent = Hyperlink.RequestNavigateEvent });
                    var command = address.StartsWith("cmd:", StringComparison.Ordinal);
                    var leaves = !command && open && listening && !address.StartsWith("ftp", StringComparison.Ordinal);
                    return asked == (leaves ? 1 : 0)
                        && willing.Sent.Count == (command && target == Target.Willing ? 1 : 0)
                        && routedRuns == (command && target == Target.Routed ? 1 : 0);
                },
                iter: 120,
                threads: 1);
            return true;
        }
    }
}
