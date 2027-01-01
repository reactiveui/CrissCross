// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Globalization;

namespace CrissCross.ControlRules;

/// <summary>The attributes and sizes of a BBCode image tag.</summary>
internal static class BbCodeImageAttributes
{
    /// <summary>The largest width or height of an image, in device independent units.</summary>
    private const double MaximumDimension = 4096D;

    /// <summary>Copies the fields written as <c>name=value</c> into the attributes. Other fields are ignored.</summary>
    /// <param name="attributes">The destination attributes.</param>
    /// <param name="parts">The fields of the tag.</param>
    /// <param name="skipFirst">Whether the first field holds the address.</param>
    internal static void Add(IDictionary<string, string> attributes, IEnumerable<string> parts, bool skipFirst)
    {
        foreach (var part in parts)
        {
            if (skipFirst)
            {
                skipFirst = false;
                continue;
            }

            var separator = part.IndexOf('=');
            if (separator >= 0)
            {
                attributes[part.AsSpan(0, separator).Trim().ToString()] = part.AsSpan(separator + 1).Trim().ToString();
            }
        }
    }

    /// <summary>Reads a width or a height.</summary>
    /// <param name="attributes">The image attributes.</param>
    /// <param name="name">The name of the dimension.</param>
    /// <param name="value">Receives the dimension, capped at the maximum, or not a number.</param>
    /// <returns>Whether the attribute holds a positive number.</returns>
    internal static bool TryGetDimension(IDictionary<string, string> attributes, string name, out double value)
    {
        if (attributes.TryGetValue(name, out var text)
            && double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsed)
            && parsed > 0D)
        {
            value = Math.Min(parsed, MaximumDimension);
            return true;
        }

        value = double.NaN;
        return false;
    }
}
