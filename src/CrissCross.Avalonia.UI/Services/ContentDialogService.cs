// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls.Presenters;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.Avalonia.UI;
#else
namespace CrissCross.Avalonia.UI;
#endif

/// <summary>Shows a <see cref="ContentDialog"/> in a content presenter that you register with this service.</summary>
/// <example>
/// <code lang="xml">
/// &lt;ContentPresenter x:Name="RootContentDialogPresenter" Grid.Row="0" /&gt;
/// </code>
/// <code lang="csharp">
/// IContentDialogService contentDialogService = new ContentDialogService();
/// contentDialogService.SetContentPresenter(RootContentDialogPresenter);
///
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
[System.Diagnostics.DebuggerDisplay("ContentDialogService: {_state.ContentPresenter}")]
public class ContentDialogService : IContentDialogService
{
    /// <summary>Where dialogs are shown.</summary>
    private ContentDialogServiceState _state;

    /// <inheritdoc/>
    public void SetContentPresenter(ContentPresenter contentPresenter) => _state = new(contentPresenter);

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException">No content presenter has been set.</exception>
    public ContentPresenter GetContentPresenter() => _state.ContentPresenter switch
    {
        null => throw new ArgumentNullException("The ContentPresenter didn't set previously."),
        var presenter => presenter
    };

    /// <inheritdoc/>
    /// <exception cref="ArgumentNullException">No content presenter has been set, or <paramref name="dialog"/> is <see langword="null"/>.</exception>
    /// <exception cref="InvalidOperationException">The dialog already uses a different content presenter from the one set on this service.</exception>
    public Task<ContentDialogResult> ShowAsync(ContentDialog dialog, CancellationToken cancellationToken)
    {
        if (_state.ContentPresenter is not { } presenter)
        {
            throw new ArgumentNullException("The ContentPresenter didn't set previously.");
        }

        ArgumentExceptionHelper.ThrowIfNull(dialog);

        dialog.ContentPresenter ??= presenter;

        if (!object.Equals(dialog.ContentPresenter, presenter))
        {
            throw new InvalidOperationException("The ContentPresenter is not the same as the previously set.");
        }

        return dialog.ShowAsync(cancellationToken);
    }
}
