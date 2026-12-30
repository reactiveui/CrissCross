// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using ReactiveUI;
using Splat;

using static ReactiveUI.Binding.ReactiveUIBindingExtensions;

namespace CrissCross.WPF.UI.CC_Nav.Test.Views;

/// <summary>Opens the entered address in a web view after typing pauses.</summary>
[System.Diagnostics.DebuggerDisplay("BrowserView: {ViewModel}")]
public partial class BrowserView : IUseHostedNavigation
{
    /// <summary>The time, in seconds, that the web address must stay unchanged before the web view loads it.</summary>
    private const double WebUrlThrottleSeconds = 0.8;

    /// <summary>Initializes a new instance of the <see cref="BrowserView"/> class. It sets up activation.</summary>
    public BrowserView()
    {
        InitializeComponent();

        // Activation follows the load event, so it has to be asked for before the view loads.
        _ = this.WhenActivated(d =>
        {
            ViewModel ??= AppLocator.Current.GetService<BrowserViewModel>();
            var viewModel = ViewModel ?? throw new InvalidOperationException("The browser view model must be registered before activation.");
            _ = this.Bind(ViewModel, static vm => vm.WebUrl, static v => v.WebUri.Text).DisposeWith(d);
            _ = viewModel.WhenAnyValue(static x => x.WebUrl)
                .Throttle(TimeSpan.FromSeconds(WebUrlThrottleSeconds), RxSchedulers.TaskpoolScheduler)
                .DistinctUntilChanged()
                .Where(static query => !string.IsNullOrWhiteSpace(query))
                .ObserveOn(RxSchedulers.MainThreadScheduler)
                .BindTo(this, static vm => vm.browserView.Source)
                .DisposeWith(d);
            this.NavigateToView(new NavigationKeyRequest<MainViewModel> { Options = new() { HostName = browserView.Name } });
        });
    }
}
