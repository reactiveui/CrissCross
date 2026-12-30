// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The showing of a content dialog.</summary>
/// <param name="Completion">Completes the task returned by <c>ShowAsync</c>, or <see langword="null"/> while the dialog is not shown.</param>
internal readonly record struct ContentDialogState(TaskCompletionSource<ContentDialogResult>? Completion);
