// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_AVALONIA && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#elif CRISSCROSS_AVALONIA
namespace CrissCross.Avalonia.UI.Controls;
#elif CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>The result of a check for readings that stopped.</summary>
/// <param name="UnchangedChecks">How many checks in a row found no change.</param>
/// <param name="IsError">Whether the gauge is in error, or null to leave it as it is.</param>
internal readonly record struct ReadingCheck(int UnchangedChecks, bool? IsError);
