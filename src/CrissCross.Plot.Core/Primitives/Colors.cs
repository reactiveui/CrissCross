// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Generic;
using CrissCross.Plot.NamedColors;
using CrissCross.Plot.Palettes;

namespace CrissCross.Plot;

/// <summary>Provides named colors and palette helpers for plots.</summary>
[NamedColorTable]
public static partial class Colors
{
    /// <summary>Gets the Category10 colors.</summary>
    public static IReadOnlyList<Color> Category10 { get; } = new Category10().Colors;

    /// <summary>Gets the Category20 colors.</summary>
    public static IReadOnlyList<Color> Category20 { get; } = new Category20().Colors;

    /// <summary>Gets the colorblind-friendly colors.</summary>
    public static IReadOnlyList<Color> ColorblindFriendly { get; } = new ColorblindFriendly().Colors;

    /// <summary>Gets the dark colorblind-friendly colors.</summary>
    public static IReadOnlyList<Color> ColorblindFriendlyDark { get; } = new ColorblindFriendlyDark().Colors;

    /// <summary>Gets the AliceBlue color (RGB 240, 248, 255).</summary>
    public static Color AliceBlue => new(0xF0, 0xF8, 0xFF);

    /// <summary>Gets the AntiqueWhite color (RGB 250, 235, 215).</summary>
    public static Color AntiqueWhite => new(0xFA, 0xEB, 0xD7);

    /// <summary>Gets the Aqua color (RGB 0, 255, 255).</summary>
    public static Color Aqua => new(0x00, 0xFF, 0xFF);

    /// <summary>Gets the Aquamarine color (RGB 127, 255, 212).</summary>
    public static Color Aquamarine => new(0x7F, 0xFF, 0xD4);

    /// <summary>Gets the Azure color (RGB 240, 255, 255).</summary>
    public static Color Azure => new(0xF0, 0xFF, 0xFF);

    /// <summary>Gets the Beige color (RGB 245, 245, 220).</summary>
    public static Color Beige => new(0xF5, 0xF5, 0xDC);

    /// <summary>Gets the Bisque color (RGB 255, 228, 196).</summary>
    public static Color Bisque => new(0xFF, 0xE4, 0xC4);

    /// <summary>Gets the Black color (RGB 0, 0, 0).</summary>
    public static Color Black => new(0x00, 0x00, 0x00);

    /// <summary>Gets the BlanchedAlmond color (RGB 255, 235, 205).</summary>
    public static Color BlanchedAlmond => new(0xFF, 0xEB, 0xCD);

    /// <summary>Gets the Blue color (RGB 0, 0, 255).</summary>
    public static Color Blue => new(0x00, 0x00, 0xFF);

    /// <summary>Gets the BlueViolet color (RGB 138, 43, 226).</summary>
    public static Color BlueViolet => new(0x8A, 0x2B, 0xE2);

    /// <summary>Gets the Brown color (RGB 165, 42, 42).</summary>
    public static Color Brown => new(0xA5, 0x2A, 0x2A);

    /// <summary>Gets the BurlyWood color (RGB 222, 184, 135).</summary>
    public static Color BurlyWood => new(0xDE, 0xB8, 0x87);

    /// <summary>Gets the CadetBlue color (RGB 95, 158, 160).</summary>
    public static Color CadetBlue => new(0x5F, 0x9E, 0xA0);

    /// <summary>Gets the Chartreuse color (RGB 127, 255, 0).</summary>
    public static Color Chartreuse => new(0x7F, 0xFF, 0x00);

    /// <summary>Gets the Chocolate color (RGB 210, 105, 30).</summary>
    public static Color Chocolate => new(0xD2, 0x69, 0x1E);

    /// <summary>Gets the Coral color (RGB 255, 127, 80).</summary>
    public static Color Coral => new(0xFF, 0x7F, 0x50);

    /// <summary>Gets the CornflowerBlue color (RGB 100, 149, 237).</summary>
    public static Color CornflowerBlue => new(0x64, 0x95, 0xED);

    /// <summary>Gets the Cornsilk color (RGB 255, 248, 220).</summary>
    public static Color Cornsilk => new(0xFF, 0xF8, 0xDC);

