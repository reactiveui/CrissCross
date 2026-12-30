// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

#if CRISSCROSS_WINUI
using ContentPresenter = Microsoft.UI.Xaml.Controls.ContentPresenter;
#else
using System.Windows.Controls;
#endif

#if CRISSCROSS_WINUI && REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WinUI.UI;
#elif CRISSCROSS_WINUI
namespace CrissCross.WinUI.UI;
#elif REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI;
#else
namespace CrissCross.WPF.UI;
#endif

/// <summary>Shows <c>ContentDialog</c> instances inside a configured content presenter.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ContentPresenter x:Name="RootContentDialogPresenter" Grid.Row="0" /&gt;
/// </code>
/// <code lang="csharp">
/// IContentDialogService contentDialogService = new ContentDialogService();
/// contentDialogService.SetContentPresenter(RootContentDialogPresenter);
/// await contentDialogService.ShowAsync(
///     new ContentDialog(){
///         Title = "CrissCross Dialog?",
///         Content = "Async Dialog!",
///         PrimaryButtonText = "Save",
///         SecondaryButtonText = "Don't Save",
///         CloseButtonText = "Cancel"
///     },
///     cancellationToken
/// );
/// </code>
/// </example>
[System.Diagnostics.DebuggerDisplay("{ToString() ?? GetType().Name,nq}")]
public class ContentDialogService : IContentDialogService
{
    /// <summary>The error for a service without a presenter.</summary>
    private const string NoPresenterMessage = "Set the ContentPresenter before showing a dialog.";

    /// <summary>The values that change.</summary>
    private ContentDialogServiceState _state;

    /// <inheritdoc/>
    public void SetContentPresenter(ContentPresenter contentPresenter) => _state = _state with { ContentPresenter = contentPresenter };

    /// <inheritdoc/>
    /// <exception cref="InvalidOperationException">The service has no configured presenter.</exception>
    public ContentPresenter GetContentPresenter() =>
        _state.ContentPresenter ?? throw new InvalidOperationException(NoPresenterMessage);

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException"><paramref name="dialog"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The service has no configured presenter, or the dialog specifies a different presenter from the one configured for this service.</exception>
    public Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken)
    {
        ArgumentExceptionHelper.ThrowIfNull(dialog);

        var presenter = GetContentPresenter();
        dialog.ContentPresenter ??= presenter;

        if (!ReferenceEquals(dialog.ContentPresenter, presenter))
        {
            throw new InvalidOperationException("The ContentPresenter is not the same as the previously set.");
        }

        return dialog.ShowAsync(cancellationToken);
    }
}
