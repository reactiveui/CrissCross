// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.
namespace CrissCross.Plot;

/// <summary>
/// The texts a label style drew last, so that a chart that is drawn again does not look up the same glyphs again. The glyphs are
/// left to the garbage collector, because two charts can share a style and draw at the same time.
/// </summary>
/// <param name="Face">The face they were drawn in.</param>
/// <param name="Items">The texts, with empty places at the end.</param>
/// <param name="Added">The number of texts added, which can be more than are kept.</param>
internal sealed record DrawnTexts(TextFace Face, DrawnText?[] Items, int Added)
{
    /// <summary>The most texts kept, which is more than the labels of an axis.</summary>
    internal const int Most = 32;

    /// <summary>The texts there is room for at first.</summary>
    private const int First = 2;

    /// <summary>Finds a text that was drawn before.</summary>
    /// <param name="held">The texts drawn before, or <see langword="null"/> when there are none.</param>
    /// <param name="face">The face to draw in.</param>
    /// <param name="text">The text.</param>
    /// <returns>The text, or <see langword="null"/> when it was not drawn in this face, or too long ago.</returns>
    internal static DrawnText? Find(DrawnTexts? held, in TextFace face, string text)
    {
        if (held is null || held.Face != face)
        {
            return null;
        }

        foreach (var item in held.Items)
        {
            if (item is null)
            {
                break;
            }

            if (string.Equals(item.Text, text, StringComparison.Ordinal))
            {
                return item;
            }
        }

        return null;
    }

    /// <summary>Adds a text that was drawn. It takes the place of the oldest one when there is no more room.</summary>
    /// <param name="held">The texts drawn before. Those in another face are forgotten.</param>
    /// <param name="face">The face it was drawn in.</param>
    /// <param name="drawn">The text.</param>
    /// <returns>The texts drawn so far.</returns>
    internal static DrawnTexts Add(DrawnTexts? held, in TextFace face, DrawnText drawn)
    {
        if (held is null || held.Face != face)
        {
            var started = new DrawnText?[First];
            started[0] = drawn;
            return new(face, started, 1);
        }

        var items = held.Items;
        if (held.Added == items.Length && items.Length < Most)
        {
            Array.Resize(ref items, items.Length + items.Length);
        }

        items[held.Added % items.Length] = drawn;
        return new(face, items, held.Added + 1);
    }
}
