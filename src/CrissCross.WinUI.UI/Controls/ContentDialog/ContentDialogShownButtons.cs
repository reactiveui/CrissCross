// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#else
namespace CrissCross.WinUI.UI.Controls;
#endif

/// <summary>Which buttons a <see cref="ContentDialog"/> shows.</summary>
/// <param name="Footer">Whether the row of buttons is shown.</param>
/// <param name="Primary">Whether there is a primary button.</param>
/// <param name="Secondary">Whether there is a secondary button.</param>
internal readonly record struct ContentDialogShownButtons(bool Footer, bool Primary, bool Secondary);
