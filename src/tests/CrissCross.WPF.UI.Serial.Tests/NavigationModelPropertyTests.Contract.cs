// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WPF.UI.Controls;
#else
using CrissCross.WPF.UI.Controls;
#endif

#if REACTIVELIST_REACTIVE
namespace CrissCross.Reactive.WPF.UI.Tests;
#else
namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Checks <c>NavigationModel</c> as a navigation object.</summary>
public sealed partial class NavigationModelPropertyTests
{
    /// <summary>The object is named by its type, keeps the display name it is given and ignores navigation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task RxObjectContract_KeepsTheDisplayName() =>
        await Assert.That(static () =>
        {
            Subject subject = new(null, []);
            IRxObject contract = subject;
            Gen.String[Gen.Char.AlphaNumeric, 0, 8].Sample(
                name =>
                {
                    contract.DisplayName = name;
                    return contract.DisplayName == name;
                },
                threads: 1);
            contract.WhenNavigatedFrom(null!);
            contract.WhenNavigating(null!);
            contract.WhenNavigatedTo(null!, subject.Owned);
            var alive = !subject.IsDisposed && contract.Name == typeof(Subject).FullName;
            contract.Dispose();
            contract.Dispose();
            if (!alive || !subject.IsDisposed || !subject.Owned.IsDisposed)
            {
                throw new InvalidOperationException("The object did not follow the contract.");
            }
        }).ThrowsNothing();

    /// <summary>The object under test, with the subscriptions it owns in view.</summary>
    /// <param name="viewModel">The view model type.</param>
    /// <param name="models">The entries.</param>
    private sealed class Subject(Type? viewModel, ICollection<NavigationModel> models) : NavigationModel(viewModel, models)
    {
        /// <summary>Gets the subscriptions released with the object.</summary>
        internal CompositeDisposable Owned => Disposables;
    }
}
