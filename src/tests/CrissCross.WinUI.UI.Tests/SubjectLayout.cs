// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>A value of a type that only the application knows.</summary>
/// <param name="Width">A number.</param>
/// <param name="Title">A text.</param>
internal sealed record SubjectLayout(int Width, string Title);
