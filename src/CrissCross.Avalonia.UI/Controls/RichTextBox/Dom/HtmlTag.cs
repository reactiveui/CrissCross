// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The element names that the parser reads in their own way. Each is named for the element in lower case.</summary>
internal enum HtmlTag
{
    /// <summary>Any other name.</summary>
    Unknown = 0,

    /// <summary>The a element.</summary>
    A = 1,

    /// <summary>The address element.</summary>
    Address = 2,

    /// <summary>The annotation-xml element of a formula.</summary>
    AnnotationXml = 3,

    /// <summary>The applet element.</summary>
    Applet = 4,

    /// <summary>The area element.</summary>
    Area = 5,

    /// <summary>The article element.</summary>
    Article = 6,

    /// <summary>The aside element.</summary>
    Aside = 7,

    /// <summary>The b element.</summary>
    B = 8,

    /// <summary>The base element.</summary>
    Base = 9,

    /// <summary>The basefont element.</summary>
    Basefont = 10,

    /// <summary>The bgsound element.</summary>
    Bgsound = 11,

    /// <summary>The big element.</summary>
    Big = 12,

    /// <summary>The blockquote element.</summary>
    Blockquote = 13,

    /// <summary>The body element.</summary>
    Body = 14,

    /// <summary>The br element.</summary>
    Br = 15,

    /// <summary>The button element.</summary>
    Button = 16,

    /// <summary>The caption element.</summary>
    Caption = 17,

    /// <summary>The center element.</summary>
    Center = 18,

    /// <summary>The code element.</summary>
    Code = 19,

    /// <summary>The col element.</summary>
    Col = 20,

    /// <summary>The colgroup element.</summary>
    Colgroup = 21,

    /// <summary>The dd element.</summary>
    Dd = 22,

    /// <summary>The desc element of a drawing.</summary>
    Desc = 23,

    /// <summary>The details element.</summary>
    Details = 24,

    /// <summary>The dialog element.</summary>
    Dialog = 25,

    /// <summary>The dir element.</summary>
    Dir = 26,

    /// <summary>The div element.</summary>
    Div = 27,

    /// <summary>The dl element.</summary>
    Dl = 28,

    /// <summary>The dt element.</summary>
    Dt = 29,

    /// <summary>The em element.</summary>
    Em = 30,

    /// <summary>The embed element.</summary>
    Embed = 31,

    /// <summary>The fieldset element.</summary>
    Fieldset = 32,

    /// <summary>The figcaption element.</summary>
    Figcaption = 33,

    /// <summary>The figure element.</summary>
    Figure = 34,

    /// <summary>The font element.</summary>
    Font = 35,

    /// <summary>The footer element.</summary>
    Footer = 36,

    /// <summary>The foreignObject element of a drawing.</summary>
    ForeignObject = 37,

    /// <summary>The form element.</summary>
    Form = 38,

    /// <summary>The frame element.</summary>
    Frame = 39,

    /// <summary>The frameset element.</summary>
    Frameset = 40,

    /// <summary>The h1 element.</summary>
    H1 = 41,

    /// <summary>The h2 element.</summary>
    H2 = 42,

    /// <summary>The h3 element.</summary>
    H3 = 43,

    /// <summary>The h4 element.</summary>
    H4 = 44,

    /// <summary>The h5 element.</summary>
    H5 = 45,

    /// <summary>The h6 element.</summary>
    H6 = 46,

    /// <summary>The head element.</summary>
    Head = 47,

    /// <summary>The header element.</summary>
    Header = 48,

    /// <summary>The hgroup element.</summary>
    Hgroup = 49,

    /// <summary>The hr element.</summary>
    Hr = 50,

    /// <summary>The html element.</summary>
    Html = 51,

    /// <summary>The i element.</summary>
    I = 52,

    /// <summary>The iframe element.</summary>
    Iframe = 53,

    /// <summary>The image tag, which is read as img.</summary>
    Image = 54,

    /// <summary>The img element.</summary>
    Img = 55,

    /// <summary>The input element.</summary>
    Input = 56,

    /// <summary>The keygen element.</summary>
    Keygen = 57,

    /// <summary>The li element.</summary>
    Li = 58,

    /// <summary>The link element.</summary>
    Link = 59,

