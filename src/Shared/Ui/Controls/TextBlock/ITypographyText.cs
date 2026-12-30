// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Controls;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI.Controls;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Controls;
#else
namespace CrissCross.WPF.UI.Controls;
#endif

/// <summary>Text that follows a typography style and a text color.</summary>
public interface ITypographyText
{
    /// <summary>Gets or sets the typography style of the text.</summary>
    FontTypography FontTypography { get; set; }

    /// <summary>Gets or sets the color of the text.</summary>
    TextColor Appearance { get; set; }
}
