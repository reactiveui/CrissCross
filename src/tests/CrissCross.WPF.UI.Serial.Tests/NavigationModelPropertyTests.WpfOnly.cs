// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Windows;
using System.Windows.Input;
using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks the members of <c>NavigationModel</c>.</summary>
public sealed class NavigationModelPropertyTests
{
    /// <summary>Verifies the derived layout values follow the flags.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task DerivedValues_FollowTheFlags() =>
        await Assert.That(await UiProperty.Sample(
            static () => new NavigationModel(null, []),
            Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, static (expanded, expander, selected) => new EntryFlags(expanded, expander, selected)),
            static (model, flags) =>
            {
                model.IsExpanded = flags.Expanded;
                model.IsExpander = flags.Expander;
                model.IsSelected = flags.Selected;
                return model.IsNameVisible == (model.IsExpanded && !model.IsExpander ? Visibility.Visible : Visibility.Collapsed)
                    && model.IsSelectedVisible == (model.IsSelected ? Visibility.Visible : Visibility.Hidden)
                    && model.IsExpanderHorizontalAlignment
                        == (model.IsExpander ? HorizontalAlignment.Left : HorizontalAlignment.Stretch)
                    && model.IsExpanderVerticalAlignment
                        == (model.IsExpander ? VerticalAlignment.Top : VerticalAlignment.Stretch);
            })).IsTrue();

    /// <summary>The flags of an entry.</summary>
    /// <param name="Expanded">Whether it is expanded.</param>
    /// <param name="Expander">Whether it is the expander.</param>
    /// <param name="Selected">Whether it is selected.</param>
    private readonly record struct EntryFlags(bool Expanded, bool Expander, bool Selected);
}
