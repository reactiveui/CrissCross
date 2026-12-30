// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the html rtf edge tests share.</summary>
internal static class HtmlRtfEdgePropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 1_000;

    /// <summary>The number of groups inside the outer one in the nested case.</summary>
    internal const int Deepest = 2;

    /// <summary>A format which has no name.</summary>
    internal const int UnknownFormat = 99;

    /// <summary>The number of bytes an image may have in the oversized case.</summary>
    internal const int SmallImage = 4;

    /// <summary>Gets HTML which exercises a corner of the parser, the normalizer or the RTF writer.</summary>
    internal static IReadOnlyList<string> Html =>
    [
        "<div style='page-break-before:always'></div><br>x",
        "<p style='break-before:page'><br>a</p><br style='page-break-before:always'>",
        "<p>\\{}\t\r\n\u00e9\u2028\U0001F600</p>",
        "<table><tr><td style='border:none'>a</td><td style='border:hidden 0'>b</td></tr><tr><td style='border:2px double red'>c</td></tr></table>",
        "<table><tr><td style='border:dashed dotted'>a</td><td style='border:solid groove 1pt'>b</td></tr></table>",
        "<table><tr><script></script><template></template><td rowspan='2'>a</td><td>b</td></tr><tr></tr><tr><td>c</td><td>d</td><td>e</td></tr></table>",
        "<ol><li>a</li></ol><ul><li>b</li></ul><li>loose</li>",
        "<img><img src=''><p></p><pre>\r\n</pre>",
        "<v:imagedata src='x.png'>kept</v:imagedata>",
        "<svg><plaintext>a</plaintext></svg>\n<plaintext style='color:red'>b",
        "<html><head><style>#i{color:red}.c{color:blue}p{color:green}</style></head><body>\n<p id='i' class='c'>x</p>\n</body></html>",
        "<html><frameset></frameset></html>\n",
        "<frameset>\n</frameset>",
        "<a x=",
        "<a x=\"",
        "</",
        "<pre>\r",
        "<pre>",
        "<!x><?y></1>",
        "<p>a&#13;b</p>\n<plaintext>c",
        "<p>a\u0001&#13;b</p><table><tr><td style='border:0 solid'>a</td><td style='border:1 0px'>b</td></tr></table>",
        "<style>p>span{color:red}a:hover{color:red}[x]{color:red}.a-b_c,*,#i-1{color:blue}p span{color:red}</style><p class='a-b_c'>x</p>",
    ];

    /// <summary>Gets RTF which exercises a corner of the reader.</summary>
    internal static IReadOnlyList<string> Rtf =>
    [
        "{\\rtf1{}{\\*\\shppict{\\pict}}{\\*\\nesttableprops}{\\*}a}",
        "{\\rtf1\\trowd\\cellx100\\intbl a\\cell\\row\\pard\\intbl\\itap2 b\\par}",
        "{\\rtf1\\trowd\\cellx100\\intbl a\\cell\\row\\itap2 b\\nestcell\\nestrow}",
        "{\\rtf1\\intbl\\cell}",
        "{\\rtf1\\intbl a\\nestcell\\row}",
        "{\\rtf1\\trowd\\trowd\\cellx100\\intbl\\trowd\\cellx200 a\\cell\\row}",
        "{\\rtf1\\uc1\\u233?\\fs24\\cf1\\highlight1\\b\\i\\ul\\strike\\qc\\ql\\qr\\qj\\f0\\plain\\nope x}",
        "{\\rtf1",
        "x",
        "{\\rtf1\\ansicpg1251\\'e9 a}",
        "{\\rtf1{\\object a}}",
        "{\\rtf1{\\field{\\*\\fldinst PAGE}{\\fldrslt 1}}}",
        "{\\rtf1{\\pict\\wmetafile8 00}}",
    ];
}
