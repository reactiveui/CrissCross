// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>
/// Finds repeated attribute names of one tag. A few are compared one by one, and many are put in a set, so that a tag with a great
/// number of them is not read in time that grows with the square of the number.
/// </summary>
internal record struct HtmlAttributeNames
{
    /// <summary>The most attributes that are compared one by one.</summary>
    private const int MostCompared = 16;

    /// <summary>The names, once there are many.</summary>
    private HashSet<string>? _names;

    /// <summary>Adds a name.</summary>
    /// <param name="attributes">The attributes the tag has so far.</param>
    /// <param name="name">The name of the next one.</param>
    /// <returns><see langword="true"/> when no attribute has the name.</returns>
    internal bool Add(List<HtmlAttribute>? attributes, string name)
    {
        if (attributes is null)
        {
            return true;
        }

        if (attributes.Count < MostCompared)
        {
            foreach (var attribute in attributes)
            {
                if (string.Equals(attribute.Name, name, StringComparison.Ordinal))
                {
                    return false;
                }
            }

            return true;
        }

        if (_names is not null)
        {
            return _names.Add(name);
        }

        _names = [with(StringComparer.Ordinal)];
        foreach (var attribute in attributes)
        {
            _ = _names.Add(attribute.Name);
        }

        return _names.Add(name);
    }
}