    /// <summary>Gets the Crimson color (RGB 220, 20, 60).</summary>
    public static Color Crimson => new(0xDC, 0x14, 0x3C);

    /// <summary>Gets the Cyan color (RGB 0, 255, 255).</summary>
    public static Color Cyan => new(0x00, 0xFF, 0xFF);

    /// <summary>Gets the DarkBlue color (RGB 0, 0, 139).</summary>
    public static Color DarkBlue => new(0x00, 0x00, 0x8B);

    /// <summary>Gets the DarkCyan color (RGB 0, 139, 139).</summary>
    public static Color DarkCyan => new(0x00, 0x8B, 0x8B);

    /// <summary>Gets the DarkGoldenRod color (RGB 184, 134, 11).</summary>
    public static Color DarkGoldenRod => new(0xB8, 0x86, 0x0B);

    /// <summary>Gets the DarkGray color (RGB 169, 169, 169).</summary>
    public static Color DarkGray => new(0xA9, 0xA9, 0xA9);

    /// <summary>Gets the DarkGrey color (RGB 169, 169, 169).</summary>
    public static Color DarkGrey => new(0xA9, 0xA9, 0xA9);

    /// <summary>Gets the DarkGreen color (RGB 0, 100, 0).</summary>
    public static Color DarkGreen => new(0x00, 0x64, 0x00);

    /// <summary>Gets the DarkKhaki color (RGB 189, 183, 107).</summary>
    public static Color DarkKhaki => new(0xBD, 0xB7, 0x6B);

    /// <summary>Gets the DarkMagenta color (RGB 139, 0, 139).</summary>
    public static Color DarkMagenta => new(0x8B, 0x00, 0x8B);

    /// <summary>Gets the DarkOliveGreen color (RGB 85, 107, 47).</summary>
    public static Color DarkOliveGreen => new(0x55, 0x6B, 0x2F);

    /// <summary>Gets the DarkOrange color (RGB 255, 140, 0).</summary>
    public static Color DarkOrange => new(0xFF, 0x8C, 0x00);

    /// <summary>Gets the DarkOrchid color (RGB 153, 50, 204).</summary>
    public static Color DarkOrchid => new(0x99, 0x32, 0xCC);

    /// <summary>Gets the DarkRed color (RGB 139, 0, 0).</summary>
    public static Color DarkRed => new(0x8B, 0x00, 0x00);

    /// <summary>Gets the DarkSalmon color (RGB 233, 150, 122).</summary>
    public static Color DarkSalmon => new(0xE9, 0x96, 0x7A);

    /// <summary>Gets the DarkSeaGreen color (RGB 143, 188, 143).</summary>
    public static Color DarkSeaGreen => new(0x8F, 0xBC, 0x8F);

    /// <summary>Gets the DarkSlateBlue color (RGB 72, 61, 139).</summary>
    public static Color DarkSlateBlue => new(0x48, 0x3D, 0x8B);

    /// <summary>Gets the DarkSlateGray color (RGB 47, 79, 79).</summary>
    public static Color DarkSlateGray => new(0x2F, 0x4F, 0x4F);

    /// <summary>Gets the DarkSlateGrey color (RGB 47, 79, 79).</summary>
    public static Color DarkSlateGrey => new(0x2F, 0x4F, 0x4F);

    /// <summary>Gets the DarkTurquoise color (RGB 0, 206, 209).</summary>
    public static Color DarkTurquoise => new(0x00, 0xCE, 0xD1);

    /// <summary>Gets the DarkViolet color (RGB 148, 0, 211).</summary>
    public static Color DarkViolet => new(0x94, 0x00, 0xD3);

    /// <summary>Gets the DeepPink color (RGB 255, 20, 147).</summary>
    public static Color DeepPink => new(0xFF, 0x14, 0x93);

    /// <summary>Gets the DeepSkyBlue color (RGB 0, 191, 255).</summary>
    public static Color DeepSkyBlue => new(0x00, 0xBF, 0xFF);

    /// <summary>Gets the DimGray color (RGB 105, 105, 105).</summary>
    public static Color DimGray => new(0x69, 0x69, 0x69);

    /// <summary>Gets the DimGrey color (RGB 105, 105, 105).</summary>
    public static Color DimGrey => new(0x69, 0x69, 0x69);

