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

/// <summary>Represents the Haline lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Haline: {Name}")]
public class Haline : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        2A186C2A196E2A19712B19732B19752C1A782C1A7A2D1A7D2D1A7F2D1B822E1B842E1B872E1C892E1C8C2E1C8E2E1D912E1D932E1E952E1E982E1F9A2D209C2D219D2C229F2B24A02A25A12927A22829A3262BA3252DA3242EA32230A32132A2
        2034A21E35A11D37A11C39A01B3AA0193C9F183D9E173F9E16409D15419C14439C13449B12459B11479A1048990F49990F4A980E4C970D4D970D4E960D4F960C50950C51950C52940C53940C54930D55930D56920D57920E58910E59910F5A91
        0F5B90105C90115D8F115E8F125F8F13608E14618E14628E15638E16638D17648D18658D18668C19678C1A688C1B698C1C6A8C1D6B8B1D6B8B1E6C8B1F6D8B206E8B216F8B22708A22718A23718A24728A25738A26748A26758A27768A287689
        2977892978892A79892B7A892B7B892C7C892D7C892D7D892E7E892F7F892F8089308189318289318288328388338488338588348688348788358888358988368988378A88378B88388C88388D88398E88398F883A90873A90873B91873B9287
        3C93873C94873D95873D96873E97873E98863F99863F9986409A86419B86419C85429D85429E85439F8543A08444A18444A28445A38446A48346A48347A58348A68248A78249A8824AA9814AAA814BAB814CAC804CAD804DAE7F4EAE7F4FAF7E
        50B07E51B17D51B27D52B37C53B47C54B57B55B67B56B77A57B87958B8795AB9785BBA775CBB775DBC765EBD755FBE7561BF7462BF7363C07265C17266C27168C37069C46F6BC46E6CC56E6EC66D70C76C71C86B73C86A75C96977CA6878CB68
        7ACB677CCC667ECD6580CE6482CE6384CF6286D06289D0618BD1608DD25F8FD25F92D35E94D35D97D45D99D45D9BD55C9ED65CA0D65CA3D75CA5D75CA8D85CAAD85CADD85CAFD95DB1D95DB4DA5EB6DA5FB8DB60BBDB61BDDC62BFDC63C1DD64
        C4DD65C6DE66C8DE67CADF69CCDF6ACEE06CD0E06DD2E16FD4E170D6E272D8E273DAE375DCE377DEE479E0E57AE1E57CE3E67EE5E680E7E781E9E783EBE885ECE987EEE989F0EA8AF2EA8CF3EB8EF5EC90F7EC92F8ED94FAEE96FCEE98FDEF9A
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Haline"/> class.</summary>
    public Haline() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Haline";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
