// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A drawn character to look for in the source.</summary>
/// <param name="Character">The character.</param>
/// <param name="Start">Where the search starts.</param>
/// <param name="Limit">Where the search stops.</param>
internal readonly record struct SourceSearch(char Character, int Start, int Limit);
