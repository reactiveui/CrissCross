// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

/*
--- NOTICE BEGIN ---
The MIT License (MIT)

Copyright (c) 2015 Kristen M. Thyng

Permission is hereby granted, free of charge, to any person obtaining a copy
of this software and associated documentation files (the "Software"), to deal
in the Software without restriction, including without limitation the rights
to use, copy, modify, merge, publish, distribute, sublicense, and/or sell
copies of the Software, and to permit persons to whom the Software is
furnished to do so, subject to the following conditions:

The above copyright notice and this permission notice shall be included in all
copies or substantial portions of the Software.

THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
FITNESS FOR A PARTICULAR PURPOSE AND NONINFRINGEMENT. IN NO EVENT SHALL THE
AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN THE
SOFTWARE.
--- NOTICE END ---
*/

using System.Runtime.CompilerServices;

namespace CrissCross.Plot.Colormaps;

/// <summary>Represents the Deep lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Deep: {Name}")]
public class Deep : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        FDFECCFBFDCBF9FCCAF7FBC8F5FAC7F3FAC6F1F9C5EFF8C4EDF7C3EBF7C1E9F6C0E7F5BFE5F4BEE3F4BDE1F3BCDFF2BBDDF2BADBF1B9D9F0B8D7EFB7D4EFB6D2EEB5D0EDB4CEECB3CCECB3CAEBB2C8EAB1C6EAB0C4E9AFC1E8AFBFE7AEBDE7AD
        BBE6ACB9E5ACB7E5ABB5E4AAB2E3AAB0E2A9AEE2A9ACE1A8AAE0A8A7E0A7A5DFA7A3DEA6A1DDA69FDDA59CDCA59ADBA598DAA496DAA494D9A492D8A490D7A48DD7A38BD6A389D5A387D4A385D3A383D3A381D2A37FD1A37DD0A37CCFA37ACEA3
        78CEA376CDA375CCA373CBA371CAA370C9A36EC8A36DC7A36BC6A36AC5A469C4A467C3A466C2A465C2A464C1A463C0A462BFA461BEA460BDA45FBCA45EBBA45DBAA45CB9A45BB8A45AB7A45AB6A459B4A458B3A458B2A457B1A456B0A456AFA4
        55AEA355ADA354ACA353ABA353AAA352A9A352A8A351A7A351A6A251A5A250A4A250A3A24FA2A24FA1A24FA0A24E9FA14E9EA14D9DA14D9CA14D9BA14C9AA04C99A04B98A04B97A04B96A04A959F4A949F4A939F49929F49919E49909E488F9E
        488E9E488D9D478C9D478B9D478A9D46899D46889C46879C45869C45859C45849B44839B44829B44819B44809B437F9A437E9A437D9A427C9A427B99427A994279994178994177994176984075984074984073984072984071973F70973F6F97
        3F6E973F6D973F6C963E6B963E6A963E69963E68963E67953E66953E65953E64953E63943E62943E61943E60943E5F933E5E933E5C933E5B933E5A923E59923E58923E57913E56913F55903F54903F538F3F528F3F508E404F8D404E8D404D8C
        404C8B414B8A414A8941498841488741478541468441458341448142438041427E41417D41407B41407A413F78413E76413D75403C73403C71403B70403A6E3F396C3F386B3F38693E37673E36663D35643D35623D34613C335F3C325D3B325C
        3B315A3A30583A3057392F55392E54382D52382D51372C4F362B4D362A4C352A4A35294934284734284633274432264332254131254030243E30233D2F223B2F223A2E21392D20372D1F362C1F342B1E332B1D322A1C30291C2F281B2D281A2C
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Deep"/> class.</summary>
    public Deep() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Deep";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
