// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>The space between the buttons of a dialog.</summary>
/// <param name="AfterPrimary">The space after the primary button.</param>
/// <param name="AfterSecondary">The space after the secondary button.</param>
internal readonly record struct ButtonSpacing(double AfterPrimary, double AfterSecondary);
