// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>An operation on a host, and how the surface answers when going back.</summary>
/// <param name="Step">The operation.</param>
/// <param name="ViewModelAnswer">How the surface answers for the view model.</param>
/// <param name="ViewAnswer">How the surface answers for the view.</param>
[System.Diagnostics.DebuggerDisplay("SurfaceStep: {Step}")]
internal readonly record struct SurfaceStep(
    IRoutedNavigationSurfacePropertyTests.Step Step,
    IRoutedNavigationSurfacePropertyTests.Answer ViewModelAnswer,
    IRoutedNavigationSurfacePropertyTests.Answer ViewAnswer);
