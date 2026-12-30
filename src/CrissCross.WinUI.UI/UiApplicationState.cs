// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#else
namespace CrissCross.WinUI.UI;
#endif

/// <summary>The values of <see cref="UiApplication"/> that change.</summary>
internal readonly record struct UiApplicationState
{
    /// <summary>Gets the resources used when there is no application, or null before the first use.</summary>
    internal ResourceDictionary? Resources { get; init; }

    /// <summary>Gets the window chosen as the main one, or null to use the first registered window.</summary>
    internal Window? MainWindow { get; init; }
}
