// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Threading;

#if REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Window = System.Windows.Window;

namespace CrissCross.Reactive.WPF.UI.Tests.WpfOnly;

#else
using CrissCross.WPF.UI.Controls;
using CsCheck;
using Border = System.Windows.Controls.Border;
using Window = System.Windows.Window;

namespace CrissCross.WPF.UI.Tests.WpfOnly;
#endif

/// <summary>Checks which parts of a page hear that it was opened and left.</summary>
public sealed partial class NavigationViewContentPresenterPropertyTests
{
    /// <summary>The page itself.</summary>
    private const string PagePart = "the page";

    /// <summary>The view model of the page.</summary>
    private const string ModelPart = "the view model";

    /// <summary>The data context of the page.</summary>
    private const string ContextPart = "the data context";

    /// <summary>How often each part hears from one visit.</summary>
    private const int CallsForEachPart = 2;

    /// <summary>Verifies the page, its view model and its data context each hear of the visit and of leaving.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Navigating_TellsEveryAwarePartOfThePage()
    {
        await Assert.That(await ReadAsync()).IsEqualTo("told");

        static async Task<string> ReadAsync()
        {
            foreach (var (page, model, context) in Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Array[12].Single())
            {
                var presenter = new NavigationViewContentPresenter();
                var window = new Window { Content = presenter };
                List<string> heard = [];
                Border first = page ? new AwarePage(PagePart, heard) : new ModelPage(model ? new Aware(ModelPart, heard) : new object());
                if (context)
                {
                    first.DataContext = new Aware(ContextPart, heard);
                }

                try
                {
                    window.Show();
                    _ = presenter.Navigate(first);
                    await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                    _ = presenter.Navigate(new Border());
                    await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                    _ = presenter.Navigate((object?)null);
                    await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                }
                finally
                {
                    window.Close();
                }

                List<string> expected = [];
                if (page)
                {
                    expected.Add(PagePart);
                }
                else if (model)
                {
                    expected.Add(ModelPart);
                }

                if (context)
                {
                    expected.Add(ContextPart);
                }

                // Each part hears once on the way in and once on the way out.
                if (heard.Count != expected.Count * CallsForEachPart)
                {
                    return $"{string.Join(',', heard)} for {string.Join(',', expected)}";
                }
            }

            return "told";
        }
    }

    /// <summary>Verifies each initialisation makes the presenter tell its page of leaving once more when it is unloaded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnInitialized_MakesUnloadingTellThePageOfLeavingOnceMore()
    {
        await Assert.That(await ReadAsync()).IsEqualTo("told");

        static async Task<string> ReadAsync()
        {
            const int MostRaises = 4;
            const int Runs = 12;
            foreach (var raises in Gen.Int[0, MostRaises].Array[Runs].Single())
            {
                var presenter = new ExposedContentPresenter();
                var window = new Window { Content = presenter };
                List<string> heard = [];
                try
                {
                    window.Show();
                    _ = presenter.Navigate(new AwarePage(PagePart, heard));
                    await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                    heard.Clear();
                    presenter.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                    var already = heard.Count;
                    for (var i = 0; i < raises; i++)
                    {
                        presenter.ExposedOnInitialized();
                    }

                    heard.Clear();
                    presenter.RaiseEvent(new(FrameworkElement.UnloadedEvent));
                    if (heard.Count != already + raises)
                    {
                        return $"{heard.Count} for {already} and {raises}";
                    }
                }
                finally
                {
                    window.Close();
                }
            }

            return "told";
        }
    }

    /// <summary>Verifies each listening part of any content is notified once, and nothing else is.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NotifyContent_TellsEachListeningPartOnce() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (page, model, context) =>
            {
                List<string> heard = [];
                Border content = page ? new AwarePage(PagePart, heard) : new ModelPage(model ? new Aware(ModelPart, heard) : new object());
                content.DataContext = context ? new Aware(ContextPart, heard) : null;
                NavigationViewContentPresenter.NotifyContent(content, static listener => listener.OnNavigatedTo());
                var expected = (page ? 1 : 0) + (!page && model ? 1 : 0) + (context ? 1 : 0);
                return heard.Count == expected;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Records what it hears.</summary>
    /// <param name="name">The part it stands for.</param>
    /// <param name="heard">The record.</param>
    private sealed class Aware(string name, List<string> heard) : INavigationAware
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnNavigatedTo() => heard.Add($"to {name}");

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnNavigatedFrom() => heard.Add($"from {name}");
    }

    /// <summary>A page that hears for itself.</summary>
    /// <param name="name">The part it stands for.</param>
    /// <param name="heard">The record.</param>
    [DebuggerDisplay("AwarePage")]
    private sealed class AwarePage(string name, List<string> heard) : Border, INavigationAware
    {
        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnNavigatedTo() => heard.Add($"to {name}");

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void OnNavigatedFrom() => heard.Add($"from {name}");
    }

    /// <summary>A page with a view model.</summary>
    /// <param name="viewModel">The view model.</param>
    [DebuggerDisplay("ModelPage")]
    private sealed class ModelPage(object viewModel) : Border, INavigableView<object>
    {
        /// <inheritdoc/>
        public object ViewModel => viewModel;
    }
}
