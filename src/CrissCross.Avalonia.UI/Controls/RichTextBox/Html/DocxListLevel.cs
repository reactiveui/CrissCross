// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>How one level of a Word list is numbered.</summary>
/// <param name="Format">The Word number format.</param>
/// <param name="Start">The first number.</param>
internal readonly record struct DocxListLevel(string Format, string Start);
