// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.FontResolvers;
using CrissCross.Tests;
using CsCheck;
using static CrissCross.Plot.Core.Tests.MemberCases;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Properties of <c>SystemFontResolver</c>.</summary>
public sealed class SystemFontResolverPropertyTests
{
    /// <summary>Checks the default font is installed and resolves, and a name no font has resolves to nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DefaultSystemFontAndCreateTypeface_GiveInstalledFonts()
    {
        var checks = PropertyCheck.HoldsForSlowRule(FontCases(), static input =>
        {
            var name = SystemFontResolver.DefaultSystemFont();
            using var fallback = SystemFontResolver.CreateDefaultTypeface();
            var resolver = new SystemFontResolver();
            using var found = resolver.CreateTypeface(name, input.Bold, input.Italic);
            var weight = input.Bold ? FontWeight.Bold : FontWeight.Normal;
            var slant = input.Italic ? FontSlant.Italic : FontSlant.Upright;
            using var weighted = resolver.CreateTypeface(name, weight, slant, FontSpacing.Normal);
            using var missing = resolver.CreateTypeface(input.Name, input.Bold, input.Italic);
            return fallback.FamilyName == name && found is not null && weighted is not null && found.FamilyName == weighted.FamilyName && missing is null;
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Makes a style and a name no font has.</summary>
    /// <returns>The generator.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static Gen<FontCase> FontCases() => Gen.Select(
        Gen.Bool,
        Gen.Bool,
        Gen.String[Gen.Char['a', 'z'], Ten, Ten + Ten],
        static (bold, italic, name) => new FontCase(bold, italic, name));

    /// <summary>A style and a name no font has.</summary>
    /// <param name="Bold">Whether bold.</param>
    /// <param name="Italic">Whether italic.</param>
    /// <param name="Name">The name.</param>
    private readonly record struct FontCase(bool Bold, bool Italic, string Name);
}
