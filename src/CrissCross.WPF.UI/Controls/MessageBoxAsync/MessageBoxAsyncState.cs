// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using MessageBoxResult = System.Windows.MessageBoxResult;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>The values that change while the instance is in use.</summary>
/// <param name="CustomMessageBoxResult">Holds the custom button result while the request waits for a selection.</param>
/// <param name="MessageBoxResult">Holds the standard button result while the request waits for a selection.</param>
/// <param name="CancelButton">The reusable Cancel button, created on first use.</param>
/// <param name="CloseButton">The reusable Close button, created on first use.</param>
/// <param name="NoButton">The reusable No button, created on first use.</param>
/// <param name="Okbutton">The reusable OK button, created on first use.</param>
/// <param name="YesButton">The reusable Yes button, created on first use.</param>
/// <param name="CustomButton0">The first custom button, which is also the default action.</param>
/// <param name="CustomButton1">The second custom button from the latest request to supply one.</param>
/// <param name="CustomButton2">The third custom button from the latest request to supply one.</param>
/// <param name="CustomButton3">The fourth custom button from the latest request to supply one.</param>
/// <param name="CustomButton4">The fifth custom button from the latest request to supply one.</param>
/// <param name="CustomButton5">The sixth custom button from the latest request to supply one.</param>
/// <param name="CustomButton6">The seventh custom button from the latest request to supply one.</param>
/// <param name="CustomButton7">The eighth custom button from the latest request to supply one.</param>
/// <param name="CustomButton8">The ninth custom button from the latest request to supply one.</param>
/// <param name="CustomButton9">The tenth custom button from the latest request to supply one.</param>
internal readonly record struct MessageBoxAsyncState(
    CustomMessageBoxResult CustomMessageBoxResult,
    MessageBoxResult MessageBoxResult,
    Button? CancelButton,
    Button? CloseButton,
    Button? NoButton,
    Button? Okbutton,
    Button? YesButton,
    Button? CustomButton0,
    Button? CustomButton1,
    Button? CustomButton2,
    Button? CustomButton3,
    Button? CustomButton4,
    Button? CustomButton5,
    Button? CustomButton6,
    Button? CustomButton7,
    Button? CustomButton8,
    Button? CustomButton9);
