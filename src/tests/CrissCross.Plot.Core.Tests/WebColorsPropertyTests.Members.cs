// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using WebColors = CrissCross.Plot.NamedColors.WebColors;

namespace CrissCross.Plot.Core.Tests;

/// <summary>The members of <c>WebColors</c> with their names.</summary>
public sealed partial class WebColorsPropertyTests
{
    /// <summary>Gets the colors of <c>WebColors</c> with their names.</summary>
    /// <returns>The colors.</returns>
    internal static NamedColor[] Members() =>
    [
        .. SomeWebColors1(),
        .. SomeWebColors2(),
        .. SomeWebColors3(),
        .. SomeWebColors4(),
    ];

    /// <summary>Gets some colors of <c>WebColors</c>.</summary>
    /// <returns>The items.</returns>
    private static NamedColor[] SomeWebColors1() =>
    [
        new(nameof(WebColors.AliceBlue), WebColors.AliceBlue),
        new(nameof(WebColors.AntiqueWhite), WebColors.AntiqueWhite),
        new(nameof(WebColors.Aqua), WebColors.Aqua),
        new(nameof(WebColors.Aquamarine), WebColors.Aquamarine),
        new(nameof(WebColors.Azure), WebColors.Azure),
        new(nameof(WebColors.Beige), WebColors.Beige),
        new(nameof(WebColors.Bisque), WebColors.Bisque),
        new(nameof(WebColors.Black), WebColors.Black),
        new(nameof(WebColors.BlanchedAlmond), WebColors.BlanchedAlmond),
        new(nameof(WebColors.Blue), WebColors.Blue),
        new(nameof(WebColors.BlueViolet), WebColors.BlueViolet),
        new(nameof(WebColors.Brown), WebColors.Brown),
        new(nameof(WebColors.BurlyWood), WebColors.BurlyWood),
        new(nameof(WebColors.CadetBlue), WebColors.CadetBlue),
        new(nameof(WebColors.Chartreuse), WebColors.Chartreuse),
        new(nameof(WebColors.Chocolate), WebColors.Chocolate),
        new(nameof(WebColors.Coral), WebColors.Coral),
        new(nameof(WebColors.CornflowerBlue), WebColors.CornflowerBlue),
        new(nameof(WebColors.Cornsilk), WebColors.Cornsilk),
        new(nameof(WebColors.Crimson), WebColors.Crimson),
        new(nameof(WebColors.Cyan), WebColors.Cyan),
        new(nameof(WebColors.DarkBlue), WebColors.DarkBlue),
        new(nameof(WebColors.DarkCyan), WebColors.DarkCyan),
        new(nameof(WebColors.DarkGoldenRod), WebColors.DarkGoldenRod),
        new(nameof(WebColors.DarkGray), WebColors.DarkGray),
        new(nameof(WebColors.DarkGrey), WebColors.DarkGrey),
        new(nameof(WebColors.DarkGreen), WebColors.DarkGreen),
        new(nameof(WebColors.DarkKhaki), WebColors.DarkKhaki),
        new(nameof(WebColors.DarkMagenta), WebColors.DarkMagenta),
        new(nameof(WebColors.DarkOliveGreen), WebColors.DarkOliveGreen),
        new(nameof(WebColors.DarkOrange), WebColors.DarkOrange),
        new(nameof(WebColors.DarkOrchid), WebColors.DarkOrchid),
        new(nameof(WebColors.DarkRed), WebColors.DarkRed),
        new(nameof(WebColors.DarkSalmon), WebColors.DarkSalmon),
        new(nameof(WebColors.DarkSeaGreen), WebColors.DarkSeaGreen),
        new(nameof(WebColors.DarkSlateBlue), WebColors.DarkSlateBlue),
        new(nameof(WebColors.DarkSlateGray), WebColors.DarkSlateGray),
        new(nameof(WebColors.DarkSlateGrey), WebColors.DarkSlateGrey),
        new(nameof(WebColors.DarkTurquoise), WebColors.DarkTurquoise),
        new(nameof(WebColors.DarkViolet), WebColors.DarkViolet),
        new(nameof(WebColors.DeepPink), WebColors.DeepPink),
        new(nameof(WebColors.DeepSkyBlue), WebColors.DeepSkyBlue),
        new(nameof(WebColors.DimGray), WebColors.DimGray),
        new(nameof(WebColors.DimGrey), WebColors.DimGrey),
        new(nameof(WebColors.DodgerBlue), WebColors.DodgerBlue),
    ];

