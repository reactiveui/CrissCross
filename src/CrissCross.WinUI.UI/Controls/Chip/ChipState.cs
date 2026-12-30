// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The values of a <see cref="Chip"/> that change.</summary>
internal readonly record struct ChipState
{
    /// <summary>Gets the group that shows the chip.</summary>
    internal ChipGroup? Group { get; init; }

    /// <summary>Gets the button that selects the chip.</summary>
    internal ButtonBase? SelectButton { get; init; }

    /// <summary>Gets the button that removes the chip.</summary>
    internal ButtonBase? RemoveButton { get; init; }
}
