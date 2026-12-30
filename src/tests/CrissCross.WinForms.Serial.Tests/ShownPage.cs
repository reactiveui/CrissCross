// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>A visited page.</summary>
/// <param name="ViewModel">The view model.</param>
/// <param name="View">The view.</param>
[System.Diagnostics.DebuggerDisplay("ShownPage: {ViewModel}")]
internal readonly record struct ShownPage(IRxObject ViewModel, Control View);