    /// <summary>Gets the DodgerBlue color (RGB 30, 144, 255).</summary>
    public static Color DodgerBlue => new(0x1E, 0x90, 0xFF);

    /// <summary>Gets the FireBrick color (RGB 178, 34, 34).</summary>
    public static Color FireBrick => new(0xB2, 0x22, 0x22);

    /// <summary>Gets the FloralWhite color (RGB 255, 250, 240).</summary>
    public static Color FloralWhite => new(0xFF, 0xFA, 0xF0);

    /// <summary>Gets the ForestGreen color (RGB 34, 139, 34).</summary>
    public static Color ForestGreen => new(0x22, 0x8B, 0x22);

    /// <summary>Gets the Fuchsia color (RGB 255, 0, 255).</summary>
    public static Color Fuchsia => new(0xFF, 0x00, 0xFF);

    /// <summary>Gets the Gainsboro color (RGB 220, 220, 220).</summary>
    public static Color Gainsboro => new(0xDC, 0xDC, 0xDC);

    /// <summary>Gets the GhostWhite color (RGB 248, 248, 255).</summary>
    public static Color GhostWhite => new(0xF8, 0xF8, 0xFF);

    /// <summary>Gets the Gold color (RGB 255, 215, 0).</summary>
    public static Color Gold => new(0xFF, 0xD7, 0x00);

    /// <summary>Gets the GoldenRod color (RGB 218, 165, 32).</summary>
    public static Color GoldenRod => new(0xDA, 0xA5, 0x20);

    /// <summary>Gets the Gray color (RGB 128, 128, 128).</summary>
    public static Color Gray => new(0x80, 0x80, 0x80);

    /// <summary>Gets the Grey color (RGB 128, 128, 128).</summary>
    public static Color Grey => new(0x80, 0x80, 0x80);

    /// <summary>Gets the Green color (RGB 0, 128, 0).</summary>
    public static Color Green => new(0x00, 0x80, 0x00);

    /// <summary>Gets the GreenYellow color (RGB 173, 255, 47).</summary>
    public static Color GreenYellow => new(0xAD, 0xFF, 0x2F);

    /// <summary>Gets the HoneyDew color (RGB 240, 255, 240).</summary>
    public static Color HoneyDew => new(0xF0, 0xFF, 0xF0);

    /// <summary>Gets the HotPink color (RGB 255, 105, 180).</summary>
    public static Color HotPink => new(0xFF, 0x69, 0xB4);

    /// <summary>Gets the IndianRed color (RGB 205, 92, 92).</summary>
    public static Color IndianRed => new(0xCD, 0x5C, 0x5C);

    /// <summary>Gets the Indigo color (RGB 75, 0, 130).</summary>
    public static Color Indigo => new(0x4B, 0x00, 0x82);

    /// <summary>Gets the Ivory color (RGB 255, 255, 240).</summary>
    public static Color Ivory => new(0xFF, 0xFF, 0xF0);

    /// <summary>Gets the Khaki color (RGB 240, 230, 140).</summary>
    public static Color Khaki => new(0xF0, 0xE6, 0x8C);

    /// <summary>Gets the Lavender color (RGB 230, 230, 250).</summary>
    public static Color Lavender => new(0xE6, 0xE6, 0xFA);

    /// <summary>Gets the LavenderBlush color (RGB 255, 240, 245).</summary>
    public static Color LavenderBlush => new(0xFF, 0xF0, 0xF5);

    /// <summary>Gets the LawnGreen color (RGB 124, 252, 0).</summary>
    public static Color LawnGreen => new(0x7C, 0xFC, 0x00);

    /// <summary>Gets the LemonChiffon color (RGB 255, 250, 205).</summary>
    public static Color LemonChiffon => new(0xFF, 0xFA, 0xCD);

    /// <summary>Gets the LightBlue color (RGB 173, 216, 230).</summary>
    public static Color LightBlue => new(0xAD, 0xD8, 0xE6);

    /// <summary>Gets the LightCoral color (RGB 240, 128, 128).</summary>
    public static Color LightCoral => new(0xF0, 0x80, 0x80);