    /// <summary>Gets some colors of <c>WebColors</c>.</summary>
    /// <returns>The items.</returns>
    private static NamedColor[] SomeWebColors2() =>
    [
        new(nameof(WebColors.FireBrick), WebColors.FireBrick),
        new(nameof(WebColors.FloralWhite), WebColors.FloralWhite),
        new(nameof(WebColors.ForestGreen), WebColors.ForestGreen),
        new(nameof(WebColors.Fuchsia), WebColors.Fuchsia),
        new(nameof(WebColors.Gainsboro), WebColors.Gainsboro),
        new(nameof(WebColors.GhostWhite), WebColors.GhostWhite),
        new(nameof(WebColors.Gold), WebColors.Gold),
        new(nameof(WebColors.GoldenRod), WebColors.GoldenRod),
        new(nameof(WebColors.Gray), WebColors.Gray),
        new(nameof(WebColors.Grey), WebColors.Grey),
        new(nameof(WebColors.Green), WebColors.Green),
        new(nameof(WebColors.GreenYellow), WebColors.GreenYellow),
        new(nameof(WebColors.HoneyDew), WebColors.HoneyDew),
        new(nameof(WebColors.HotPink), WebColors.HotPink),
        new(nameof(WebColors.IndianRed), WebColors.IndianRed),
        new(nameof(WebColors.Indigo), WebColors.Indigo),
        new(nameof(WebColors.Ivory), WebColors.Ivory),
        new(nameof(WebColors.Khaki), WebColors.Khaki),
        new(nameof(WebColors.Lavender), WebColors.Lavender),
        new(nameof(WebColors.LavenderBlush), WebColors.LavenderBlush),
        new(nameof(WebColors.LawnGreen), WebColors.LawnGreen),
        new(nameof(WebColors.LemonChiffon), WebColors.LemonChiffon),
        new(nameof(WebColors.LightBlue), WebColors.LightBlue),
        new(nameof(WebColors.LightCoral), WebColors.LightCoral),
        new(nameof(WebColors.LightCyan), WebColors.LightCyan),
        new(nameof(WebColors.LightGoldenRodYellow), WebColors.LightGoldenRodYellow),
        new(nameof(WebColors.LightGray), WebColors.LightGray),
        new(nameof(WebColors.LightGrey), WebColors.LightGrey),
        new(nameof(WebColors.LightGreen), WebColors.LightGreen),
        new(nameof(WebColors.LightPink), WebColors.LightPink),
        new(nameof(WebColors.LightSalmon), WebColors.LightSalmon),
        new(nameof(WebColors.LightSeaGreen), WebColors.LightSeaGreen),
        new(nameof(WebColors.LightSkyBlue), WebColors.LightSkyBlue),
        new(nameof(WebColors.LightSlateGray), WebColors.LightSlateGray),
        new(nameof(WebColors.LightSlateGrey), WebColors.LightSlateGrey),
        new(nameof(WebColors.LightSteelBlue), WebColors.LightSteelBlue),
        new(nameof(WebColors.LightYellow), WebColors.LightYellow),
        new(nameof(WebColors.Lime), WebColors.Lime),
        new(nameof(WebColors.LimeGreen), WebColors.LimeGreen),
        new(nameof(WebColors.Linen), WebColors.Linen),
        new(nameof(WebColors.Magenta), WebColors.Magenta),
        new(nameof(WebColors.Maroon), WebColors.Maroon),
        new(nameof(WebColors.MediumAquaMarine), WebColors.MediumAquaMarine),
        new(nameof(WebColors.MediumBlue), WebColors.MediumBlue),
        new(nameof(WebColors.MediumOrchid), WebColors.MediumOrchid),
    ];

