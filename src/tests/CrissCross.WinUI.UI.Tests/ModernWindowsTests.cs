// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks the busy status of a <see cref="ModernWindows"/>.</summary>
public sealed partial class ModernWindowsTests
{
    /// <summary>The status is the text of the latest work that still runs, also after other work has ended.</summary>
    /// <param name="steps">The names of work that starts, or that ends when a minus sign precedes them.</param>
    /// <param name="expected">The expected status.</param>
    /// <returns>The completion of the test.</returns>
    [Test]
    [Arguments("", "")]
    [Arguments("load", "load...")]
    [Arguments("load save", "save...")]
    [Arguments("load save -save", "load...")]
    [Arguments("load save -load", "save...")]
    [Arguments("load save -load print", "print...")]
    [Arguments("load -load", "")]
    [Arguments("-load", "")]
    public async Task GetBusyStatus_IsTheLatestRunningWork(string steps, string expected)
    {
        var calls = new OrderedDictionary<string, string>(StringComparer.Ordinal);
        foreach (var step in steps.Split(' ', StringSplitOptions.RemoveEmptyEntries))
        {
            var name = step.TrimStart('-');
            ModernWindows.UpdateBusyCalls(calls, name, !step.StartsWith('-'), $"{name}...");
        }

        await Assert.That(ModernWindows.GetBusyStatus(calls)).IsEqualTo(expected);
    }

    /// <summary>Work that reports again changes its text and is still counted once.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UpdateBusyCalls_ForRunningWork_ChangesTheText()
    {
        var calls = new OrderedDictionary<string, string>(StringComparer.Ordinal);
        ModernWindows.UpdateBusyCalls(calls, "load", true, "starting");
        ModernWindows.UpdateBusyCalls(calls, "load", true, "finishing");

        await Assert.That(ModernWindows.GetBusyStatus(calls)).IsEqualTo("finishing");

        ModernWindows.UpdateBusyCalls(calls, "load", false, string.Empty);
        await Assert.That(calls).IsEmpty();
    }
}