    /// <summary>Gets the LightCyan color (RGB 224, 255, 255).</summary>
    public static Color LightCyan => new(0xE0, 0xFF, 0xFF);

    /// <summary>Gets the LightGoldenRodYellow color (RGB 250, 250, 210).</summary>
    public static Color LightGoldenRodYellow => new(0xFA, 0xFA, 0xD2);

    /// <summary>Gets the LightGray color (RGB 211, 211, 211).</summary>
    public static Color LightGray => new(0xD3, 0xD3, 0xD3);

    /// <summary>Gets the LightGrey color (RGB 211, 211, 211).</summary>
    public static Color LightGrey => new(0xD3, 0xD3, 0xD3);

    /// <summary>Gets the LightGreen color (RGB 144, 238, 144).</summary>
    public static Color LightGreen => new(0x90, 0xEE, 0x90);

    /// <summary>Gets the LightPink color (RGB 255, 182, 193).</summary>
    public static Color LightPink => new(0xFF, 0xB6, 0xC1);

    /// <summary>Gets the LightSalmon color (RGB 255, 160, 122).</summary>
    public static Color LightSalmon => new(0xFF, 0xA0, 0x7A);

    /// <summary>Gets the LightSeaGreen color (RGB 32, 178, 170).</summary>
    public static Color LightSeaGreen => new(0x20, 0xB2, 0xAA);

    /// <summary>Gets the LightSkyBlue color (RGB 135, 206, 250).</summary>
    public static Color LightSkyBlue => new(0x87, 0xCE, 0xFA);

    /// <summary>Gets the LightSlateGray color (RGB 119, 136, 153).</summary>
    public static Color LightSlateGray => new(0x77, 0x88, 0x99);

    /// <summary>Gets the LightSlateGrey color (RGB 119, 136, 153).</summary>
    public static Color LightSlateGrey => new(0x77, 0x88, 0x99);

    /// <summary>Gets the LightSteelBlue color (RGB 176, 196, 222).</summary>
    public static Color LightSteelBlue => new(0xB0, 0xC4, 0xDE);

    /// <summary>Gets the LightYellow color (RGB 255, 255, 224).</summary>
    public static Color LightYellow => new(0xFF, 0xFF, 0xE0);

    /// <summary>Gets the Lime color (RGB 0, 255, 0).</summary>
    public static Color Lime => new(0x00, 0xFF, 0x00);

    /// <summary>Gets the LimeGreen color (RGB 50, 205, 50).</summary>
    public static Color LimeGreen => new(0x32, 0xCD, 0x32);

    /// <summary>Gets the Linen color (RGB 250, 240, 230).</summary>
    public static Color Linen => new(0xFA, 0xF0, 0xE6);

    /// <summary>Gets the Magenta color (RGB 255, 0, 255).</summary>
    public static Color Magenta => new(0xFF, 0x00, 0xFF);

    /// <summary>Gets the Maroon color (RGB 128, 0, 0).</summary>
    public static Color Maroon => new(0x80, 0x00, 0x00);

    /// <summary>Gets the MediumAquaMarine color (RGB 102, 205, 170).</summary>
    public static Color MediumAquaMarine => new(0x66, 0xCD, 0xAA);

    /// <summary>Gets the MediumBlue color (RGB 0, 0, 205).</summary>
    public static Color MediumBlue => new(0x00, 0x00, 0xCD);

    /// <summary>Gets the MediumOrchid color (RGB 186, 85, 211).</summary>
    public static Color MediumOrchid => new(0xBA, 0x55, 0xD3);

    /// <summary>Gets the MediumPurple color (RGB 147, 112, 219).</summary>
    public static Color MediumPurple => new(0x93, 0x70, 0xDB);

    /// <summary>Gets the MediumSeaGreen color (RGB 60, 179, 113).</summary>
    public static Color MediumSeaGreen => new(0x3C, 0xB3, 0x71);

    /// <summary>Gets the MediumSlateBlue color (RGB 123, 104, 238).</summary>
    public static Color MediumSlateBlue => new(0x7B, 0x68, 0xEE);

    /// <summary>Gets the MediumSpringGreen color (RGB 0, 250, 154).</summary>
    public static Color MediumSpringGreen => new(0x00, 0xFA, 0x9A);

