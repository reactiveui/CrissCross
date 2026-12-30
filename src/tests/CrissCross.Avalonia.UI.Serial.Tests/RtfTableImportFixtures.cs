// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rtf table import tests share.</summary>
internal static class RtfTableImportFixtures
{
    /// <summary>The number of cells remaining after a merge.</summary>
    internal const int MergedCellCount = 2;

    /// <summary>The HTML cell style attribute.</summary>
    internal const string StyleAttribute = "style";

    /// <summary>The HTML column span attribute.</summary>
    internal const string ColumnSpanAttribute = "colspan";
}
