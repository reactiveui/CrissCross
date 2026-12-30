// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A Word run property and its value.</summary>
/// <param name="Property">The property name, or an empty string.</param>
/// <param name="Value">The value.</param>
internal readonly record struct DocxRunProperty(string Property, string Value);
