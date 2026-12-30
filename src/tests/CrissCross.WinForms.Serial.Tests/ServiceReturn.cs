// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>What going back to a registered view model produced.</summary>
/// <param name="Service">The registered view model.</param>
/// <param name="Returned">What going back returned.</param>
/// <param name="Shown">What the view on screen holds.</param>
[System.Diagnostics.DebuggerDisplay("ServiceReturn: {Service}")]
internal readonly record struct ServiceReturn(ServiceViewModel Service, IRxObject? Returned, object? Shown);
