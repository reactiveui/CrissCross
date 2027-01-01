// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.WPF.UI.Tests.GenericRoots;

/// <summary>A generic fluent navigation window set up by attributes.</summary>
#if REACTIVELIST_REACTIVE
[ReactiveUI.Binding.Reactive.ExcludeFromViewRegistration]
#else
[ReactiveUI.Binding.ExcludeFromViewRegistration]
#endif
internal sealed partial class FluentNavigationWindowFixture
{
    /// <summary>Initializes a new instance of the <see cref="FluentNavigationWindowFixture"/> class from its markup.</summary>
    internal FluentNavigationWindowFixture() => InitializeComponent();
}
