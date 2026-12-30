// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui ui control behavior tests share.</summary>
internal static class MauiUiControlBehaviorFixtures
{
    /// <summary>Provides the closed segment key.</summary>
    internal const string ClosedSegmentKey = "closed";

    /// <summary>Provides the urgent chip key.</summary>
    internal const string UrgentChipKey = "urgent";

    /// <summary>Provides the busy operation progress value.</summary>
    internal const double BusyOperationProgress = 0.25;

    /// <summary>Provides the requested page index that should be clamped.</summary>
    internal const int RequestedPageIndex = 99;

    /// <summary>Provides the expected clamped page index.</summary>
    internal const int ExpectedPageIndex = 2;

    /// <summary>Provides the test page size.</summary>
    internal const int PageSize = 25;

    /// <summary>Provides the test total item count.</summary>
    internal const int TotalItemCount = 60;

    /// <summary>Provides the expected rendered item count.</summary>
    internal const int ExpectedRenderedItemCount = 2;

    /// <summary>Provides the maximum rating used by the rating-control test.</summary>
    internal const int MaximumRating = 5;

    /// <summary>Provides a rating that must be clamped by the rating control.</summary>
    internal const int RequestedRating = 99;

    /// <summary>Provides a negative page request used to validate default pager clamping.</summary>
    internal const int NegativeRequestedPageIndex = -1;

    /// <summary>Provides the pager's documented fallback page size.</summary>
    internal const int DefaultPagerPageSize = 20;

    /// <summary>Provides the key for the active test chip.</summary>
    internal const string ActiveChipKey = "active";

    /// <summary>Gets the button text values rendered by a layout.</summary>
    /// <param name="layout">The layout to inspect.</param>
    /// <returns>The rendered button text values.</returns>
    internal static List<string> GetButtonTexts(Layout layout)
    {
        var buttonTexts = new List<string>(layout.Children.Count);
        foreach (var child in layout.Children)
        {
            if (child is Button button)
            {
                buttonTexts.Add(button.Text ?? string.Empty);
            }
        }

        return buttonTexts;
    }

    /// <summary>Records the last argument it received so a test can inspect a control's command call.</summary>
    internal sealed class CaptureCommand : ICommand
    {
        /// <summary>Occurs after the command records its latest argument.</summary>
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets the last argument passed to the command, or null before the first call.</summary>
        public object? LastParameter { get; private set; }

        /// <summary>Reports that this test command can always run.</summary>
        /// <param name="parameter">The command argument. This implementation ignores it.</param>
        /// <returns>Always true.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <summary>Records the command argument and raises the availability event.</summary>
        /// <param name="parameter">The command argument to record.</param>
        public void Execute(object? parameter)
        {
            LastParameter = parameter;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
