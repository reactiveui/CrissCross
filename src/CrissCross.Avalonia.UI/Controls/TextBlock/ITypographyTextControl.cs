// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI.Controls;
#else
namespace CrissCross.Avalonia.UI.Controls;
#endif

/// <summary>A text control styled by a typography level and a text color.</summary>
public interface ITypographyTextControl
{
    /// <summary>Gets or sets the typography level.</summary>
    FontTypography FontTypography { get; set; }

    /// <summary>Gets or sets the text color.</summary>
    TextColor Appearance { get; set; }
}
