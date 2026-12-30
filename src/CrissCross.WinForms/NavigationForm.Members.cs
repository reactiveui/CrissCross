// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinForms;
#else
namespace CrissCross.WinForms;
#endif

/// <content>The members this type repeats from its sibling types, which it does not inherit from.</content>
public partial class NavigationForm
{
    /// <summary>Gets or sets a value indicating whether the navigation frame accepts back requests.</summary>
    /// <value><see langword="true"/> to allow back requests, the default; otherwise, <see langword="false"/>.</value>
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

    /// <summary>Gets or sets how the navigation frame docks inside the form.</summary>
    /// <value>The docking style. The default fills the form.</value>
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

    /// <summary>Gets a stream that reports when the frame has an earlier entry in its navigation history.</summary>
    /// <value>The stream maps a null frame status to false. It does not report whether back navigation is enabled.</value>
    public IObservable<bool> CanNavigateBack => NavigationFrame.CanNavigateBackObservable.Select(static x => x == true);

    /// <summary>Gets or sets the stable routed navigation host name.</summary>
    /// <value>The name used to target this form. A blank name falls back to the form's control name.</value>
    /// <remarks>Changing the name of a loaded form registers the frame under the new name.</remarks>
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

    /// <summary>Gets the frame that displays the active view and tracks the form's navigation history.</summary>
    public ViewModelRoutedViewHost NavigationFrame { get; } = NavigationFormHosting.CreateFrame();

    /// <inheritdoc/>
    string? ISetNavigation.Name => HostName;

    /// <inheritdoc/>
    string? IUseNavigation.Name => HostName;

    /// <inheritdoc/>
    string? INavigationHostForm.Name => HostName;

    /// <summary>Configures and attaches the navigation frame before raising the form's load event.</summary>
    /// <param name="e">The load event arguments.</param>
    protected override void OnLoad(EventArgs e)
    {
        SuspendLayout();
        NavigationFormHosting.Attach(this, NavigationFrame, ref _state, DesignMode);
        NavigationFrame.NavigateBackIsEnabled = NavigateBackIsEnabled;
        NavigationFrame.Dock = NavigationFrameDock;
        ResumeLayout();
        base.OnLoad(e);
    }

    /// <summary>Releases the navigation frame along with the form.</summary>
    /// <param name="disposing">Whether managed resources are released.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            NavigationFrame.Dispose();
        }

        base.Dispose(disposing);
    }
}
