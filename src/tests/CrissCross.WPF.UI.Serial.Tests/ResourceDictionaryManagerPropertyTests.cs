// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Appearance;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks finding and replacing a theme dictionary among the application's dictionaries.</summary>
public sealed class ResourceDictionaryManagerPropertyTests
{
    /// <summary>The part of an address that marks this library's dictionaries.</summary>
    private const string Namespace = ApplicationThemeManager.LibraryNamespace;

    /// <summary>The theme that is looked for.</summary>
    private const string Theme = "light";

    /// <summary>Where a dictionary can sit.</summary>
    private enum Place
    {
        /// <summary>Not loaded at all.</summary>
        Absent = 0,

        /// <summary>Merged into the application.</summary>
        Top = 1,

        /// <summary>Merged into a dictionary of the application.</summary>
        Nested = 2,

        /// <summary>Merged two levels down.</summary>
        Deep = 3,
    }

    /// <summary>Verifies a dictionary is found one level down and replaced at any depth.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task Dictionaries_AreFoundNearTheTopAndReplacedAnywhere() =>
        await Assert.That(FindAndReplace()).IsTrue();

    /// <summary>A dictionary written in place is passed over when dictionaries are searched by address.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Cultures]
    public async Task GetDictionary_PassesOverADictionaryWithoutAnAddress()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            var written = new ResourceDictionary();
            var merged = System.Windows.Application.Current.Resources.MergedDictionaries;
            merged.Add(written);
            try
            {
                var found = new ResourceDictionaryManager("nowhere").GetDictionary("nothing");
                return found is null;
            }
            finally
            {
                _ = merged.Remove(written);
            }
        }
    }

    /// <summary>Places a theme dictionary at each depth, then finds and replaces it.</summary>
    /// <returns>True; a failure throws.</returns>
    private static bool FindAndReplace()
    {
        var merged = System.Windows.Application.Current.Resources.MergedDictionaries;
        var before = new List<ResourceDictionary>(merged);
        var light = new Uri($"{ApplicationThemeManager.ThemesDictionaryPath}Light.xaml", UriKind.Absolute);
        var dark = new Uri($"{ApplicationThemeManager.ThemesDictionaryPath}Dark.xaml", UriKind.Absolute);
        try
        {
            Gen.Enum<Place>().Sample(
                place =>
                {
                    merged.Clear();
                    ResourceDictionaryManager manager = new(Namespace);
                    var empty = manager.GetDictionary(Theme) is null && !manager.UpdateDictionary(Theme, dark);
                    var holder = new ResourceDictionary();
                    var inner = new ResourceDictionary();
                    holder.MergedDictionaries.Add(new());
                    if (place != Place.Absent)
                    {
                        var target = new ResourceDictionary { Source = light };
                        if (place == Place.Deep)
                        {
                            inner.MergedDictionaries.Add(target);
                            holder.MergedDictionaries.Add(inner);
                        }
                        else if (place == Place.Nested)
                        {
                            holder.MergedDictionaries.Add(target);
                        }
                        else
                        {
                            merged.Add(target);
                        }
                    }

                    merged.Insert(0, holder);
                    var found = manager.GetDictionary(" Light ") is not null;
                    var kept = !manager.UpdateDictionary(Theme, null);
                    var replaced = manager.UpdateDictionary(Theme, dark);
                    return empty
                        && kept
                        && found == place is Place.Top or Place.Nested
                        && replaced == (place != Place.Absent);
                },
                iter: 20,
                threads: 1);
            return true;
        }
        finally
        {
            merged.Clear();
            foreach (var dictionary in before)
            {
                merged.Add(dictionary);
            }
        }
    }
}
