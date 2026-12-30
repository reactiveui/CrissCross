// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls.BBCode;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks that only the exact tag names are drawn as tags.</summary>
public sealed partial class BbCodeRendererPropertyTests
{
    /// <summary>The tags the renderer draws.</summary>
    private static readonly string[] Known =
    [
        "b", "strong", "i", "em", "u", "ins", "s", "strike", "del", "sup", "sub", "color", "font", "size", "style", "br", "hr", "line",
        "url", "link", "email", "mail", "img", "image", "quote", "q", "spoiler", "spoil", "hide", "blur", "noparse", "code", "c", "pre",
        "nfo", "ul", "ol", "list", "table", "pipes", "left", "center", "right", "justify", "align", "p", "paragraph", "h1", "h2", "h3",
        "h4", "h5", "h6", "header", "heading", "rate", "rating", "youtube", "gvideo", "video", "bbvideo", "li", "row", "tr", "td", "th",
    ];

    /// <summary>Verifies a tag whose name is one character away from a known one is written out as it came.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Render_WritesOutANameThatOnlyResemblesATag()
    {
        await Assert.That(Holds()).IsTrue();

        static bool Holds()
        {
            foreach (var name in Known)
            {
                for (var i = 0; i < name.Length; i++)
                {
                    var near = $"{name[..i]}z{name[(i + 1)..]}";
                    var markup = $"[{near}]x[/{near}]";

                    // "size" already holds the changed letter in one place.
                    if (near != name && Text(markup) != markup)
                    {
                        return false;
                    }
                }
            }

            return true;
        }
    }

    /// <summary>Verifies a renderer needs the block it draws for.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Constructor_NeedsABlock() =>
        await Assert.That(static () => new BbCodeRenderer(null!, ControlResourceLimits.Default)).Throws<ArgumentNullException>();
}