    /// <summary>Gets the MediumTurquoise color (RGB 72, 209, 204).</summary>
    public static Color MediumTurquoise => new(0x48, 0xD1, 0xCC);

    /// <summary>Gets the MediumVioletRed color (RGB 199, 21, 133).</summary>
    public static Color MediumVioletRed => new(0xC7, 0x15, 0x85);

    /// <summary>Gets the MidnightBlue color (RGB 25, 25, 112).</summary>
    public static Color MidnightBlue => new(0x19, 0x19, 0x70);

    /// <summary>Gets the MintCream color (RGB 245, 255, 250).</summary>
    public static Color MintCream => new(0xF5, 0xFF, 0xFA);

    /// <summary>Gets the MistyRose color (RGB 255, 228, 225).</summary>
    public static Color MistyRose => new(0xFF, 0xE4, 0xE1);

    /// <summary>Gets the Moccasin color (RGB 255, 228, 181).</summary>
    public static Color Moccasin => new(0xFF, 0xE4, 0xB5);

    /// <summary>Gets the NavajoWhite color (RGB 255, 222, 173).</summary>
    public static Color NavajoWhite => new(0xFF, 0xDE, 0xAD);

    /// <summary>Gets the Navy color (RGB 0, 0, 128).</summary>
    public static Color Navy => new(0x00, 0x00, 0x80);

    /// <summary>Gets the OldLace color (RGB 253, 245, 230).</summary>
    public static Color OldLace => new(0xFD, 0xF5, 0xE6);

    /// <summary>Gets the Olive color (RGB 128, 128, 0).</summary>
    public static Color Olive => new(0x80, 0x80, 0x00);

    /// <summary>Gets the OliveDrab color (RGB 107, 142, 35).</summary>
    public static Color OliveDrab => new(0x6B, 0x8E, 0x23);

    /// <summary>Gets the Orange color (RGB 255, 165, 0).</summary>
    public static Color Orange => new(0xFF, 0xA5, 0x00);

    /// <summary>Gets the OrangeRed color (RGB 255, 69, 0).</summary>
    public static Color OrangeRed => new(0xFF, 0x45, 0x00);

    /// <summary>Gets the Orchid color (RGB 218, 112, 214).</summary>
    public static Color Orchid => new(0xDA, 0x70, 0xD6);

    /// <summary>Gets the PaleGoldenRod color (RGB 238, 232, 170).</summary>
    public static Color PaleGoldenRod => new(0xEE, 0xE8, 0xAA);

    /// <summary>Gets the PaleGreen color (RGB 152, 251, 152).</summary>
    public static Color PaleGreen => new(0x98, 0xFB, 0x98);

    /// <summary>Gets the PaleTurquoise color (RGB 175, 238, 238).</summary>
    public static Color PaleTurquoise => new(0xAF, 0xEE, 0xEE);

    /// <summary>Gets the PaleVioletRed color (RGB 219, 112, 147).</summary>
    public static Color PaleVioletRed => new(0xDB, 0x70, 0x93);

    /// <summary>Gets the PapayaWhip color (RGB 255, 239, 213).</summary>
    public static Color PapayaWhip => new(0xFF, 0xEF, 0xD5);

    /// <summary>Gets the PeachPuff color (RGB 255, 218, 185).</summary>
    public static Color PeachPuff => new(0xFF, 0xDA, 0xB9);

    /// <summary>Gets the Peru color (RGB 205, 133, 63).</summary>
    public static Color Peru => new(0xCD, 0x85, 0x3F);

    /// <summary>Gets the Pink color (RGB 255, 192, 203).</summary>
    public static Color Pink => new(0xFF, 0xC0, 0xCB);

    /// <summary>Gets the Plum color (RGB 221, 160, 221).</summary>
    public static Color Plum => new(0xDD, 0xA0, 0xDD);

    /// <summary>Gets the PowderBlue color (RGB 176, 224, 230).</summary>
    public static Color PowderBlue => new(0xB0, 0xE0, 0xE6);

    /// <summary>Gets the Purple color (RGB 128, 0, 128).</summary>
    public static Color Purple => new(0x80, 0x00, 0x80);

