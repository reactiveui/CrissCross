// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI;
#else
namespace CrissCross.WinUI;
#endif

/// <summary>What changes while a web view copies the browser's address.</summary>
/// <param name="IsFollowingBrowser">Whether the browser, not the caller, is changing the address.</param>
internal readonly record struct BrowserFollowState(bool IsFollowingBrowser);
