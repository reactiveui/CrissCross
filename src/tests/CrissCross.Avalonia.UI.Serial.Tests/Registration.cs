// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Drives a property through its registration and its accessor.</summary>
internal static class Registration
{
    /// <summary>The least number a value is chosen by.</summary>
    internal const int Least = 2;

    /// <summary>The greatest number a value is chosen by.</summary>
    internal const int Greatest = 40;

    /// <summary>The number of values tried.</summary>
    internal const int Samples = 6;

    /// <summary>Writes through the accessor and reads through the registration, then the other way round.</summary>
    /// <typeparam name="TControl">The control.</typeparam>
    /// <typeparam name="TValue">The value.</typeparam>
    /// <param name="control">A control.</param>
    /// <param name="property">The registration.</param>
    /// <param name="read">The accessor which reads.</param>
    /// <param name="write">The accessor which writes.</param>
    /// <param name="value">The value written.</param>
    /// <returns><see langword="true"/> when both ways hold the same values.</returns>
    internal static bool Shares<TControl, TValue>(TControl control, AvaloniaProperty<TValue> property, Func<TControl, TValue> read, Action<TControl, TValue> write, TValue value)
        where TControl : AvaloniaObject
    {
        var before = read(control);
        write(control, value);
        var same = EqualityComparer<TValue>.Default;
        var written = same.Equals((TValue)control.GetValue(property)!, value) && same.Equals(read(control), value);
        _ = control.SetValue(property, before);

        return written && same.Equals(read(control), before);
    }

    /// <summary>Reads a property that only the control sets.</summary>
    /// <typeparam name="TControl">The control.</typeparam>
    /// <typeparam name="TValue">The value.</typeparam>
    /// <param name="control">A control.</param>
    /// <param name="property">The registration.</param>
    /// <param name="read">The accessor which reads.</param>
    /// <returns><see langword="true"/> when both ways read the same value.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Reads<TControl, TValue>(TControl control, AvaloniaProperty<TValue> property, Func<TControl, TValue> read)
        where TControl : AvaloniaObject => EqualityComparer<TValue>.Default.Equals((TValue)control.GetValue(property)!, read(control));

    /// <summary>Makes an icon, which the icon properties require.</summary>
    /// <returns>The icon.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static object Glyph() => new SymbolIcon();

    /// <summary>Makes a text.</summary>
    /// <param name="pick">Chooses it.</param>
    /// <returns>The text.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static object Text(int pick) => $"value {pick}";

    /// <summary>Makes a colour.</summary>
    /// <param name="pick">Chooses it.</param>
    /// <returns>The colour.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static Color Colour(int pick) => Color.FromRgb((byte)pick, byte.MaxValue, (byte)pick);

    /// <summary>Makes a brush.</summary>
    /// <param name="pick">Chooses it.</param>
    /// <returns>The brush.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static IBrush Brush(int pick) => new SolidColorBrush(Colour(pick));

    /// <summary>Chooses a truth.</summary>
    /// <param name="pick">Chooses it.</param>
    /// <returns>The truth.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static bool Flag(int pick) => int.IsEvenInteger(pick);

    /// <summary>Chooses a letter.</summary>
    /// <param name="pick">Chooses it.</param>
    /// <returns>The letter.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static char Letter(int pick) => (char)(pick + 'A');

    /// <summary>Chooses a value of an enum.</summary>
    /// <typeparam name="TEnum">The enum.</typeparam>
    /// <param name="pick">Chooses it.</param>
    /// <returns>The value.</returns>
    internal static TEnum Choice<TEnum>(int pick)
        where TEnum : struct, Enum
    {
        var values = Enum.GetValues<TEnum>();
        return values[pick % values.Length];
    }

    /// <summary>Makes a part that a control holds.</summary>
    /// <typeparam name="TPart">The part.</typeparam>
    /// <returns>A new part.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static TPart Part<TPart>()
        where TPart : new() => new();

    /// <summary>Makes a command.</summary>
    /// <returns>A command that does nothing.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static System.Windows.Input.ICommand Command() => new NothingCommand();

    /// <summary>A command that does nothing.</summary>
    internal sealed class NothingCommand : System.Windows.Input.ICommand
    {
        /// <inheritdoc/>
        public event EventHandler? CanExecuteChanged
        {
            add { }
            remove { }
        }

        /// <inheritdoc/>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc/>
        public void Execute(object? parameter)
        {
            // Nothing to do.
        }
    }
}
