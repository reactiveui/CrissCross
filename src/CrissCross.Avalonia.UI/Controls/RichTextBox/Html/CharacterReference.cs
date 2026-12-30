// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A character reference, such as an ampersand escape, as read from the source.</summary>
/// <param name="End">The index after the reference.</param>
/// <param name="Decoded">The text it draws, or null when it is not a reference.</param>
internal readonly record struct CharacterReference(int End, string? Decoded);