    /// <summary>Gets the RebeccaPurple color (RGB 102, 51, 153).</summary>
    public static Color RebeccaPurple => new(0x66, 0x33, 0x99);

    /// <summary>Gets the Red color (RGB 255, 0, 0).</summary>
    public static Color Red => new(0xFF, 0x00, 0x00);

    /// <summary>Gets the RosyBrown color (RGB 188, 143, 143).</summary>
    public static Color RosyBrown => new(0xBC, 0x8F, 0x8F);

    /// <summary>Gets the RoyalBlue color (RGB 65, 105, 225).</summary>
    public static Color RoyalBlue => new(0x41, 0x69, 0xE1);

    /// <summary>Gets the SaddleBrown color (RGB 139, 69, 19).</summary>
    public static Color SaddleBrown => new(0x8B, 0x45, 0x13);

    /// <summary>Gets the Salmon color (RGB 250, 128, 114).</summary>
    public static Color Salmon => new(0xFA, 0x80, 0x72);

    /// <summary>Gets the SandyBrown color (RGB 244, 164, 96).</summary>
    public static Color SandyBrown => new(0xF4, 0xA4, 0x60);

    /// <summary>Gets the SeaGreen color (RGB 46, 139, 87).</summary>
    public static Color SeaGreen => new(0x2E, 0x8B, 0x57);

    /// <summary>Gets the SeaShell color (RGB 255, 245, 238).</summary>
    public static Color SeaShell => new(0xFF, 0xF5, 0xEE);

    /// <summary>Gets the Sienna color (RGB 160, 82, 45).</summary>
    public static Color Sienna => new(0xA0, 0x52, 0x2D);

    /// <summary>Gets the Silver color (RGB 192, 192, 192).</summary>
    public static Color Silver => new(0xC0, 0xC0, 0xC0);

    /// <summary>Gets the SkyBlue color (RGB 135, 206, 235).</summary>
    public static Color SkyBlue => new(0x87, 0xCE, 0xEB);

    /// <summary>Gets the SlateBlue color (RGB 106, 90, 205).</summary>
    public static Color SlateBlue => new(0x6A, 0x5A, 0xCD);

    /// <summary>Gets the SlateGray color (RGB 112, 128, 144).</summary>
    public static Color SlateGray => new(0x70, 0x80, 0x90);

    /// <summary>Gets the SlateGrey color (RGB 112, 128, 144).</summary>
    public static Color SlateGrey => new(0x70, 0x80, 0x90);

    /// <summary>Gets the Snow color (RGB 255, 250, 250).</summary>
    public static Color Snow => new(0xFF, 0xFA, 0xFA);

    /// <summary>Gets the SpringGreen color (RGB 0, 255, 127).</summary>
    public static Color SpringGreen => new(0x00, 0xFF, 0x7F);

    /// <summary>Gets the SteelBlue color (RGB 70, 130, 180).</summary>
    public static Color SteelBlue => new(0x46, 0x82, 0xB4);

    /// <summary>Gets the Tan color (RGB 210, 180, 140).</summary>
    public static Color Tan => new(0xD2, 0xB4, 0x8C);

    /// <summary>Gets the Teal color (RGB 0, 128, 128).</summary>
    public static Color Teal => new(0x00, 0x80, 0x80);

    /// <summary>Gets the Thistle color (RGB 216, 191, 216).</summary>
    public static Color Thistle => new(0xD8, 0xBF, 0xD8);

    /// <summary>Gets the Tomato color (RGB 255, 99, 71).</summary>
    public static Color Tomato => new(0xFF, 0x63, 0x47);

    /// <summary>Gets black with zero alpha.</summary>
    public static Color Transparent => Black.WithAlpha(0);

    /// <summary>Gets the Turquoise color (RGB 64, 224, 208).</summary>
    public static Color Turquoise => new(0x40, 0xE0, 0xD0);

    /// <summary>Gets the Violet color (RGB 238, 130, 238).</summary>
    public static Color Violet => new(0xEE, 0x82, 0xEE);

    /// <summary>Gets the Wheat color (RGB 245, 222, 179).</summary>
    public static Color Wheat => new(0xF5, 0xDE, 0xB3);

    /// <summary>Gets the White color (RGB 255, 255, 255).</summary>
    public static Color White => new(0xFF, 0xFF, 0xFF);

