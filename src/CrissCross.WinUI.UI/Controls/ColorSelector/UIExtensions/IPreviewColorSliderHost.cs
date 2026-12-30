// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.UIExtensions;
#else
namespace CrissCross.WinUI.UI.UIExtensions;
#endif

/// <summary>The members of a preview slider that the shared behaviour uses.</summary>
internal interface IPreviewColorSliderHost : IPreviewColorSlider
{
    /// <summary>Makes the preview again.</summary>
    void GenerateBackground();

    /// <summary>Reports that a property changed.</summary>
    /// <param name="propertyName">The name of the property.</param>
    void RaisePropertyChanged(string propertyName);
}
