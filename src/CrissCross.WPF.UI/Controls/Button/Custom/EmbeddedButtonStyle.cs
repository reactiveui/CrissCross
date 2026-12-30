// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Markup;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Loads the button styles that are compiled into this assembly.</summary>
internal static class EmbeddedButtonStyle
{
    /// <summary>Loads the style of one button. A style that cannot be read is written to the trace output.</summary>
    /// <param name="styleName">The button type name, with or without its namespace.</param>
    /// <returns>The style, or <see langword="null"/> if there is no such style or it cannot be read.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static Style? Load(string styleName) => Load(styleName, Application.LoadComponent);

    /// <summary>Loads the style a button named, with a given way to load its dictionary.</summary>
    /// <param name="styleName">The full name of the button type.</param>
    /// <param name="loadComponent">Loads the dictionary at an address.</param>
    /// <returns>The style, or null if it cannot be loaded.</returns>
    internal static Style? Load(string styleName, Func<Uri, object> loadComponent)
    {
        var name = ShortName(styleName);
        var assembly = typeof(EmbeddedButtonStyle).Assembly.GetName().Name;

        try
        {
            var dictionary = (ResourceDictionary)loadComponent(
                new($"/{assembly};component/Controls/Button/{name}.xaml", UriKind.Relative));

            return Find(dictionary, name);
        }
        catch (IOException exception)
        {
            Trace.TraceError(exception.ToString());
            return null;
        }
        catch (XamlParseException exception)
        {
            Trace.TraceError(exception.ToString());
            return null;
        }
    }

    /// <summary>Finds the style whose key is the type of a name.</summary>
    /// <param name="dictionary">The dictionary to search.</param>
    /// <param name="name">The type name without its namespace.</param>
    /// <returns>The style, or null if there is none.</returns>
    internal static Style? Find(ResourceDictionary dictionary, string name)
    {
        foreach (var key in dictionary.Keys)
        {
            if (key is Type type && string.Equals(type.Name, name, StringComparison.Ordinal))
            {
                return dictionary[key] as Style;
            }
        }

        return null;
    }

    /// <summary>Removes any namespace from a type name.</summary>
    /// <param name="styleName">The type name.</param>
    /// <returns>The part after the last dot, or the whole name when it has no dot.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string ShortName(string styleName) => styleName.Substring(styleName.LastIndexOf('.') + 1);
}
