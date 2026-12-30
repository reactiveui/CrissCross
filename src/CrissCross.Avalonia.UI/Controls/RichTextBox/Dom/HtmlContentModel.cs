// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>How the tokenizer reads what follows a start tag.</summary>
internal enum HtmlContentModel
{
    /// <summary>Markup and character references are read.</summary>
    Data = 0,

    /// <summary>Character references are read, and the only tag is the end tag of the element.</summary>
    RcData = 1,

    /// <summary>The only tag is the end tag of the element.</summary>
    RawText = 2,

    /// <summary>As raw text, except that an end tag inside a comment inside the script does not end it.</summary>
    Script = 3,

    /// <summary>Everything that follows is text.</summary>
    PlainText = 4,
}
