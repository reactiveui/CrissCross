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

/// <summary>Represents the Delta lookup-table colormap.</summary>
[System.Diagnostics.DebuggerDisplay("Delta: {Name}")]
public class Delta : IColormap
{
    /// <summary>The exact RGB samples for the palette lookup table.</summary>
    private static readonly Color[] _colors = ColormapSamples.Decode(
        """
        11204012214314224615244916254C17264F1928531A29561B2A591C2C5D1E2D601F2E6420306721316B22326F23337224357625367A25377E263882263A86273B89273D8D263E9125409424429623449821469A20499B1F4B9B1E4D9C1D4F9C
        1C529D1C549D1B569D1B589E1B5A9E1B5C9E1B5E9F1B609F1B629F1B649F1C66A01C68A01D6AA01E6CA11E6EA11F70A22072A22174A22276A32378A3247AA4257CA4267EA52780A52881A52A83A62B85A62C87A72D89A72F8BA8308DA8328FA9
        3391A93592AA3694AA3896AB3A98AB3C9AAC3E9CAC409EAD42A0AD44A1AE47A3AE49A5AE4CA7AF4FA9AF52AAB056ACB059AEB05DAFB160B1B164B2B268B4B26CB5B370B7B474B8B578BAB57CBBB680BDB784BEB888BFB98BC1BA8FC2BB93C4BD
        97C5BE9AC7BF9EC8C0A1CAC2A5CBC3A8CDC4ACCEC6AFD0C7B3D1C8B6D3CAB9D4CBBDD6CDC0D8CEC3D9D0C6DBD1CADDD3CDDED4D0E0D5D3E2D7D6E3D8D9E5DADCE7DBDFE9DCE3EBDEE6EDDFE9EEE0ECF0E1EFF2E2F2F4E3F6F6E4F9F8E5FCFAE6
        FFFDCDFEFAC9FCF8C5FBF6C0F9F3BCF8F1B8F7EEB4F6ECAFF4EAABF3E7A7F1E5A2F0E39EEFE19AEDDE96ECDC91EADA8DE9D889E7D684E6D480E4D27BE3CF77E1CD73DFCC6EDDCA6ADBC866D9C661D7C45DD5C259D3C155D1BF51CEBD4CCCBC48
        C9BA45C7B941C4B73DC1B639BEB436BBB332B8B22FB5B02BB2AF28AFAE25ACAD22A9AB1FA5AA1CA2A9199FA8179BA61498A51295A40F91A30D8EA20B8AA009879F08839E07809D067C9C06799A067599067198066E97076A950866940963930B
        5F920C5C900E588F0F548E11518C124D8B14498A164688174287193F851A3B841C38831D34811E317F202D7E212A7C22277B232479242178251E76261B7427187328167129136F29116D2A0F6C2B0E6A2B0D682B0C662C0B642C0B632C0B612D
        0B5F2D0C5D2D0C5B2D0D592D0E572D0F552C10542C11522C12502B134E2B144C2A144A2A154829164629174428174227184026183F25193D24193B2319392219372119352019331F19311E192F1C192D1B192C19192A18182817182615172413
        """u8);

    /// <summary>The palette used to map normalized positions to colors.</summary>
    private readonly CustomPalette _colormap;

    /// <summary>Initializes a new instance of the <see cref="Delta"/> class.</summary>
    public Delta() => _colormap = new(_colors);

    /// <summary>Gets the colormap name.</summary>
    public string Name => "Delta";

    /// <summary>Gets the color at the specified position.</summary>
    /// <param name="position">The position in the palette.</param>
    /// <returns>The color at the specified position.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public Color GetColor(double position) => _colormap.GetColor(position);
}
