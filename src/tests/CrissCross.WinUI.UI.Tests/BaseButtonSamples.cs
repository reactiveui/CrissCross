// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Buttons a user would derive from the public button bases.</summary>
internal static class BaseButtonSamples
{
    /// <summary>A button built on the push button base.</summary>
    internal sealed class Push : CommonButtonBase;

    /// <summary>A button built on the repeat button base.</summary>
    internal sealed class Repeat : CommonRepeatButtonBase;

    /// <summary>A button built on the toggle button base.</summary>
    internal sealed class Toggle : CommonToggleButtonBase;
}
