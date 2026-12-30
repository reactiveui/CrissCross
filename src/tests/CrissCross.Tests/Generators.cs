// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows.Input;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Generators that several properties share.</summary>
internal static class Generators
{
    /// <summary>Text a caller might leave missing, blank or padded.</summary>
    internal static readonly Gen<string?> OptionalText = Gen.OneOf(null, string.Empty, " ", "a", "A", " a ", "name", "Long name");

    /// <summary>Text that is never missing or blank.</summary>
    internal static readonly Gen<string> RequiredText = Gen.OneOf("a", "A", " a ", "name", "Long name", "b\t");

    /// <summary>Text that is missing or blank.</summary>
    internal static readonly Gen<string?> BlankText = Gen.OneOf(null, string.Empty, " ", "\t\n");

    /// <summary>A command, or none.</summary>
    internal static readonly Gen<ICommand?> OptionalCommand = Gen.Bool.Select(static present => present ? (ICommand?)new NoCommand() : null);

    /// <summary>A command that does nothing, so that tests can compare instances.</summary>
    internal sealed class NoCommand : ICommand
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
