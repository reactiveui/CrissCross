// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>One of the common character references, as the reader of plain markup finds it.</summary>
/// <param name="Length">The number of characters it takes in the source, or zero when there is none.</param>
/// <param name="Character">The character it draws.</param>
internal readonly record struct PlainReference(int Length, char Character);
