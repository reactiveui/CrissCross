// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text box review tests share.</summary>
internal static class RichTextBoxReviewFixtures
{
    /// <summary>The page width value used by these tests.</summary>
    internal const double PageWidth = 400;

    /// <summary>The page height value used by these tests.</summary>
    internal const double PageHeight = 500;

    /// <summary>The page padding value used by these tests.</summary>
    internal const double PagePadding = 30;

    /// <summary>The available width value used by these tests.</summary>
    internal const double AvailableWidth = 800;

    /// <summary>The first page index value used by these tests.</summary>
    internal const int FirstPageIndex = 0;

    /// <summary>The insertion position value used by these tests.</summary>
    internal const int InsertionPosition = 2;

    /// <summary>The replacement length value used by these tests.</summary>
    internal const int ReplacementLength = 3;

    /// <summary>The deletion start value used by these tests.</summary>
    internal const int DeletionStart = 5;

    /// <summary>The deletion length value used by these tests.</summary>
    internal const int DeletionLength = 6;

    /// <summary>The three pages value used by these tests.</summary>
    internal const int ThreePages = 3;
}
