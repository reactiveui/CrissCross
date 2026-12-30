// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using CsCheck;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Markup;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Markup;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>HyperlinkButton</c>.</summary>
public sealed partial class HyperlinkButtonPropertyTests
{
    /// <summary>Addresses a link may hold, and what the shell is asked to start for each, or null for nothing.</summary>
    private static readonly Drawn<string, string?>[] Addresses =
    [
        Drawn.Of<string, string?>(string.Empty, null),
        Drawn.Of<string, string?>("not an address", null),
        Drawn.Of<string, string?>("https://example.test", "https://example.test/"),
        Drawn.Of<string, string?>("mailto:someone@example.test", "mailto:someone@example.test"),
    ];

    /// <summary>Verifies a clicked link hands its address to the shell, and nothing without a usable address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task HyperlinkButton_HandsTheAddressToTheShell()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            Gen.Select(Gen.Int[0, Addresses.Length - 1], Gen.Bool, Drawn.Of).Sample(
                static (index, fails) =>
                {
                    var (address, started) = Addresses[index];
                    List<ProcessStartInfo> asked = [];
                    HyperlinkButton.Open(
                        address,
                        info =>
                        {
                            asked.Add(info);
                            if (fails)
                            {
                                throw new InvalidOperationException("No program.");
                            }
                        });
                    return started is null
                        ? asked.Count == 0
                        : asked.Count == 1 && asked[0].UseShellExecute && asked[0].FileName == started;
                },
                threads: 1);
            return true;
        }
    }
}
