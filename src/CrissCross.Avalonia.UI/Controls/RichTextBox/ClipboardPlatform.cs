// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>Which kind of system a clipboard belongs to. It is a Unix one when neither is set.</summary>
/// <param name="IsWindows">Whether it is Windows.</param>
/// <param name="IsMac">Whether it is macOS.</param>
internal readonly record struct ClipboardPlatform(bool IsWindows, bool IsMac);
