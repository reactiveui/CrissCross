// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using System.Windows.Input;
using Microsoft.Maui.Controls;

namespace CrissCross.Maui.UI.Tests;

/// <summary>The setup the maui descriptor presenter behavior tests share.</summary>
internal static class MauiDescriptorPresenterBehaviorFixtures
{
    /// <summary>Provides the active filter count used by filter bar tests.</summary>
    internal const int ActiveFilterCount = 2;

    /// <summary>Provides the rendered root child count used by descriptor presenter tests.</summary>
    internal const int DescriptorRootChildCount = 3;

    /// <summary>Provides the data filter result count used by filter panel tests.</summary>
    internal const int FilterPanelResultCount = 3;

    /// <summary>Provides the rendered filter panel descriptor count.</summary>
    internal const int FilterDescriptorCount = 2;

    /// <summary>Provides the rendered property group count.</summary>
    internal const int PropertyGroupCount = 2;

    /// <summary>Provides the closed status value used by filter tests.</summary>
    internal const string ClosedStatus = "Closed";

    /// <summary>Provides the flow property key used by property tests.</summary>
    internal const string FlowKey = "flow";

    /// <summary>Provides the edited flow value used by property tests.</summary>
    internal const double FlowEditedValue = 12.5D;

    /// <summary>Provides the original flow value used by property tests.</summary>
    internal const double FlowOriginalValue = 10D;

    /// <summary>Provides the serial property key used by property tests.</summary>
    internal const string SerialKey = "serial";

    /// <summary>Provides the serial value used by property tests.</summary>
    internal const string SerialValue = "A-100";

    /// <summary>Provides the status field key used by filter tests.</summary>
    internal const string StatusKey = "status";

    /// <summary>Gets label text values from a MAUI element tree.</summary>
    /// <param name="root">The root view.</param>
    /// <returns>The label text values.</returns>
    internal static List<string> GetLabelTexts(View root)
    {
        var labels = new List<string>();
        AddLabelTexts(root, labels);
        return labels;
    }

    /// <summary>Adds label text values from a MAUI element tree.</summary>
    /// <param name="view">The view to inspect.</param>
    /// <param name="labels">The label collection.</param>
    internal static void AddLabelTexts(IView view, List<string> labels)
    {
        if (view is Label label)
        {
            labels.Add(label.Text ?? string.Empty);
        }

        if (view is ContentView { Content: not null } contentView)
        {
            AddLabelTexts(contentView.Content, labels);
        }

        if (view is not Layout layout)
        {
            return;
        }

        foreach (var child in layout.Children)
        {
            AddLabelTexts(child, labels);
        }
    }

    /// <summary>Captures command execution and the most recent command parameter.</summary>
    internal sealed class CaptureCommand : ICommand
    {
        /// <inheritdoc />
        public event EventHandler? CanExecuteChanged;

        /// <summary>Gets the most recent command parameter.</summary>
        public object? LastParameter { get; private set; }

        /// <inheritdoc />
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public bool CanExecute(object? parameter) => true;

        /// <inheritdoc />
        public void Execute(object? parameter)
        {
            LastParameter = parameter;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
