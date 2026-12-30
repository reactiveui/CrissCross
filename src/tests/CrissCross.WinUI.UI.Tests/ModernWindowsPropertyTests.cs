// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks properties of the busy status that the modern windows share.</summary>
public sealed class ModernWindowsPropertyTests
{
    /// <summary>After any reports, the running work is exactly the work whose last report said it runs.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task UpdateBusyCalls_KeepsTheRunningWork()
    {
        Gen.Select(Gen.Int[0, 3], Gen.Bool, Drawn.Of).Array[0, 30].Sample(static reports =>
        {
            var calls = new OrderedDictionary<string, string>(StringComparer.Ordinal);
            var running = new HashSet<string>(StringComparer.Ordinal);
            foreach (var (call, busy) in reports)
            {
                var name = call.ToString(System.Globalization.CultureInfo.InvariantCulture);
                ModernWindows.UpdateBusyCalls(calls, name, busy, name);
                _ = busy ? running.Add(name) : running.Remove(name);
            }

            var status = ModernWindows.GetBusyStatus(calls);
            return running.SetEquals(calls.Keys) && (running.Count == 0 ? status.Length == 0 : running.Contains(status));
        });

        await Task.CompletedTask;
    }
}
