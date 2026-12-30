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

/// <summary>Represents the Algae lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Algae: {Name}")]
public class Algae : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        D7F9D0D6F8CED4F7CDD3F6CBD2F5CAD1F4C8CFF4C7CEF3C5CDF2C4CCF1C3CAF0C1C9EFC0C8EEBEC7EDBDC5ECBBC4EBBAC3EBB9C2EAB7C0E9B6BFE8B4BEE7B3BDE6B1BBE5B0BAE4AFB9E4ADB8E3ACB6E2ABB5E1A9B4E0A8B2DFA6B1DEA5B0DEA4
        AFDDA2ADDCA1ACDBA0ABDA9EAADA9DA8D99CA7D89AA6D799A4D698A3D596A2D595A0D4949FD3929ED2919DD1909BD18F9AD08D99CF8C97CE8B96CD8A95CD8893CC8792CB8691CA858FCA838EC9828CC8818BC7808AC77E88C67D87C57C85C47B
        84C47A83C37981C27780C1767EC1757DC0747BBF737ABE7278BE7177BD6F75BC6E74BB6D72BB6C71BA6B6FB96A6EB9696CB8686BB76769B66667B66566B56464B46362B46261B3615FB2605DB25F5BB15E5AB05D58AF5D56AF5C54AE5B52AD5A
        50AD594EAC594CAB584AAB5748AA5746A95644A85542A8553FA7543DA6543BA65439A55337A45334A35332A35230A2522EA1522CA0522AA052289F51269E51249D51229C51209C511E9B511C9A511B9951199851189750169650159650139550
        1294501093500F92500E91500D904F0C8F4F0B8F4F0A8E4F098D4F098C4F088B4E088A4E07894E07884E07874D07864D07864D07854D07844D07834C07824C08814C08804B087F4B097E4B097D4B0A7C4A0A7C4A0B7B4A0B7A490C79490C7849
        0D77480D76480E75480E74470F73470F7347107246107146117045116F45126E45126D44126C44136B43136A43146A4314694214684215674115664115654016644016634016623F17623F17613E17603E175F3D185E3D185D3C185C3C185B3B
        185B3B195A3A19593A1958391957391956381955381954371954371A53361A52351A51351A50341A4F341A4E331A4D331A4D321A4C321A4B311A4A301A49301A482F1A472F1A472E1A462E1A452D1A442C1A432C19422B19412B19402A194029
        193F29193E28193D27193C27183B26183B26183A2518392418382418372317362217352217352117342017332016321F16311E16301E162F1D152F1C152E1C152D1B142C1A142B1A142A19142918132918132817132716122616122515122414
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Algae"/> class.</summary>
    public Algae() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Algae";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
