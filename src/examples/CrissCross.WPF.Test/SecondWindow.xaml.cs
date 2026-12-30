// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using ReactiveUI;

namespace CrissCross.WPF.Test;

/// <summary>The second test window, which hosts its own navigation and has a back button.</summary>
[DebuggerDisplay("SecondWindow: {Title,nq}")]
public partial class SecondWindow : IUseNavigation
{
    /// <summary>Initializes a new instance of the <see cref="SecondWindow"/> class.</summary>
    public SecondWindow()
    {
        InitializeComponent();

        // Activation follows the load event, so it has to be asked for before this loads.
        _ = this.WhenActivated(d =>
        {
            this.NavigateToView(new NavigationKeyRequest<FirstViewModel>());
            var navigateBack = ReactiveCommand.Create(() => this.NavigateBack(), this.CanNavigateBack());
            NavBack.Command = navigateBack;
            _ = navigateBack.DisposeWith(d);
        });
    }
}
