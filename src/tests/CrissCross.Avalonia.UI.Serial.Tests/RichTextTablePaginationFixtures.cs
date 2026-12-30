// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text table pagination tests share.</summary>
internal static class RichTextTablePaginationFixtures
{
    /// <summary>Table sheets provide room for individual rows.</summary>
    internal const double PageWidth = 240;

    /// <summary>The printable height can contain one ordinary row.</summary>
    internal const double PageHeight = 60;

    /// <summary>The sheet margin.</summary>
    internal const double Margin = 10;

    /// <summary>The caret midpoint fraction.</summary>
    internal const double Half = 0.5;
}
