// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
using ReactiveUI.Binding.Reactive;
#else
using ReactiveUI.Binding;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>A view model and the view that showed it.</summary>
/// <param name="ViewModel">The view model.</param>
/// <param name="View">The view.</param>
[System.Diagnostics.DebuggerDisplay("HostEntry: {ViewModel}")]
internal readonly record struct HostEntry(RecordingViewModel ViewModel, IViewFor View);
