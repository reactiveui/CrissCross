// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text conversion edge tests share.</summary>
internal static class RichTextConversionEdgeFixtures
{
    /// <summary>The depth of nesting that Markdown refuses.</summary>
    internal const int TooDeep = 10_000;

    /// <summary>The number of parts two borders split the markup into.</summary>
    internal const int PartsAroundTwoBorders = 3;
}
