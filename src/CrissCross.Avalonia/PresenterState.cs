// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Presenters;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia;
#else
namespace CrissCross.Avalonia;
#endif

/// <summary>The two presenters of a transitioning control, and which of them shows the content.</summary>
/// <param name="Primary">The presenter the template registers first.</param>
/// <param name="Secondary">The second presenter.</param>
/// <param name="IsPrimaryVisible">Whether the primary presenter shows the content.</param>
[System.Diagnostics.DebuggerDisplay("PresenterState: primary visible {IsPrimaryVisible}")]
public readonly record struct PresenterState(ContentPresenter? Primary, ContentPresenter? Secondary, bool IsPrimaryVisible);
