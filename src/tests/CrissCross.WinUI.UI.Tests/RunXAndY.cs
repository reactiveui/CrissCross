// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>Apply</c> and the tests like it compare: run, x and y.</summary>
/// <param name="Run">The run.</param>
/// <param name="X">The x.</param>
/// <param name="Y">The y.</param>
[System.Diagnostics.DebuggerDisplay("RunXAndY: {ToString(),nq}")]
internal readonly record struct RunXAndY(Action Run, double X, double Y);
