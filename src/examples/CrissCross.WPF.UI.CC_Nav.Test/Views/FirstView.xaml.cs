// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.CC_Nav.Test.Views;

/// <summary>Represents the first page of the navigation test application. It has buttons that open the main page and the first page.</summary>
[System.Diagnostics.DebuggerDisplay("FirstView: {ToString(),nq}")]
public partial class FirstView
{
    /// <summary>Initializes a new instance of the <see cref="FirstView"/> class. It sets up activation.</summary>
    public FirstView()
    {
        InitializeComponent();

        // Activation follows the load event, so it has to be asked for before the view loads.
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<FirstViewModel>();
            _ = this.BindCommand(ViewModel, static vm => vm.GotoMain, static v => v.GotoMain).DisposeWith(d);
            _ = this.BindCommand(ViewModel, static vm => vm.GotoFirst, static v => v.GotoFirst).DisposeWith(d);
        });
    }
}
