// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>What <c>SubscribeChanged</c> and the tests like it compare: target and action.</summary>
/// <param name="Target">The target.</param>
/// <param name="Action">The action.</param>
[System.Diagnostics.DebuggerDisplay("TargetAndAction: {ToString(),nq}")]
internal readonly record struct TargetAndAction(SettingsSubject Target, Action Action);
