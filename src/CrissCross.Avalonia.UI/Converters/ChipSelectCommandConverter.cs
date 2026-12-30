// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using Avalonia.Data.Converters;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Converters;
#else
namespace CrissCross.Avalonia.UI.Converters;
#endif

/// <summary>Chooses the command that selects a chip from the chip's command, the group's command and the group's selection mode.</summary>
internal sealed class ChipSelectCommandConverter : IMultiValueConverter
{
    /// <summary>Gets the shared instance.</summary>
    public static ChipSelectCommandConverter Instance { get; } = new();

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object? Convert(IList<object?> values, Type targetType, object? parameter, CultureInfo culture) =>
        ChipCommands.Select(
            values[0] as ICommand,
            values[1] as ICommand,
            values[2] is ChipGroupSelectionMode mode ? mode : ChipGroupSelectionMode.None);
}
