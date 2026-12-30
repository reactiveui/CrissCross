// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Media;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Appearance;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Appearance;
#endif
using Brush = System.Windows.Media.Brush;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>ApplicationAccentColorManager</c>.</summary>
public sealed class ApplicationAccentColorManagerTests
{
    /// <summary>Verifies all accent getters reuse frozen brushes and observe updated resources.</summary>
    /// <returns>A task representing the asynchronous assertions.</returns>
    [Test]
    public async Task AccentBrushes_ReuseFrozenSnapshotsUntilColorChanges()
    {
        var resources = UiApplication.Current.Resources;
        string[] keys = ["SystemAccentColor", "SystemAccentColorPrimary", "SystemAccentColorSecondary", "SystemAccentColorTertiary"];
        Func<Brush>[] getters =
        [
            static () => ApplicationAccentColorManager.SystemAccentBrush,
            static () => ApplicationAccentColorManager.PrimaryAccentBrush,
            static () => ApplicationAccentColorManager.SecondaryAccentBrush,
            static () => ApplicationAccentColorManager.TertiaryAccentBrush,
        ];
        var independent = true;
        var current = true;
        for (var index = 0; index < keys.Length; index++)
        {
            var key = keys[index];
            var hadLocalValue = ContainsLocalResource(resources, key);
            var original = resources[key];
            try
            {
                resources[key] = Colors.Red;
                var first = (SolidColorBrush)getters[index]();
                var second = (SolidColorBrush)getters[index]();
                var clone = first.Clone();
                clone.Color = Colors.Blue;
                independent &= ReferenceEquals(first, second) && second.Color == Colors.Red && second.IsFrozen;
                resources[key] = Colors.Green;
                var updated = (SolidColorBrush)getters[index]();
                current &= updated.Color == Colors.Green && updated.IsFrozen && !ReferenceEquals(updated, second) && second.Color == Colors.Red;
            }
            finally
            {
                if (hadLocalValue)
                {
                    resources[key] = original;
                }
                else
                {
                    resources.Remove(key);
                }
            }
        }

        var snapshot = Drawn.Of(independent, current);

        await Assert.That(snapshot.First).IsTrue();
        await Assert.That(snapshot.Second).IsTrue();
    }

    /// <summary>Checks local resources without including merged dictionaries.</summary>
    /// <param name="resources">The dictionary to inspect.</param>
    /// <param name="key">The resource key.</param>
    /// <returns>Whether the key belongs to this dictionary.</returns>
    private static bool ContainsLocalResource(ResourceDictionary resources, string key)
    {
        foreach (var resourceKey in resources.Keys)
        {
            if (Equals(resourceKey, key))
            {
                return true;
            }
        }

        return false;
    }
}
