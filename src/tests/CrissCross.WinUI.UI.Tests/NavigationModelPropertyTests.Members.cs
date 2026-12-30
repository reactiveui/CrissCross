// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
using Microsoft.UI.Xaml;
#if REACTIVE_SHIM
using NavigationModel = CrissCross.Reactive.WinUI.UI.Controls.NavigationModel;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using NavigationModel = CrissCross.WinUI.UI.Controls.NavigationModel;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>NavigationModel</c>.</summary>
public sealed partial class NavigationModelPropertyTests
{
    /// <summary>The names, the selection marker and the expander alignment follow the flags of the destination.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task IsNameVisibleAndIsSelectedVisibleAndIsExpanderHorizontalAlignmentAndIsExpanderVerticalAlignment_FollowTheFlags() =>
        await Assert.That(await UiProperty.Sample(
            static () => new List<NavigationModel>(),
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of),
            static (models, flags) =>
            {
                var (expanded, expander, selected) = flags;
                using var model = new NavigationModel(null, models);
                model.IsExpanded = expanded;
                model.IsExpander = expander;
                model.IsSelected = selected;
                return model.IsNameVisible == (expanded && !expander ? Visibility.Visible : Visibility.Collapsed)
                    && model.IsSelectedVisible == (selected ? Visibility.Visible : Visibility.Collapsed)
                    && model.IsExpanderHorizontalAlignment == (expander ? HorizontalAlignment.Left : HorizontalAlignment.Stretch)
                    && model.IsExpanderVerticalAlignment == (expander ? VerticalAlignment.Top : VerticalAlignment.Stretch);
            })).IsTrue();
}
