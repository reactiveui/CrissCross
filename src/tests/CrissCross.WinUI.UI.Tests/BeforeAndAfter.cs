// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.TaskBar;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.TaskBar;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>SetStateForAHandleIsKeptWhenTheValueChanges</c> and the tests like it compare: before and after.</summary>
/// <param name="Before">The before.</param>
/// <param name="After">The after.</param>
[System.Diagnostics.DebuggerDisplay("BeforeAndAfter: {ToString(),nq}")]
internal readonly record struct BeforeAndAfter(TaskBarProgressState Before, HandleAndWindowStates After);
