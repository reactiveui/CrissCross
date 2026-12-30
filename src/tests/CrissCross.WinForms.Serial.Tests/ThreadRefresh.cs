// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>The outcome of a refresh asked for on another thread.</summary>
/// <param name="IsCompletedSuccessfully">Whether the refresh completed.</param>
/// <param name="OnHostThread">Whether the view was shown on the thread of the host.</param>
/// <param name="Restored">Whether the view is shown again.</param>
[System.Diagnostics.DebuggerDisplay("ThreadRefresh: {IsCompletedSuccessfully}")]
internal readonly record struct ThreadRefresh(bool IsCompletedSuccessfully, bool OnHostThread, bool Restored);
