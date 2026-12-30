// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;
using CrissCross.Reactive.WinUI.UI.Configuration.Attributes;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Configuration;
using CrissCross.WinUI.UI.Configuration.Attributes;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Settings that choose their own store name.</summary>
/// <param name="id">The identifier.</param>
[System.Diagnostics.DebuggerDisplay("TestAwareSettings: {Id}")]
public sealed class TestAwareSettings(string id) : TestSettings(id), ITrackingAware
{
    /// <summary>The start of the store name.</summary>
    internal const string Prefix = "aware";

    /// <summary>Gets or sets a saved value of its own. A derived type needs a marked member of its own to be generated.</summary>
    [Trackable]
    public int Extra { get; set; }

    /// <inheritdoc />
    public void ConfigureTracking(TrackingConfiguration configuration) =>
        _ = configuration.Id(static target => ((TestAwareSettings)target).Id, Prefix, false);
}
