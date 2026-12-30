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

/// <summary>Represents the Balance lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Balance: {Name}")]
public class Balance : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        181C43191E461A1F491B214C1C224F1D23521E25551F265820275B21295F212A62222B65232D69242E6C252F6F25307326327627337A27347D283681283784293888293A8C293B8F293C93293E97293F9A29409E2942A22843A52745A92647AC
        2548B0234AB3214CB61F4EB81C50BA1952BC1655BD1357BE1059BE0D5BBE0C5EBE0A60BE0A62BE0A64BE0B66BD0D68BD0F6ABD116CBC136EBC1670BC1972BB1B74BB1E76BB2178BB237ABA267BBA297DBA2B7FBA2E81BA3083BA3384BA3686BA
        3888BA3B89BA3E8BBA408DBA438FBA4690BA4892BA4B94BA4E95BA5197BA5399BA569ABB599CBB5C9DBB5F9FBB62A0BB65A2BC68A4BC6BA5BC6EA7BD71A8BD75AABE78ABBE7BACBF7EAEBF81AFC085B1C088B2C18BB4C28EB5C391B7C394B8C4
        98BAC59BBBC69EBCC7A1BEC8A4BFC9A7C1CAAAC2CBADC4CCB0C5CDB3C7CEB6C9CFB9CAD0BCCCD2BFCDD3C1CFD4C4D0D5C7D2D7CAD4D8CDD5D9D0D7DAD3D9DCD5DADDD8DCDEDBDEE0DEE0E1E1E1E3E3E3E4E6E5E6E9E7E7EBE9E9EEEAEAF1ECEC
        F1ECEBF0EAE9EFE8E6EEE5E3EDE3E0ECE0DEEBDEDBEADCD8E9D9D5E8D7D2E7D5CFE6D2CDE5D0CAE5CEC7E4CBC4E3C9C1E2C7BEE1C4BBE1C2B8E0C0B5DFBDB2DFBBB0DEB9ADDDB6AADCB4A7DCB2A4DBAFA1DAAD9EDAAB9BD9A998D8A696D8A493
        D7A290D69F8DD69D8AD59B87D49984D39681D3947FD2927CD18F79D18D76D08B73CF8970CF866ECE846BCD8268CD7F65CC7D63CB7B60CA795DCA765BC97458C87255C76F53C76D50C66B4DC5684BC46648C36346C36143C25F41C15C3FC05A3C
        BF573ABE5538BE5236BD5034BC4D32BB4B30BA482EB9452CB8432BB74029B63D28B43B27B33826B23525B13325AF3024AE2E24AC2B24AB2924A92624A72424A52125A31F25A11D259F1B269D19269B1727991627971428941328921228901029
        8D10298B0F29880F29860E29830E29800E297E0E297B0E29780E28760E28730E27700E276D0E266B0F25680F25650F24630E23600E225E0E215B0E20580E1F560E1E530D1D510D1C4E0D1B4B0C19490C18460B17440B16410A143F0A133C0912
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Balance"/> class.</summary>
    public Balance() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Balance";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
