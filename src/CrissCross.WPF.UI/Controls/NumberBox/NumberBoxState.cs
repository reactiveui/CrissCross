// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The changing state of a <see cref="NumberBox"/>.</summary>
/// <param name="IsPasting">Set while WPF reports a paste, before the text holds the pasted data.</param>
internal readonly record struct NumberBoxState(bool IsPasting);
