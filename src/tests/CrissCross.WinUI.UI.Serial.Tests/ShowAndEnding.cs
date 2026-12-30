// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>The way a message box is shown and how it is ended.</summary>
/// <param name="Overload">The show method that is called.</param>
/// <param name="Cancels">Whether the token is cancelled rather than the window destroyed.</param>
internal readonly record struct ShowAndEnding(int Overload, bool Cancels);
