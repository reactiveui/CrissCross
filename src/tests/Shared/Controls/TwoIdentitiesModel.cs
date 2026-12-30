// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration.Attributes;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration.Attributes;

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration.Attributes;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration.Attributes;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A tracked object with two identities, which is not allowed.</summary>
[DebuggerDisplay("TwoIdentitiesModel: {First}")]
public sealed class TwoIdentitiesModel
{
    /// <summary>Gets or sets the first identity.</summary>
    [TrackingId]
    public string First { get; set; } = string.Empty;

    /// <summary>Gets or sets the second identity.</summary>
    [TrackingId]
    public string Second { get; set; } = string.Empty;
}
