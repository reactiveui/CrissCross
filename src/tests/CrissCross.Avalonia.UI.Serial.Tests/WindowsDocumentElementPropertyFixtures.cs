// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.Versioning;
using Avalonia.Automation.Peers;
using Avalonia.Media;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
using CrissCross.Reactive.Avalonia.UI.Controls.Automation.Windows;
#else
using CrissCross.Avalonia.UI.Controls;
using CrissCross.Avalonia.UI.Controls.Automation.Windows;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the windows document element tests share.</summary>
[SupportedOSPlatform("windows")]
internal static class WindowsDocumentElementPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 200;

    /// <summary>The first pattern identifier.</summary>
    internal const int FirstPattern = 10_000;

    /// <summary>The last pattern identifier.</summary>
    internal const int LastPattern = 10_020;

    /// <summary>The identifier of the grid pattern.</summary>
    internal const int GridPatternId = 10_006;

    /// <summary>The identifier of the grid item pattern.</summary>
    internal const int GridItemPatternId = 10_007;

    /// <summary>The identifier of the table pattern.</summary>
    internal const int TablePatternId = 10_012;

    /// <summary>The identifier of the table item pattern.</summary>
    internal const int TableItemPatternId = 10_013;

    /// <summary>The identifier of the text pattern.</summary>
    internal const int TextPatternId = 10_014;

    /// <summary>The first text attribute identifier.</summary>
    internal const int FirstAttribute = 40_000;

    /// <summary>The last text attribute identifier.</summary>
    internal const int LastAttribute = 40_040;

    /// <summary>The identifier of the font name attribute.</summary>
    internal const int FontName = 40_005;

    /// <summary>The identifier of the font weight attribute.</summary>
    internal const int FontWeightId = 40_007;

    /// <summary>The identifier of the colour of text.</summary>
    internal const int Foreground = 40_008;

    /// <summary>A table whose second row is one cell short, followed by text.</summary>
    internal const string Ragged = "<table><tr><th>a</th><th><b>b</b></th></tr><tr><td><img src='data:image/png;base64,AA' alt='i'></td></tr></table><p>after</p>";
}
