// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Property tests for <see cref="InlineStyles"/>.</summary>
public sealed class InlineStylesPropertyTests
{
    /// <summary>The most declarations of a sample.</summary>
    private const int Most = 6;

    /// <summary>The names that are looked for.</summary>
    private static readonly string[] Names = ["color", "font-family", "width", "border"];

    /// <summary>Parts of a style attribute, with names in any case and parts that are not declarations.</summary>
    private static readonly string[] Parts =
        ["color:red", " COLOR : Blue ", "font-family:Segoe UI", "Font-Family: 'Arial' ", "width:10PX", "width:", ":x", "border", string.Empty, " ", "url:a:b"];

    /// <summary>Checks looking in the text finds what a table of every declaration would hold.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Values_AreThoseOfATableOfDeclarations() =>
        await Assert.That(static () => Gen.OneOf(Parts).Array[0, Most].Sample(static parts =>
        {
            var expected = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            foreach (var part in parts)
            {
                var colon = part.IndexOf(':', StringComparison.Ordinal);
                if (colon > 0)
                {
                    var name = part[..colon].Trim();
                    var value = part[(colon + 1)..].Trim();
                    expected[name] = name.Equals(InlineStyles.FontFamily, StringComparison.OrdinalIgnoreCase) ? value : value.ToLowerInvariant();
                }
            }

            var styles = new InlineStyles(string.Join(';', parts));
            return Array.TrueForAll(Names, name =>
                styles.GetValueOrDefault(name) == expected.GetValueOrDefault(name)
                && styles.TryGetValue(name, out var found) == expected.ContainsKey(name)
                && found == expected.GetValueOrDefault(name));
        })).ThrowsNothing();
}
