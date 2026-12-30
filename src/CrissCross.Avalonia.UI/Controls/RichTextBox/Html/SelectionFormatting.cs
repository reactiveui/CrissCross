// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>What a selection holds before a format is toggled.</summary>
/// <param name="HasContent">Whether it has any visible text.</param>
/// <param name="Applied">Whether some of that text lacks the format.</param>
internal readonly record struct SelectionFormatting(bool HasContent, bool Applied);
