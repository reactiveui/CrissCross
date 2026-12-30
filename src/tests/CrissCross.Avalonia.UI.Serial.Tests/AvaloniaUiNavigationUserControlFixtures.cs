// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls;
using Splat;
#if REACTIVELIST_REACTIVE
using ReactiveUI.Binding.Reactive;
using UiNavigationUserControl = CrissCross.Reactive.Avalonia.UI.Controls.NavigationUserControl;
#else
using ReactiveUI;
using ReactiveUI.Binding;
using UiNavigationUserControl = CrissCross.Avalonia.UI.Controls.NavigationUserControl;
#endif

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>The setup the avalonia ui navigation user control tests share.</summary>
internal static class AvaloniaUiNavigationUserControlFixtures
{
    /// <summary>The explicit host name used by the UI navigation control.</summary>
    internal const string HostName = "ui-navigation-host";

    /// <summary>The replacement host name used by the UI navigation control.</summary>
    internal const string UpdatedHostName = "ui-navigation-host-updated";

    /// <summary>The expected history count after two navigation requests.</summary>
    internal const int ExpectedNavigationHistoryCount = 2;

    /// <summary>First test view model.</summary>
    internal sealed class FirstViewModel : RxObject;

    /// <summary>Second test view model.</summary>
    internal sealed class SecondViewModel : RxObject;

    /// <summary>First test view.</summary>
    internal sealed class FirstView : TextBlock, IViewFor<FirstViewModel>
    {
        /// <summary>Gets or sets the strongly typed view model.</summary>
        public FirstViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (FirstViewModel?)value;
        }
    }

    /// <summary>Second test view.</summary>
    internal sealed class SecondView : TextBlock, IViewFor<SecondViewModel>
    {
        /// <summary>Gets or sets the strongly typed view model.</summary>
        public SecondViewModel? ViewModel { get; set; }

        /// <inheritdoc/>
        object? IViewFor.ViewModel
        {
            get => ViewModel;
            set => ViewModel = (SecondViewModel?)value;
        }
    }

    /// <summary>View locator used by navigation tests.</summary>
    internal sealed class TestViewLocator : IViewLocator
    {
        /// <inheritdoc/>
        public IViewFor ResolveView<TViewModel>(TViewModel viewModel, string? contract)
            where TViewModel : class
        {
            if (typeof(TViewModel) == typeof(FirstViewModel))
            {
                return (IViewFor<TViewModel>)(object)new FirstView();
            }

            if (typeof(TViewModel) == typeof(SecondViewModel))
            {
                return (IViewFor<TViewModel>)(object)new SecondView();
            }

            throw new InvalidOperationException($"Unsupported view model type {typeof(TViewModel).FullName}.");
        }

        /// <inheritdoc/>
        public IViewFor? ResolveView(object? viewModel, string? contract) => viewModel switch
        {
            FirstViewModel => new FirstView(),
            SecondViewModel => new SecondView(),
            _ => null,
        };

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public IViewFor? ResolveViewUnsafe(object? viewModel, string? contract) => ResolveView(viewModel, contract);
    }

    /// <summary>Testable UI navigation control.</summary>
    internal sealed class TestNavigationUserControl : UiNavigationUserControl
    {
        /// <summary>Initializes the navigation control for tests.</summary>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void InitializeForTest() => OnInitialized();
    }
}
