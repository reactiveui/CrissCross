// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>The showing of a message box.</summary>
/// <param name="Completion">Completes the task returned by <c>ShowDialogAsync</c>, or <see langword="null"/> before the box is shown.</param>
/// <param name="Result">The result to give when the window has closed.</param>
internal readonly record struct MessageBoxState(TaskCompletionSource<MessageBoxResult>? Completion, MessageBoxResult Result);
