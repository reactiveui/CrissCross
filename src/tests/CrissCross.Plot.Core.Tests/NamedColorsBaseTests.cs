// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CrissCross.Plot.NamedColors;
using CrissCross.Tests;
using CsCheck;

namespace CrissCross.Plot.Core.Tests;

/// <summary>Checks the generated color tables against the properties the classes really have.</summary>
public sealed class NamedColorsBaseTests
{
    /// <summary>The largest number of colors in a table of its own.</summary>
    private const int MaximumColors = 12;

    /// <summary>Gets every built-in table.</summary>
    /// <returns>A factory for each table.</returns>
    public static IEnumerable<Func<INamedColors>> BuiltInTables() =>
    [
        static () => new WebColors(),
        static () => new WindowsClassicColors(),
        static () => new WindowsStandardColors(),
        static () => new WindowsVistaColors(),
        static () => new XkcdColors(),
        static () => new Colors.Windows(),
        static () => new Colors.Xkcd(),
    ];

    /// <summary>Checks a built-in table lists every public color.</summary>
    /// <param name="table">The table.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodDataSource(nameof(BuiltInTables))]
    public async Task GetAllColors_ListsEveryBuiltInColor(INamedColors table)
    {
        var expected = Array.ConvertAll(MembersOf(table), static color => color.Value);

        await Assert.That(expected.Length).IsGreaterThan(0);
        await Assert.That(table.GetAllColors().SequenceEqual(expected)).IsTrue();
    }

    /// <summary>Checks the named list holds each color under its prefix, in declaration order.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetNamedColors_ListsEveryNameOnce()
    {
        var expected = Named(ColorsPropertyTests.Members(), "Colors.");
        expected.AddRange(Named(WindowsStandardColorsPropertyTests.Members(), "Colors.Windows."));
        expected.AddRange(Named(XkcdColorsPropertyTests.Members(), "Colors.Xkcd."));

        var actual = Colors.GetNamedColors();

        await Assert.That(actual.SequenceEqual(expected)).IsTrue();
        await Assert.That(actual.Capacity).IsEqualTo(actual.Count);
        await Assert.That(new HashSet<string>(actual.ConvertAll(static color => color.Name), StringComparer.Ordinal).Count).IsEqualTo(actual.Count);
    }

    /// <summary>Checks a table of a user's own supplies its colors by overriding the lookup, and holds none otherwise.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAllColors_FindsColorsOfOtherTables()
    {
        var own = new BrandColors().GetAllColors();
        var extended = new ExtendedVistaColors().GetAllColors();

        await Assert.That(own).IsEquivalentTo([BrandColors.Primary, BrandColors.Secondary]);
        await Assert.That(extended).Contains(ExtendedVistaColors.Extra);
        await Assert.That(extended.Length).IsEqualTo(new WindowsVistaColors().GetAllColors().Length + 1);
        await Assert.That(new NamedColorsBase().GetAllColors()).IsEmpty();
    }

    /// <summary>Checks a table that lists its own colors is taken at its word.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task GetAllColors_CanBeListedByTheTableItself()
    {
        var checks = PropertyCheck.Holds(Gen.UInt.Array[0, MaximumColors], static argb =>
        {
            var colors = Array.ConvertAll(argb, Color.FromARGB);
            NamedColorsBase table = new ListedColors(colors);
            return table.GetAllColors().SequenceEqual(colors) && ((INamedColors)table).GetAllColors().SequenceEqual(colors);
        });

        await Assert.That(checks).IsGreaterThan(0);
    }

    /// <summary>Gets the colors a built-in table declares or forwards.</summary>
    /// <param name="table">The table.</param>
    /// <returns>The colors with their names.</returns>
    /// <exception cref="ArgumentOutOfRangeException">The table is not a built-in one.</exception>
    private static NamedColor[] MembersOf(INamedColors table) =>
        table switch
        {
            WebColors => WebColorsPropertyTests.Members(),
            WindowsClassicColors => WindowsClassicColorsPropertyTests.Members(),
            WindowsStandardColors or Colors.Windows => WindowsStandardColorsPropertyTests.Members(),
            WindowsVistaColors => WindowsVistaColorsPropertyTests.Members(),
            XkcdColors or Colors.Xkcd => XkcdColorsPropertyTests.Members(),
            _ => throw new ArgumentOutOfRangeException(nameof(table), table.GetType().Name, "Not a built-in table."),
        };

    /// <summary>Puts a prefix before each name.</summary>
    /// <param name="members">The colors with their names.</param>
    /// <param name="prefix">The prefix.</param>
    /// <returns>The colors with their full names.</returns>
    private static List<NamedColor> Named(NamedColor[] members, string prefix) =>
        [.. Array.ConvertAll(members, color => new NamedColor(prefix + color.Name, color.Value))];

    /// <summary>A table that a user might define.</summary>
    private sealed class BrandColors : NamedColorsBase
    {
        /// <summary>Gets the main color.</summary>
        public static Color Primary => Colors.Navy;

        /// <summary>Gets the accent color.</summary>
        public static Color Secondary => Colors.Orange;

        /// <inheritdoc/>
        public override Color[] GetAllColors() => [Primary, Secondary];
    }

    /// <summary>A table that a user might build on a built-in one.</summary>
    private sealed class ExtendedVistaColors : WindowsVistaColors
    {
        /// <summary>Gets the added color.</summary>
        public static Color Extra => Colors.Magenta;

        /// <inheritdoc/>
        public override Color[] GetAllColors() => [.. base.GetAllColors(), Extra];
    }

    /// <summary>A table that lists the colors it is given.</summary>
    /// <param name="colors">The colors.</param>
    private sealed class ListedColors(Color[] colors) : NamedColorsBase
    {
        /// <inheritdoc/>
        public override Color[] GetAllColors() => [.. colors];
    }
}
