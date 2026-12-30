// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.Test.Views;

/// <summary>The main test view, with buttons that run the navigation commands.</summary>
[System.Diagnostics.DebuggerDisplay("MainView: {ToString(),nq}")]
public partial class MainView
{
    /// <summary>Initializes a new instance of the <see cref="MainView"/> class.</summary>
    public MainView()
    {
        InitializeComponent();

        // Activation follows the load event, so it has to be asked for before this loads.
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<MainViewModel>();
            _ = this.BindCommand(ViewModel, static vm => vm.GotoFirst, static v => v.GotoFirst).DisposeWith(d);
            _ = this.BindCommand(ViewModel, static vm => vm.GotoMain, static v => v.GotoMain).DisposeWith(d);
        });
    }
}