    /// <summary>Gets some colors of <c>WebColors</c>.</summary>
    /// <returns>The items.</returns>
    private static NamedColor[] SomeWebColors3() =>
    [
        new(nameof(WebColors.MediumPurple), WebColors.MediumPurple),
        new(nameof(WebColors.MediumSeaGreen), WebColors.MediumSeaGreen),
        new(nameof(WebColors.MediumSlateBlue), WebColors.MediumSlateBlue),
        new(nameof(WebColors.MediumSpringGreen), WebColors.MediumSpringGreen),
        new(nameof(WebColors.MediumTurquoise), WebColors.MediumTurquoise),
        new(nameof(WebColors.MediumVioletRed), WebColors.MediumVioletRed),
        new(nameof(WebColors.MidnightBlue), WebColors.MidnightBlue),
        new(nameof(WebColors.MintCream), WebColors.MintCream),
        new(nameof(WebColors.MistyRose), WebColors.MistyRose),
        new(nameof(WebColors.Moccasin), WebColors.Moccasin),
        new(nameof(WebColors.NavajoWhite), WebColors.NavajoWhite),
        new(nameof(WebColors.Navy), WebColors.Navy),
        new(nameof(WebColors.OldLace), WebColors.OldLace),
        new(nameof(WebColors.Olive), WebColors.Olive),
        new(nameof(WebColors.OliveDrab), WebColors.OliveDrab),
        new(nameof(WebColors.Orange), WebColors.Orange),
        new(nameof(WebColors.OrangeRed), WebColors.OrangeRed),
        new(nameof(WebColors.Orchid), WebColors.Orchid),
        new(nameof(WebColors.PaleGoldenRod), WebColors.PaleGoldenRod),
        new(nameof(WebColors.PaleGreen), WebColors.PaleGreen),
        new(nameof(WebColors.PaleTurquoise), WebColors.PaleTurquoise),
        new(nameof(WebColors.PaleVioletRed), WebColors.PaleVioletRed),
        new(nameof(WebColors.PapayaWhip), WebColors.PapayaWhip),
        new(nameof(WebColors.PeachPuff), WebColors.PeachPuff),
        new(nameof(WebColors.Peru), WebColors.Peru),
        new(nameof(WebColors.Pink), WebColors.Pink),
        new(nameof(WebColors.Plum), WebColors.Plum),
        new(nameof(WebColors.PowderBlue), WebColors.PowderBlue),
        new(nameof(WebColors.Purple), WebColors.Purple),
        new(nameof(WebColors.RebeccaPurple), WebColors.RebeccaPurple),
        new(nameof(WebColors.Red), WebColors.Red),
        new(nameof(WebColors.RosyBrown), WebColors.RosyBrown),
        new(nameof(WebColors.RoyalBlue), WebColors.RoyalBlue),
        new(nameof(WebColors.SaddleBrown), WebColors.SaddleBrown),
        new(nameof(WebColors.Salmon), WebColors.Salmon),
        new(nameof(WebColors.SandyBrown), WebColors.SandyBrown),
        new(nameof(WebColors.SeaGreen), WebColors.SeaGreen),
        new(nameof(WebColors.SeaShell), WebColors.SeaShell),
        new(nameof(WebColors.Sienna), WebColors.Sienna),
        new(nameof(WebColors.Silver), WebColors.Silver),
        new(nameof(WebColors.SkyBlue), WebColors.SkyBlue),
        new(nameof(WebColors.SlateBlue), WebColors.SlateBlue),
        new(nameof(WebColors.SlateGray), WebColors.SlateGray),
        new(nameof(WebColors.SlateGrey), WebColors.SlateGrey),
        new(nameof(WebColors.Snow), WebColors.Snow),
    ];

    /// <summary>Gets some colors of <c>WebColors</c>.</summary>
    /// <returns>The items.</returns>
    private static NamedColor[] SomeWebColors4() =>
    [
        new(nameof(WebColors.SpringGreen), WebColors.SpringGreen),
        new(nameof(WebColors.SteelBlue), WebColors.SteelBlue),
        new(nameof(WebColors.Tan), WebColors.Tan),
        new(nameof(WebColors.Teal), WebColors.Teal),
        new(nameof(WebColors.Thistle), WebColors.Thistle),
        new(nameof(WebColors.Tomato), WebColors.Tomato),
        new(nameof(WebColors.Turquoise), WebColors.Turquoise),
        new(nameof(WebColors.Violet), WebColors.Violet),
        new(nameof(WebColors.Wheat), WebColors.Wheat),
        new(nameof(WebColors.White), WebColors.White),
        new(nameof(WebColors.WhiteSmoke), WebColors.WhiteSmoke),
        new(nameof(WebColors.Yellow), WebColors.Yellow),
        new(nameof(WebColors.YellowGreen), WebColors.YellowGreen),
    ];
}
