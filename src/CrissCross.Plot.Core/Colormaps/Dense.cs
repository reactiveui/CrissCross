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

/// <summary>Represents the Dense lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Dense: {Name}")]
public class Dense : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        E6F1F1E4F0F0E3EFEFE1EEEFDFEDEEDDEDEDDCECEDDAEBECD8EAECD7E9EBD5E9EBD3E8EAD1E7EAD0E6E9CEE5E9CCE4E8CBE4E8C9E3E8C7E2E7C6E1E7C4E0E6C2DFE6C1DFE6BFDEE6BEDDE5BCDCE5BADBE5B9DAE4B7DAE4B6D9E4B4D8E4B2D7E4
        B1D6E3AFD5E3AED4E3ACD4E3ABD3E3A9D2E3A8D1E3A6D0E3A5CFE2A3CEE2A2CEE2A0CDE29FCCE29ECBE29CCAE29BC9E29AC8E298C7E297C6E296C5E294C5E293C4E292C3E290C2E28FC1E28EC0E28DBFE28CBEE28ABDE389BCE388BBE387BAE3
        86B9E385B8E384B7E383B6E382B5E381B4E380B3E37FB2E37FB1E47EB0E47DAFE47CAEE47BADE47BACE47AABE479AAE479A9E478A8E478A7E477A6E477A5E476A4E576A3E575A1E575A0E5759FE5759EE5749DE5749CE4749BE4749AE47498E4
        7397E47396E47395E47394E47393E37391E37390E3738FE3738EE2748DE2748BE2748AE27489E17488E17487E07485E07584DF7583DF7582DE7581DE757FDD757EDD767DDC767CDC767BDB7679DA7678DA7777D97776D87775D77773D77772D6
        7871D57870D4786FD3786ED2786CD2786BD1786AD07969CF7968CE7966CD7965CC7964CB7963CA7962C97961C87960C7795EC5795DC4795CC3795BC2795AC17959C07958BF7957BD7956BC7954BB7953BA7952B87951B77950B6794FB5784EB3
        784DB2784CB1784BAF784AAE7849AD7748AB7747AA7746A97745A77743A67642A57641A37640A2763FA0753E9F753D9D753C9C743B9B743B99743A9873399673389573379372369272359072348F71338D71328C70318A7030886F2F876F2E85
        6E2D846E2D826D2C816D2B7F6C2A7E6C297C6B287A6B28796A27776A267569257468247268247167236F67226D66216C65216A652068641F67631F65621E63621D62611D60601C5E5F1B5D5F1B5B5E1A595D1A585C19565B19545A18535A1851
        59175058174E57164C56164B5516495415485315465215445114435014414F14404E133E4D133D4B133B4A133A49123848123747123646123445113344113242113041112F40102E3F102D3E102B3C102A3B0F293A0F28390F27380F25360E24
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Dense"/> class.</summary>
    public Dense() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Dense";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
