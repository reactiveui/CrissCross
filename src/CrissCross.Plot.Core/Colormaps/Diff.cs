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

/// <summary>Represents the Diff lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Diff: {Name}")]
public class Diff : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        0823400925420A26440B28450C2A470C2C490D2D4B0E2F4D0F314F103251113453113655123756133958143B5A143D5C153E5E16405F1742611843631945641A47661B48671D4A681F4C69214D6A244F6B26506C28526D2B536E2D556F2F5670
        315871345973365B74385C753A5E763C5F773E617841627943647A45657B47677D49687E4B6A7F4D6B804F6D81516E825370845571855873865A74875C76885E788A60798B627B8C647C8D667E8E687F906A81916C82926E8494708695728796
        748997768A99788C9A7B8D9B7D8F9D7F919E81929F8394A18596A28797A38999A58B9AA68D9CA78F9EA9929FAA94A1AC96A3AD98A5AF9AA6B09CA8B19EAAB3A0ABB4A3ADB6A5AFB7A7B1B9A9B2BAABB4BCAEB6BDB0B8BFB2BAC0B4BBC2B6BDC4
        B9BFC5BBC1C7BDC3C8BFC5CAC2C6CCC4C8CDC6CACFC8CCD1CBCED2CDD0D4CFD2D6D2D4D7D4D6D9D6D8DBD9DADDDBDCDEDDDEE0E0E0E2E2E2E3E4E3E5E6E5E7E8E7E8EBE9EAECEAEBEEECECF0EDEEF1EEEFF3EFEFF4F0F0F5F1F0F5F1F0F6F1F0
        F6F1F0F5F1EFF5F0EEF4EFEDF3EEEBF2EDE9F1EBE8EFEAE5EEE8E3ECE6E1EAE5DFE8E3DCE7E1DAE5DFD7E3DDD4E1DBD2DFD9CFDDD7CDDBD5CAD9D3C7D7D1C5D5CFC2D3CDC0D2CBBDD0C9BBCEC7B8CCC5B5CAC3B3C8C1B0C7BFAEC5BDABC3BBA9
        C1B9A6BFB7A4BEB5A1BCB39FBAB19DB9B09AB7AE98B5AC95B3AA93B2A890B0A68EAEA58CADA389ABA187A99F85A89D82A69C80A49A7DA3987BA19679A095769E93749C91729B8F70998E6D988C6B968A699589679387649185629084608E825E
        8D805B8B7F598A7D57887B55877A5385785083764E82754C80734A7F72487D70467C6E437A6D41796B3F776A3D76683B7466397265377163356F62336E60306C5F2E6A5D2C685C2B675A296559276358266156255F55245D54235B5222595121
        574F20554E20534D1F514B1E4F4A1D4D481D4B471C49451B47441A45431A434119424018403E173E3D163C3B163A3A153839143637133436123334123133112F31102D300F2B2E0E292D0D272B0C262A0B24280A2227092025091E24081C2207
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Diff"/> class.</summary>
    public Diff() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Diff";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
