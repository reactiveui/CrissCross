// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A tracked object that adjusts its own configuration.</summary>
public sealed class SelfConfiguringModel : TrackedModel, ITrackingAware
{
    /// <summary>The storage name the object adds.</summary>
    internal const string OwnName = "own";

    /// <inheritdoc/>
    public void ConfigureTracking(TrackingConfiguration configuration) =>
        _ = configuration.Property<SelfConfiguringModel, int>(OwnName, static model => model.Width, static (model, value) => model.Width = value);
}
