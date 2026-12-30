// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia;
using Avalonia.Interactivity;
using Avalonia.Threading;
using Avalonia.VisualTree;
using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the rich text parts tests share.</summary>
internal static class RichTextPartsPropertyFixtures
{
    /// <summary>The number of values each property is given.</summary>
    internal const int Samples = 300;

    /// <summary>The width and height of a page.</summary>
    internal const double PageSize = 100;

    /// <summary>Half of a page.</summary>
    internal const double HalfPage = 50;

    /// <summary>The most bytes a text file is given.</summary>
    internal const int MostBytes = 9;

    /// <summary>The largest limit a text file is read with.</summary>
    internal const int MostLimit = 30;

    /// <summary>The bytes of a replacement character.</summary>
    internal const int ReplacementBytes = 3;

    /// <summary>The most characters selected.</summary>
    internal const int MostSelected = 4;

    /// <summary>The content height of a short page.</summary>
    internal const double ShortPage = 2;

    /// <summary>Tells whether a padding edge is a length.</summary>
    /// <param name="value">The edge.</param>
    /// <returns><see langword="true"/> when it is finite and not negative.</returns>
    internal static bool IsRoom(double value) => double.IsFinite(value) && value >= 0;
}
