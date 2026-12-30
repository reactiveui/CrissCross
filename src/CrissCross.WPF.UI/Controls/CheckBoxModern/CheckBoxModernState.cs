// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="LastFontSize">Remembers the label font size so it can be restored when automatic sizing is turned off.</param>
/// <param name="StartedTime">Records whether a delayed disabled-state change is pending.</param>
/// <param name="CommandSubscription">The subscription to the command's answers made by the last load.</param>
internal readonly record struct CheckBoxModernState(
    double LastFontSize,
    bool StartedTime,
    IDisposable? CommandSubscription);
