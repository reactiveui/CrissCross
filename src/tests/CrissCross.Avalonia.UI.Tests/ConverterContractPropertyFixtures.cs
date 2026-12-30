// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;
using System.Windows.Input;
using Avalonia.Data;
using Avalonia.Data.Converters;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Converters;
#else
using CrissCross.Avalonia.UI.Converters;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the converter contract tests share.</summary>
internal static class ConverterContractPropertyFixtures
{
    /// <summary>The largest number generated.</summary>
    internal const int Largest = 10_000;

    /// <summary>The parts each whole number is split into.</summary>
    internal const double Quarters = 4;

    /// <summary>Converts forward with no parameter.</summary>
    /// <param name="converter">The converter.</param>
    /// <param name="value">The value.</param>
    /// <returns>The answer.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static object? Forward(IValueConverter converter, object? value) => converter.Convert(value, typeof(object), null, CultureInfo.InvariantCulture);

    /// <summary>Converts back with no parameter.</summary>
    /// <param name="converter">The converter.</param>
    /// <param name="value">The value.</param>
    /// <returns>The answer.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    internal static object? Back(IValueConverter converter, object? value) => converter.ConvertBack(value, typeof(object), null, CultureInfo.InvariantCulture);

    /// <summary>A command which does nothing.</summary>
    [System.Diagnostics.DebuggerDisplay("Command")]
    internal sealed class Command : ICommand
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
        }
    }
}
