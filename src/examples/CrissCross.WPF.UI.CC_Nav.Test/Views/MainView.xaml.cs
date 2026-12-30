// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.CC_Nav.Test.Views;

/// <summary>Represents the main page of the navigation test application. It has buttons that open the first page and the main page.</summary>
[System.Diagnostics.DebuggerDisplay("MainView: {ToString(),nq}")]
public partial class MainView
{
    /// <summary>Initializes a new instance of the <see cref="MainView"/> class. It sets up activation.</summary>
    public MainView()
    {
        InitializeComponent();

        // Activation follows the load event, so it has to be asked for before the view loads.
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<MainViewModel>();
            _ = this.BindCommand(ViewModel, static vm => vm.GotoFirst, static v => v.GotoFirst).DisposeWith(d);
            _ = this.BindCommand(ViewModel, static vm => vm.GotoMain, static v => v.GotoMain).DisposeWith(d);
        });
    }
}
