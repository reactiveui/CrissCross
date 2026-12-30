// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Collections.Concurrent;
using Windows.Foundation;
using Windows.UI;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI.Storage;
#else
namespace CrissCross.WinUI.UI.Storage;
#endif

/// <summary>
/// The types a settings file may name. A name is only ever looked up here, so reading a file cannot load or create a
/// type the app did not ask for.
/// </summary>
internal sealed partial class KnownTypes
{
    /// <summary>Initializes a new instance of the <see cref="KnownTypes"/> class, allowing the simple values.</summary>
    internal KnownTypes()
    {
        AddSimpleValues();
        Type[] layout = [typeof(Point), typeof(Size), typeof(Rect), typeof(Color), typeof(Thickness), typeof(CornerRadius), typeof(GridLength), typeof(Duration)];
        foreach (var type in layout)
        {
            Add(type);
        }
    }
}
