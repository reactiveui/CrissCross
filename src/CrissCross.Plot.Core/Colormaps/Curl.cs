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

/// <summary>Represents the Curl lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Curl: {Name}")]
public class Curl : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        151D44151F4516214616234717254817274918294A182B4B182D4C192F4D19314F1A33501A35511A36521B38531B3A541B3C561B3E571C40581C42591C435A1C455B1C475D1C495E1C4B5F1C4C601C4E611C50621C52631C54651B56661B5867
        1B59681A5B691A5D6A1A5F6B19616C19636D18656E17666F176870166A71156C72146E73147074137275127476127676117777117978117B79117D79117F7A12817B13837B14847C16867C17887D1A8A7D1C8C7E1F8D7E228F7E25917F29937F
        2C947F3096803498803899813B9B813F9C81439E82479F824BA18350A28454A48457A5855BA6865FA88763A98867AB896BAC8A6FAD8B72AF8C76B08D7AB18E7DB39081B49185B59388B7948BB8968FBA9792BB9996BC9B99BE9D9CBF9FA0C0A0
        A3C2A2A6C3A4A9C5A6ACC6A9B0C8ABB3C9ADB6CBAFB9CCB2BCCEB4BFCFB6C2D1B9C5D2BBC8D4BECBD5C0CED7C3D1D8C5D3DAC8D6DCCBD9DDCDDCDFD0DFE1D3E2E2D6E4E4D8E7E6DBEAE8DEEDEAE1F0EBE4F2EDE7F5EFEAF8F1EDFBF3F0FDF5F3
        FEF6F5FCF4F1FBF1EEFAEFEBF9ECE7F8EAE4F6E7E1F5E5DDF4E2DAF3E0D6F2DDD3F2DBD0F1D8CCF0D6C9EFD3C6EED1C3EDCFBFECCCBCECCAB9EBC7B6EAC5B3E9C2AFE9C0ACE8BDA9E7BBA6E7B8A3E6B6A0E5B39DE5B19AE4AE98E3AC95E3A992
        E2A78FE1A48DE1A28AE09F88E09D85DF9A83DE9880DE957EDD937CDC907ADB8E78DB8B76DA8974D98672D88471D7816FD67F6ED67C6CD57A6BD4776AD37569D27268D07067CF6E66CE6B65CD6964CC6764CA6463C96263C86062C65D62C55B61
        C35961C25761C05561BF5360BD5160BB4E60BA4C60B84A60B64860B44660B34460B14260AF4160AD3F60AB3D60A93B60A73960A53760A33660A134609F32609D30609B2F60992D61972B61952A619228619027608E25608C2460892260872160
        852060821F60801D5F7D1C5F7B1B5E781A5E76195D73195D71185C6E175B6C175A6916596616586415576115565E14555C145359145257135054134E51134D4F124B4C12494912474711454411434210413F103F3D0F3D3A0F3B380E39350D36
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Curl"/> class.</summary>
    public Curl() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Curl";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
