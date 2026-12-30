// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;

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

/// <summary>A tracked object configured by attributes.</summary>
[DebuggerDisplay("AttributedModel: {Key}")]
public sealed class AttributedModel
{
    /// <summary>The value restored when nothing is saved.</summary>
    internal const int DefaultHeight = 7;

    /// <summary>Raised to save the settings.</summary>
    [PersistOn]
    public event EventHandler? Saved;

    /// <summary>Raised to stop tracking.</summary>
    [StopTrackingOn]
    public event EventHandler? Retired;

    /// <summary>Gets or sets the identity.</summary>
    [TrackingId]
    public string Key { get; set; } = "attributed";

    /// <summary>Gets or sets a number with a default.</summary>
    [Trackable]
    [DefaultValue(DefaultHeight)]
    public int Height { get; set; }

    /// <summary>Gets or sets a number without a default.</summary>
    [Trackable]
    public int Depth { get; set; }

    /// <summary>Raises <see cref="Saved"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseSaved() => Saved?.Invoke(this, EventArgs.Empty);

    /// <summary>Raises <see cref="Retired"/>.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal void RaiseRetired() => Retired?.Invoke(this, EventArgs.Empty);
}