    /// <summary>The listing element.</summary>
    Listing = 60,

    /// <summary>The main element.</summary>
    Main = 61,

    /// <summary>The malignmark element of a formula.</summary>
    Malignmark = 62,

    /// <summary>The marquee element.</summary>
    Marquee = 63,

    /// <summary>The math element.</summary>
    Math = 64,

    /// <summary>The menu element.</summary>
    Menu = 65,

    /// <summary>The meta element.</summary>
    Meta = 66,

    /// <summary>The mglyph element of a formula.</summary>
    Mglyph = 67,

    /// <summary>The mi element of a formula.</summary>
    Mi = 68,

    /// <summary>The mn element of a formula.</summary>
    Mn = 69,

    /// <summary>The mo element of a formula.</summary>
    Mo = 70,

    /// <summary>The ms element of a formula.</summary>
    Ms = 71,

    /// <summary>The mtext element of a formula.</summary>
    Mtext = 72,

    /// <summary>The nav element.</summary>
    Nav = 73,

    /// <summary>The nobr element.</summary>
    Nobr = 74,

    /// <summary>The noembed element.</summary>
    Noembed = 75,

    /// <summary>The noframes element.</summary>
    Noframes = 76,

    /// <summary>The noscript element.</summary>
    Noscript = 77,

    /// <summary>The object element.</summary>
    Object = 78,

    /// <summary>The ol element.</summary>
    Ol = 79,

    /// <summary>The optgroup element.</summary>
    Optgroup = 80,

    /// <summary>The option element.</summary>
    Option = 81,

    /// <summary>The p element.</summary>
    P = 82,

    /// <summary>The param element.</summary>
    Param = 83,

    /// <summary>The plaintext element.</summary>
    Plaintext = 84,

    /// <summary>The pre element.</summary>
    Pre = 85,

    /// <summary>The rb element.</summary>
    Rb = 86,

    /// <summary>The rp element.</summary>
    Rp = 87,

    /// <summary>The rt element.</summary>
    Rt = 88,

    /// <summary>The rtc element.</summary>
    Rtc = 89,

    /// <summary>The ruby element.</summary>
    Ruby = 90,

    /// <summary>The s element.</summary>
    S = 91,

    /// <summary>The script element.</summary>
    Script = 92,

    /// <summary>The search element.</summary>
    Search = 93,

    /// <summary>The section element.</summary>
    Section = 94,

    /// <summary>The select element.</summary>
    Select = 95,

    /// <summary>The small element.</summary>
    Small = 96,

    /// <summary>The source element.</summary>
    Source = 97,

    /// <summary>The span element.</summary>
    Span = 98,

    /// <summary>The strike element.</summary>
    Strike = 99,

    /// <summary>The strong element.</summary>
    Strong = 100,

    /// <summary>The style element.</summary>
    Style = 101,

    /// <summary>The sub element.</summary>
    Sub = 102,

    /// <summary>The summary element.</summary>
    Summary = 103,

    /// <summary>The sup element.</summary>
    Sup = 104,

    /// <summary>The svg element.</summary>
    Svg = 105,

    /// <summary>The table element.</summary>
    Table = 106,

    /// <summary>The tbody element.</summary>
    Tbody = 107,

    /// <summary>The td element.</summary>
    Td = 108,

    /// <summary>The template element.</summary>
    Template = 109,

    /// <summary>The textarea element.</summary>
    Textarea = 110,

    /// <summary>The tfoot element.</summary>
    Tfoot = 111,

    /// <summary>The th element.</summary>
    Th = 112,

    /// <summary>The thead element.</summary>
    Thead = 113,

    /// <summary>The title element.</summary>
    Title = 114,

    /// <summary>The tr element.</summary>
    Tr = 115,

    /// <summary>The track element.</summary>
    Track = 116,

    /// <summary>The tt element.</summary>
    Tt = 117,

    /// <summary>The u element.</summary>
    U = 118,

    /// <summary>The ul element.</summary>
    Ul = 119,

    /// <summary>The var element.</summary>
    Var = 120,

    /// <summary>The wbr element.</summary>
    Wbr = 121,

    /// <summary>The xmp element.</summary>
    Xmp = 122,
}
