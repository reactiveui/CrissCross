// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A bookmark that spans one or more HTML elements.</summary>
/// <param name="Id">The Word identifier.</param>
/// <param name="Remaining">The number of elements still to end it.</param>
internal readonly record struct DocxBookmarkRange(string Id, int Remaining);
