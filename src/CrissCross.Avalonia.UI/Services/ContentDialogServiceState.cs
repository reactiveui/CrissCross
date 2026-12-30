// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Presenters;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>Where a content dialog service shows its dialogs.</summary>
/// <param name="ContentPresenter">The presenter that hosts dialogs, or <see langword="null"/> until one is set.</param>
internal readonly record struct ContentDialogServiceState(ContentPresenter? ContentPresenter);
