// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Counts the theme dictionaries an application holds.</summary>
internal static class MauiThemeDictionaries
{
    /// <summary>Counts merged dictionaries assignable to a requested type.</summary>
    /// <typeparam name="T">The dictionary type to count.</typeparam>
    /// <param name="resources">The resources to inspect.</param>
    /// <returns>The matching dictionary count.</returns>
    internal static int CountDictionaries<T>(ResourceDictionary resources)
        where T : ResourceDictionary
    {
        var count = 0;
        foreach (var dictionary in resources.MergedDictionaries)
        {
            if (dictionary is T)
            {
                count++;
            }
        }

        return count;
    }
}
