// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A list that is open in the HTML being written.</summary>
/// <param name="Id">The numbering instance.</param>
/// <param name="Tag">The HTML list element.</param>
internal readonly record struct DocxOpenList(string Id, string Tag);
