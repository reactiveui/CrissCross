// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Windows.System;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="RatingControl"/> that change.</summary>
internal readonly record struct RatingControlState
{
    /// <summary>Gets the panel that holds the stars.</summary>
    internal Panel? StarsContainer { get; init; }

    /// <summary>Gets the rating of the last change event.</summary>
    internal double LastValue { get; init; }
}