    /// <summary>Gets the WhiteSmoke color (RGB 245, 245, 245).</summary>
    public static Color WhiteSmoke => new(0xF5, 0xF5, 0xF5);

    /// <summary>Gets the Yellow color (RGB 255, 255, 0).</summary>
    public static Color Yellow => new(0xFF, 0xFF, 0x00);

    /// <summary>Gets the YellowGreen color (RGB 154, 205, 50).</summary>
    public static Color YellowGreen => new(0x9A, 0xCD, 0x32);

    /// <summary>Gets the Category10 color at index 0 (#1f77b4).</summary>
    public static Color C0 => Color.FromHex("#1f77b4");

    /// <summary>Gets the Category10 color at index 1 (#ff7f0e).</summary>
    public static Color C1 => Color.FromHex("#ff7f0e");

    /// <summary>Gets the Category10 color at index 2 (#2ca02c).</summary>
    public static Color C2 => Color.FromHex("#2ca02c");

    /// <summary>Gets the Category10 color at index 3 (#d62728).</summary>
    public static Color C3 => Color.FromHex("#d62728");

    /// <summary>Gets the Category10 color at index 4 (#9467bd).</summary>
    public static Color C4 => Color.FromHex("#9467bd");

    /// <summary>Gets the Category10 color at index 5 (#8c564b).</summary>
    public static Color C5 => Color.FromHex("#8c564b");

    /// <summary>Gets the Category10 color at index 6 (#e377c2).</summary>
    public static Color C6 => Color.FromHex("#e377c2");

    /// <summary>Gets the Category10 color at index 7 (#7f7f7f).</summary>
    public static Color C7 => Color.FromHex("#7f7f7f");

    /// <summary>Gets the Category10 color at index 8 (#bcbd22).</summary>
    public static Color C8 => Color.FromHex("#bcbd22");

    /// <summary>Gets the Category10 color at index 9 (#17becf).</summary>
    public static Color C9 => Color.FromHex("#17becf");

    /// <summary>Gets the CrissCross.Plot purple color (#67217a).</summary>
    public static Color ScottPlotPurple => Color.FromHex("#67217a");

    /// <summary>Gets the CrissCross.Plot pink color (#9a4993).</summary>
    public static Color ScottPlotPink => Color.FromHex("#9a4993");

    /// <summary>Returns colors with independently generated hues; near-matches may occur.</summary>
    /// <param name="count">Number of colors to generate; must be non-negative.</param>
    /// <returns>An empty array when <paramref name="count"/> is zero.</returns>
    public static Color[] RandomHue(int count)
    {
        var colors = new Color[count];

        for (int i = 0; i < count; i++)
        {
            colors[i] = Color.RandomHue();
        }

        return colors;
    }

    /// <summary>Returns maximum-saturation colors with evenly spaced hues.</summary>
    /// <param name="count">Number of colors to generate; must be non-negative.</param>
    /// <returns>An empty sequence when <paramref name="count"/> is zero.</returns>
    public static IEnumerable<Color> Rainbow(int count)
    {
        var colors = new Color[count];

        for (int i = 0; i < count; i++)
        {
            var hue = (float)i / count;
            const float saturation = 1;
            const float luminosity = 0.5F;
            colors[i] = Color.FromHSL(hue, saturation, luminosity);
        }

        return colors;
    }

    /// <summary>Returns the named colors exposed by this type and its standard and xkcd collections.</summary>
    /// <returns>A new list of fully qualified color names and their values.</returns>
    public static List<NamedColor> GetNamedColors()
    {
        List<NamedColor> colors = [];
        AddNamedColors(colors, "Colors.");
        WindowsStandardColors.AddNamedColors(colors, "Colors.Windows.");
        XkcdColors.AddNamedColors(colors, "Colors.Xkcd.");
        return colors;
    }

    /// <summary>Default Windows Colors.</summary>
    [NamedColorTable(typeof(WindowsStandardColors))]
    public partial class Windows : INamedColors;

    /// <summary>Colors from the xkcd color name survey https://xkcd.com/color/rgb/.</summary>
    [NamedColorTable(typeof(XkcdColors))]
    public partial class Xkcd : INamedColors;
}
