// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.IO;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI;
using CrissCross.Reactive.WPF.UI.Controls;
using CrissCross.Reactive.WPF.UI.Controls.BBCode;
using CrissCross.Reactive.WPF.UI.Controls.Decoding;
#else
using CrissCross.WPF.UI;
using CrissCross.WPF.UI.Controls;
using CrissCross.WPF.UI.Controls.BBCode;
using CrissCross.WPF.UI.Controls.Decoding;
#endif
using Image = System.Windows.Controls.Image;
using Window = System.Windows.Window;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>What the parallel and the serial checks of the class both use.</summary>
public sealed partial class ControlResourceLimitsPropertyTests
{
    /// <summary>The number of cases that each open a window, a socket or a queue.</summary>
    private const int Cases = 6;

    /// <summary>Renders markup and reads the text shown.</summary>
    /// <param name="markup">The markup.</param>
    /// <param name="own">The block's limits, or null to follow the default.</param>
    /// <returns>The text.</returns>
    private static string Rendered(string markup, ControlResourceLimits? own)
    {
        var block = new BBCodeBlock { ResourceLimits = own, BBCode = markup };
        return new TextRange(block.ContentStart, block.ContentEnd).Text;
    }

    /// <summary>Makes bold tags inside one another around one letter.</summary>
    /// <param name="depth">The number of tags.</param>
    /// <returns>The markup.</returns>
    private static string Nested(int depth)
    {
        System.Text.StringBuilder markup = new();
        for (var i = 0; i < depth; i++)
        {
            _ = markup.Append("[b]");
        }

        _ = markup.Append('x');
        for (var i = 0; i < depth; i++)
        {
            _ = markup.Append("[/b]");
        }

        return markup.ToString();
    }
}
