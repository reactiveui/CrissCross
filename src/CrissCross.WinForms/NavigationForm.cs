// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <summary>Hosts WinForms navigation content.</summary>
/// <seealso cref="Form" />
/// <seealso cref="ISetNavigation" />
/// <seealso cref="IUseNavigation" />
[System.Diagnostics.DebuggerDisplay("NavigationForm: {NavigateBackIsEnabled}")]
public partial class NavigationForm : Form, INavigationHostForm
{
    /// <summary>The logical host name and whether it is registered.</summary>
    private FormHostState _state;

    /// <summary>Initializes a new instance of the <see cref="NavigationForm"/> class.</summary>
    public NavigationForm() => ApplyDefaults();

    /// <summary>Gives a new form its size, title and scaling.</summary>
    private void ApplyDefaults()
    {
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = NavigationFormHosting.DefaultClientSize;
        Text = NavigationFormHosting.DefaultTitle;
    }
}
