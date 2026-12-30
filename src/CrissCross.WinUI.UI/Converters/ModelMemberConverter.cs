// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Microsoft.UI.Xaml.Data;

#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Converters;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Converters;
#endif

/// <summary>
/// Reads one member of a model for a template. The member is named by the converter parameter and read with typed code,
/// because a binding path finds a member by reflection, which a trimmed or Native AOT application cannot do for these models.
/// </summary>
public sealed partial class ModelMemberConverter : IValueConverter
{
    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object Convert(object? value, Type targetType, object parameter, string language) =>
        Read(value, parameter as string) ?? DependencyProperty.UnsetValue;

    /// <inheritdoc />
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public object ConvertBack(object value, Type targetType, object parameter, string language) => DependencyProperty.UnsetValue;

    /// <summary>Reads a member of a model.</summary>
    /// <param name="model">The model.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value of the member, or <see langword="null"/> when the model has no such member here.</returns>
    internal static object? Read(object? model, string? member) => model switch
    {
        DataFilterPanelState state => Read(state, member),
        FilterDescriptor descriptor => member == nameof(FilterDescriptor.DisplayName) ? descriptor.DisplayName : null,
        FilterToken token => Read(token, member),
        PropertyGridState state => Read(state, member),
        PropertyDescriptorGroup group => Read(group, member),
        PropertyDescriptorModel property => Read(property, member),
        ValidationSummaryState state => member == nameof(ValidationSummaryState.SummaryText) ? state.SummaryText : null,
        ValidationMessage message => Read(message, member),
        StepperState state => Read(state, member),
        StepDescriptor step => Read(step, member),
        PaginationState state => Read(state, member),
        ThemePreferenceState state => member == nameof(ThemePreferenceState.DisplayText) ? state.DisplayText : null,
        ReactiveTreeItem item => member == nameof(ReactiveTreeItem.Children) ? item.Children.Items : null,
        _ => null,
    };

    /// <summary>Reads a member of the state of a filter panel.</summary>
    /// <param name="state">The state.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static object? Read(DataFilterPanelState state, string? member) => member switch
    {
        nameof(DataFilterPanelState.SummaryText) => state.SummaryText,
        nameof(DataFilterPanelState.Descriptors) => new List<object>(state.Descriptors),
        nameof(DataFilterPanelState.ActiveTokens) => new List<object>(state.ActiveTokens),
        nameof(DataFilterPanelState.CanClear) => state.CanClear,
        nameof(DataFilterPanelState.CanApply) => state.CanApply,
        _ => null,
    };

    /// <summary>Reads a member of an active filter.</summary>
    /// <param name="token">The filter.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static object? Read(FilterToken token, string? member) => member switch
    {
        nameof(FilterToken.DisplayText) => token.DisplayText,
        nameof(FilterToken.IsRemovable) => token.IsRemovable,
        _ => null,
    };

    /// <summary>Reads a member of the state of a property grid.</summary>
    /// <param name="state">The state.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static object? Read(PropertyGridState state, string? member) => member switch
    {
        nameof(PropertyGridState.SummaryText) => state.SummaryText,
        nameof(PropertyGridState.CanReset) => state.CanReset,
        nameof(PropertyGridState.CanCommit) => state.CanCommit,
        _ => null,
    };

    /// <summary>Reads a member of a group of properties.</summary>
    /// <param name="group">The group.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static object? Read(PropertyDescriptorGroup group, string? member) => member switch
    {
        nameof(PropertyDescriptorGroup.Name) => group.Name,
        nameof(PropertyDescriptorGroup.Descriptors) => new List<object>(group.Descriptors),
        _ => null,
    };

    /// <summary>Reads a member of a property.</summary>
    /// <param name="property">The property.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static object? Read(PropertyDescriptorModel property, string? member) => member switch
    {
        nameof(PropertyDescriptorModel.DisplayName) => property.DisplayName,
        nameof(PropertyDescriptorModel.ValueDisplayText) => property.ValueDisplayText,
        nameof(PropertyDescriptorModel.ResetCommand) => property.ResetCommand,
        nameof(PropertyDescriptorModel.CanReset) => property.CanReset,
        _ => null,
    };

    /// <summary>Reads a member of a validation message.</summary>
    /// <param name="message">The message.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static string? Read(ValidationMessage message, string? member) => member switch
    {
        nameof(ValidationMessage.Severity) => message.Severity.ToString(),
        nameof(ValidationMessage.DisplayText) => message.DisplayText,
        _ => null,
    };

    /// <summary>Reads a member of the state of a stepper.</summary>
    /// <param name="state">The state.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static object? Read(StepperState state, string? member) => member switch
    {
        nameof(StepperState.ProgressText) => state.ProgressText,
        nameof(StepperState.CanGoPrevious) => state.CanGoPrevious,
        nameof(StepperState.CanGoNext) => state.CanGoNext,
        nameof(StepperState.CanFinish) => state.CanFinish,
        _ => null,
    };

    /// <summary>Reads a member of a step.</summary>
    /// <param name="step">The step.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static string? Read(StepDescriptor step, string? member) => member switch
    {
        nameof(StepDescriptor.DisplayTitle) => step.DisplayTitle,
        nameof(StepDescriptor.Status) => step.Status.ToString(),
        _ => null,
    };

    /// <summary>Reads a member of the state of a pager.</summary>
    /// <param name="state">The state.</param>
    /// <param name="member">The name of the member.</param>
    /// <returns>The value, or <see langword="null"/>.</returns>
    private static object? Read(PaginationState state, string? member) => member switch
    {
        nameof(PaginationState.SummaryText) => state.SummaryText,
        nameof(PaginationState.CanGoFirst) => state.CanGoFirst,
        nameof(PaginationState.CanGoPrevious) => state.CanGoPrevious,
        nameof(PaginationState.CanGoNext) => state.CanGoNext,
        nameof(PaginationState.CanGoLast) => state.CanGoLast,
        _ => null,
    };
}
