// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks what a modern window publishes about its running work.</summary>
public sealed partial class ModernWindowsTests
{
    /// <summary>Each report publishes whether work runs and the text of the latest work.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task ReportBusy_PublishesTheVisibilityAndTheText()
    {
        var seen = new List<string>();
        var calls = new OrderedDictionary<string, string>(StringComparer.Ordinal);
        using var activated = new Signal<Unit>();
        using var deactivated = new Signal<Unit>();
        var resources = new ModernWindowResources(activated, deactivated, new(1), new(1), activated);
        using var text = resources.BusyStatusText;
        using var visibility = resources.BusyVisibility;
        using var textSubscription = text.Subscribe(seen.Add);
        using var visibilitySubscription = visibility.Subscribe(value => seen.Add(value == Visibility.Visible ? "shown" : "hidden"));

        ModernWindows.ReportBusy(calls, resources, "load", true, "Loading");
        ModernWindows.ReportBusy(calls, resources, "load", false, string.Empty);

        await Assert.That(string.Join('|', seen)).IsEqualTo("shown|Loading|hidden|");
    }
}
