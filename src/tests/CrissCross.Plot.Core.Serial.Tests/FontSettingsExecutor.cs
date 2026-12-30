// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using SkiaSharp;
using TUnit.Core.Interfaces;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Runs a test that changes the process wide fonts, and puts them back as they were.</summary>
public sealed class FontSettingsExecutor : ITestExecutor
{
    /// <inheritdoc/>
    public async ValueTask ExecuteTest(TestContext context, Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        var names = Drawn.Of(Fonts.Default, Fonts.Sans, Fonts.Serif, Fonts.Monospace);
        var style = Drawn.Of(Fonts.DefaultWeight, Fonts.DefaultSlant, Fonts.DefaultWidth);
        var face = Fonts.DefaultFontStyle;
        IFontResolver[] resolvers = [.. Fonts.FontResolvers];
        try
        {
            await action();
        }
        finally
        {
            Fonts.FontResolvers.Clear();
            Fonts.FontResolvers.AddRange(resolvers);
            Fonts.Default = names.First;
            Fonts.Sans = names.Second;
            Fonts.Serif = names.Third;
            Fonts.Monospace = names.Fourth;
            Fonts.DefaultWeight = style.First;
            Fonts.DefaultSlant = style.Second;
            Fonts.DefaultWidth = style.Third;
            Fonts.DefaultFontStyle = face;
        }
    }
}
