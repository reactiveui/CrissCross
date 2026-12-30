// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The measured lines of one section.</summary>
/// <param name="Lines">The lines.</param>
/// <param name="BaseTop">The height of the document above the first line.</param>
internal readonly record struct SectionLines(List<DocumentPageLayout.MeasuredLine> Lines, double BaseTop);
