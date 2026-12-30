// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Appearance;
using CrissCross.Reactive.WPF.UI.Markup;
#else
using CrissCross.WPF.UI.Appearance;
using CrissCross.WPF.UI.Markup;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks the members of <c>ThemesDictionary</c>.</summary>
public sealed class ThemesDictionaryPropertyTests
{
    /// <summary>Verifies setting Theme loads that theme's resources, while reading it reports the Windows theme.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Theme_KeepsTheValue() =>
        await Assert.That(await UiProperty.Sample(
            static () => new ThemesDictionary(),
            Gen.Enum<ApplicationTheme>(),
            static (owner, value) =>
            {
                var system = owner.Theme;
                owner.Theme = value;
                var file = System.IO.Path.GetFileNameWithoutExtension(owner.Source.OriginalString);
                var loaded = value switch
                {
                    ApplicationTheme.Dark => file == "Dark",
                    ApplicationTheme.HighContrast => file.StartsWith("HC", StringComparison.Ordinal),
                    _ => file == "Light",
                };
                return loaded && owner.Theme == system;
            })).IsTrue();
}
