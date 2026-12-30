// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CrissCross.ControlRules;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Extensions;
#else
namespace CrissCross.Avalonia.UI.Extensions;
#endif

/// <summary>Extension methods for working with SymbolRegular and SymbolFilled.</summary>
public static class SymbolExtensions
{
    /// <summary>Provides extension members for <see cref="Controls.SymbolFilled"/>.</summary>
    /// <param name="symbol">The symbol.</param>
    extension(Controls.SymbolFilled symbol)
    {
        /// <summary>Converts the <see cref="Controls.SymbolFilled"/> to its Unicode string representation.</summary>
        /// <returns>The glyph, or an empty string for no icon.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => SymbolText.FromCodePoint((int)symbol);

        /// <summary>Swaps the SymbolFilled to its SymbolRegular equivalent.</summary>
        /// <returns>The regular symbol with the same name. A number that names no symbol gives the same number.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public Controls.SymbolRegular Swap() => Enum.Parse<Controls.SymbolRegular>(symbol.ToString());
    }

    /// <summary>Provides extension members for <see cref="Controls.SymbolRegular"/>.</summary>
    /// <param name="symbol">The symbol.</param>
    extension(Controls.SymbolRegular symbol)
    {
        /// <summary>Converts the <see cref="Controls.SymbolRegular"/> to its Unicode string representation.</summary>
        /// <returns>The glyph, or an empty string for no icon.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public string GetString() => SymbolText.FromCodePoint((int)symbol);

        /// <summary>Swaps the SymbolRegular to its SymbolFilled equivalent.</summary>
        /// <returns>The filled symbol with the same name if there is one, otherwise the same number as filled.</returns>
        public Controls.SymbolFilled Swap() =>
            Enum.TryParse(symbol.ToString(), out Controls.SymbolFilled filled) ? filled : (Controls.SymbolFilled)(int)symbol;
    }
}
