// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Tests;
using CsCheck;
using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Hosting;
using static CrissCross.Maui.UI.Tests.MauiPropertyTestSupport;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Checks the resource and builder registration helpers.</summary>
public sealed class MauiUiAppBuilderExtensionsPropertyTests
{
    /// <summary>The base dictionary and one theme.</summary>
    private const int BaseAndTheme = 2;

    /// <summary>Checks any run of theme choices leaves one base dictionary and the theme of the last choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseResources_KeepsOneBaseAndOneTheme()
    {
        var checks = PropertyCheck.Holds(Gen.Enum<ThemeChoice>().List[1, 5], static choices =>
        {
            var resources = new ResourceDictionary();
            foreach (var choice in choices)
            {
                _ = resources.UseCrissCrossMauiUiResources(choice);
            }

            var expected = choices[^1] switch
            {
                ThemeChoice.Dark => typeof(CrissCrossMauiDarkTheme),
                ThemeChoice.HighContrast => typeof(CrissCrossMauiHighContrastTheme),
                _ => Application.Current?.RequestedTheme == AppTheme.Dark && choices[^1] == ThemeChoice.System
                    ? typeof(CrissCrossMauiDarkTheme)
                    : typeof(CrissCrossMauiLightTheme),
            };
            return resources.MergedDictionaries.Count == BaseAndTheme
                && OfKind<CrissCrossMauiUi>(resources.MergedDictionaries).Count == 1
                && OfKind<ResourceDictionary>(resources.MergedDictionaries).Exists(d => d.GetType() == expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks applying the app theme after any choice leaves one base dictionary and one theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseResources_WithoutAChoice_ReplacesAnyEarlierTheme()
    {
        var checks = PropertyCheck.Holds(Gen.Enum<ThemeChoice>(), static earlier =>
        {
            var resources = new ResourceDictionary().UseCrissCrossMauiUiResources(earlier);
            var returned = resources.UseCrissCrossMauiUiResources();
            var expected = new ResourceDictionary().UseCrissCrossMauiUiResources(ThemeChoice.System);
            var actualTypes = OfKind<ResourceDictionary>(returned.MergedDictionaries).ConvertAll(static d => d.GetType().Name);
            var expectedTypes = OfKind<ResourceDictionary>(expected.MergedDictionaries).ConvertAll(static d => d.GetType().Name);
            return ReferenceEquals(returned, resources) && string.Join(',', actualTypes) == string.Join(',', expectedTypes);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a theme preference merges the same theme as its effective choice.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseResources_Preference_MergesTheEffectiveTheme()
    {
        var inputs = Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool, Drawn.Of);
        var checks = PropertyCheck.Holds(inputs, static input =>
        {
            var (selected, system, highContrast) = input;
            var preference = new ThemePreferenceState(selected, system, highContrast);
            var fromPreference = new ResourceDictionary().UseCrissCrossMauiUiResources(preference);
            var fromChoice = new ResourceDictionary().UseCrissCrossMauiUiResources(preference.EffectiveChoice);
            return OfKind<ResourceDictionary>(fromPreference.MergedDictionaries).ConvertAll(static d => d.GetType().Name) is var actual
                && OfKind<ResourceDictionary>(fromChoice.MergedDictionaries).ConvertAll(static d => d.GetType().Name) is var expected
                && string.Join(',', actual) == string.Join(',', expected);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks builder registration returns the same builder, whatever theme the app goes on to apply.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseCrissCrossMauiUi_ThenAnyPreference_AppliesOneTheme()
    {
        var preferences = OrNull(Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool, static (selected, system, contrast) => new ThemePreferenceState(selected, system, contrast)));
        var checks = PropertyCheck.Holds(preferences, static preference =>
        {
            var builder = MauiApp.CreateBuilder();
            var services = builder.Services.Count;
            var returned = builder.UseCrissCrossMauiUi();
            var resources = new ResourceDictionary().UseCrissCrossMauiUiResources(preference);
            return ReferenceEquals(returned, builder) && returned.Services.Count > services && resources.MergedDictionaries.Count == BaseAndTheme;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks every method refuses a missing builder or dictionary, whatever the theme asked for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NullTargets_Throw()
    {
        var preferences = OrNull(Gen.Select(Gen.Enum<ThemeChoice>(), Gen.Enum<ThemeChoice>(), Gen.Bool, static (selected, system, contrast) => new ThemePreferenceState(selected, system, contrast)));
        var checks = PropertyCheck.Holds(Gen.Select(preferences, Gen.Enum<ThemeChoice>(), Drawn.Of), static input =>
        {
            var (preference, choice) = input;
            MauiAppBuilder builder = null!;
            ResourceDictionary resources = null!;
            return ThrowsArgumentNull(() => builder.UseCrissCrossMauiUi())
                && ThrowsArgumentNull(() => resources.UseCrissCrossMauiUiResources())
                && ThrowsArgumentNull(() => resources.UseCrissCrossMauiUiResources(preference))
                && ThrowsArgumentNull(() => resources.UseCrissCrossMauiUiResources(choice));
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Checks a missing preference follows the application, and null arguments are refused.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseResources_NullArguments()
    {
        var resources = new ResourceDictionary();
        _ = resources.UseCrissCrossMauiUiResources((ThemePreferenceState?)null);
        ResourceDictionary missing = null!;
        MauiAppBuilder builder = null!;

        await Assert.That(resources.MergedDictionaries.Count).IsEqualTo(BaseAndTheme);
        await Assert.That(() => missing.UseCrissCrossMauiUiResources()).Throws<ArgumentNullException>();
        await Assert.That(() => missing.UseCrissCrossMauiUiResources(ThemeChoice.Dark)).Throws<ArgumentNullException>();
        await Assert.That(() => missing.UseCrissCrossMauiUiResources(new ThemePreferenceState(ThemeChoice.System))).Throws<ArgumentNullException>();
        await Assert.That(() => builder.UseCrissCrossMauiUi()).Throws<ArgumentNullException>();
    }

    /// <summary>Checks the builder is returned with the fonts registered.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UseCrissCrossMauiUi_ReturnsTheBuilder()
    {
        var builder = MauiApp.CreateBuilder();
        var returned = builder.UseCrissCrossMauiUi();
        await using var app = returned.Build();

        await Assert.That(ReferenceEquals(returned, builder)).IsTrue();
        await Assert.That(app.Services).IsNotNull();
    }

    /// <summary>Checks a call refuses a missing argument.</summary>
    /// <param name="call">The call to make.</param>
    /// <returns>Whether it threw <see cref="ArgumentNullException"/>.</returns>
    private static bool ThrowsArgumentNull(Action call)
    {
        try
        {
            call();
            return false;
        }
        catch (ArgumentNullException)
        {
            return true;
        }
    }
}
