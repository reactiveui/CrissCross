// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>One declaration of a stylesheet rule, which is kept after its text has been read.</summary>
/// <param name="Name">The property name.</param>
/// <param name="Value">The value.</param>
internal readonly record struct CssDeclaration(string Name, string Value)
{
    /// <summary>Reads the next declaration of a style attribute, as two parts of its text.</summary>
    /// <param name="rest">The text that has not been read, which moves past the declaration. An empty span has none.</param>
    /// <param name="name">The property name.</param>
    /// <param name="value">The value.</param>
    /// <returns><see langword="true"/> when there is one. Parts without a colon are skipped.</returns>
    internal static bool TryRead(scoped ref ReadOnlySpan<char> rest, out ReadOnlySpan<char> name, out ReadOnlySpan<char> value)
    {
        while (!rest.IsEmpty)
        {
            var end = rest.IndexOf(';');
            var part = end < 0 ? rest : rest[..end];
            rest = end < 0 ? default : rest[(end + 1)..];
            var colon = part.IndexOf(':');
            if (colon < 0)
            {
                continue;
            }

            name = part[..colon].Trim();
            value = part[(colon + 1)..].Trim();
            return true;
        }

        name = default;
        value = default;
        return false;
    }
}
