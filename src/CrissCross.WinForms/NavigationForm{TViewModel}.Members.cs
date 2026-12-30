// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using ReactiveUI;
using Splat;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class NavigationForm<TViewModel>
{
    /// <inheritdoc cref="NavigationForm.NavigateBackIsEnabled"/>
    [Category("CrissCross")]
    [Description("A value indicating if Navigating back is enabled.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Localizable(true)]
    public bool NavigateBackIsEnabled
    {
        get;
        set
        {
            field = value;
            NavigationFrame.NavigateBackIsEnabled = value;
        }
    } = true;

    /// <inheritdoc cref="NavigationForm.NavigationFrameDock"/>
    [Category("CrissCross")]
    [Description("A value indicating the dock style.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Localizable(true)]
    public DockStyle NavigationFrameDock
    {
        get;
        set
        {
            field = value;
            NavigationFrame.Dock = value;
        }
    } = DockStyle.Fill;

    /// <inheritdoc cref="NavigationForm.CanNavigateBack"/>
    public IObservable<bool> CanNavigateBack => NavigationFrame.CanNavigateBackObservable.Select(static x => x == true);

    /// <inheritdoc cref="NavigationForm.HostName"/>
    [Category("CrissCross")]
    [Description("The logical navigation host name.")]
    [Bindable(true)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Visible)]
    [Localizable(true)]
    public string? HostName
    {
        get => _state.HostName ?? Name;
        set => NavigationFormHosting.Rename(this, NavigationFrame, ref _state, value);
    }

    /// <inheritdoc cref="NavigationForm.NavigationFrame"/>
    public ViewModelRoutedViewHost NavigationFrame { get; } = NavigationFormHosting.CreateFrame();

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <inheritdoc/>
    string? INavigationHostForm.Name => HostName;

    /// <inheritdoc/>
    protected override void OnLoad(EventArgs e)
    {
        SuspendLayout();
        NavigationFormHosting.Attach(this, NavigationFrame, ref _state, DesignMode);
        NavigationFrame.NavigateBackIsEnabled = NavigateBackIsEnabled;
        NavigationFrame.Dock = NavigationFrameDock;
        ResumeLayout();
        base.OnLoad(e);
    }

    /// <inheritdoc/>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            NavigationFrame.Dispose();
        }

        base.Dispose(disposing);
    }
}
