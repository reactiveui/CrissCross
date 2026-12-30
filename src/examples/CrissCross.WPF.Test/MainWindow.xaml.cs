// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using ReactiveUI;

namespace CrissCross.WPF.Test;

/// <summary>The main test window, which shows the browser view and has a back button.</summary>
[DebuggerDisplay("MainWindow: {Title,nq}")]
public partial class MainWindow
{
    /// <summary>Initializes a new instance of the <see cref="MainWindow"/> class.</summary>
    public MainWindow()
    {
        InitializeComponent();

        // Activation follows the load event, so it has to be asked for before this loads.
        _ = this.WhenActivated(d =>
        {
            var navigateBack = ReactiveCommand.Create(() => this.NavigateBack(), this.CanNavigateBack());
            NavBack.Command = navigateBack;
            _ = navigateBack.DisposeWith(d);
            this.NavigateToView(new NavigationKeyRequest<BrowserViewModel>());
        });
    }
}
