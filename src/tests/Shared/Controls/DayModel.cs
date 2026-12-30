// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVE_SHIM

namespace CrissCross.Reactive.WinUI.UI.Tests;
#elif CRISSCROSS_WINUI

namespace CrissCross.WinUI.UI.Tests;
#elif REACTIVE_SHIM

namespace CrissCross.Reactive.WPF.UI.Tests;
#else

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>A tracked object holding a type that is not one of the simple values.</summary>
[System.Diagnostics.DebuggerDisplay("DayModel: {Day}")]
public sealed class DayModel
{
    /// <summary>Gets or sets the day.</summary>
    internal DayOfWeek? Day { get; set; }
}
