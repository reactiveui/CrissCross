// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>One declaration of a style attribute or stylesheet rule.</summary>
/// <param name="Name">The property name.</param>
/// <param name="Value">The value.</param>
internal readonly record struct CssDeclaration(string Name, string Value)
{
    /// <summary>Reads the next declaration of a style attribute, and makes only its two strings.</summary>
    /// <param name="rest">The text that has not been read, which moves past the declaration. An empty span has none.</param>
    /// <param name="declaration">The declaration.</param>
    /// <returns><see langword="true"/> when there is one. Parts without a colon are skipped.</returns>
    internal static bool TryRead(ref ReadOnlySpan<char> rest, out CssDeclaration declaration)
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

            declaration = new(part[..colon].Trim().ToString(), part[(colon + 1)..].Trim().ToString());
            return true;
        }

        declaration = default;
        return false;
    }
}
