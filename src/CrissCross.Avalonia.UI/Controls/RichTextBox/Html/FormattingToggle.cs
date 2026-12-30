// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The document after a format was toggled.</summary>
/// <param name="Content">The markup.</param>
/// <param name="Applied">Whether the format was applied.</param>
internal readonly record struct FormattingToggle(string Content, bool Applied);
