// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Navigation steps shared by the tests.</summary>
internal static class TestPages
{
    /// <summary>Describes a page that already has its view.</summary>
    /// <typeparam name="TViewModel">The view model type.</typeparam>
    /// <param name="viewModel">The view model.</param>
    /// <returns>The navigation request.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static NavigationResolution Resolve<TViewModel>(TViewModel viewModel)
        where TViewModel : class, IRxObject =>
        new(viewModel, new TestView<TViewModel>(), null, null, NavigationType.New);

    /// <summary>Navigates a form's frame through new pages.</summary>
    /// <param name="form">The form.</param>
    /// <param name="pages">How many pages to visit.</param>
    /// <returns>The view models in visit order.</returns>
    internal static List<FirstViewModel> Visit(NavigationForm form, int pages)
    {
        List<FirstViewModel> models = [];
        for (var i = 0; i < pages; i++)
        {
            var model = new FirstViewModel();
            models.Add(model);
            form.NavigationFrame.Navigate(Resolve(model));
        }

        return models;
    }

    /// <summary>Asks the registry whether a name routes to a host. A registered host may go back a page.</summary>
    /// <param name="name">The host name.</param>
    /// <returns>Whether the name is registered.</returns>
    internal static bool IsRegistered(string name)
    {
        try
        {
            _ = new Route(name).NavigateBack(name);
            return true;
        }
        catch (InvalidOperationException)
        {
            return false;
        }
        catch (KeyNotFoundException)
        {
            return false;
        }
    }
}
