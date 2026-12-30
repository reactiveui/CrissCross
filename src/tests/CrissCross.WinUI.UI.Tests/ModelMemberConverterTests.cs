// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Converters;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Converters;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks <see cref="ModelMemberConverter"/>.</summary>
public sealed class ModelMemberConverterTests
{
    /// <summary>The name of the member SummaryText.</summary>
    private const string SummaryTextMember = "SummaryText";

    /// <summary>The name of the member DisplayText.</summary>
    private const string DisplayTextMember = "DisplayText";

    /// <summary>The name of the member DisplayTitle.</summary>
    private const string DisplayTitleMember = "DisplayTitle";

    /// <summary>A name no model has.</summary>
    private const string Unknown = "Unknown";

    /// <summary>Each member that a template names is read from its model, and nothing else is.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Read_ReadsTheMembersTemplatesName()
    {
        const int pageSize = 10;
        const int items = 55;
        FilterDescriptor[] descriptors = [new("name", "Name", FilterEditorKind.Text)];
        var property = new PropertyDescriptorModel("width", "Width");
        PropertyDescriptorModel[] properties = [property];
        var step = new StepDescriptor("one", "One");
        var message = new ValidationMessage("name", "Name", "Wrong", ValidationSeverity.Error);
        ValidationMessage[] messages = [message];
        StepDescriptor[] steps = [step];
        ModelAndMembers[] cases =
        [
            new ModelAndMembers(new DataFilterPanelState(descriptors), [SummaryTextMember, "Descriptors", "ActiveTokens", "CanClear", "CanApply"]),
            new ModelAndMembers(descriptors[0], ["DisplayName"]),
            new ModelAndMembers(new FilterToken("name", FilterOperator.Contains, "a", "Name a"), [DisplayTextMember, "IsRemovable"]),
            new ModelAndMembers(new PropertyGridState(properties), [SummaryTextMember, "CanReset", "CanCommit"]),
            new ModelAndMembers(new PropertyDescriptorGroup("General", properties), ["Name", "Descriptors"]),
            new ModelAndMembers(property, ["DisplayName", "ValueDisplayText", "CanReset"]),
            new ModelAndMembers(new ValidationSummaryState(messages), [SummaryTextMember]),
            new ModelAndMembers(message, ["Severity", DisplayTextMember]),
            new ModelAndMembers(new StepperState(steps), ["ProgressText", "CanGoPrevious", "CanGoNext", "CanFinish"]),
            new ModelAndMembers(step, [DisplayTitleMember, "Status"]),
            new ModelAndMembers(new PaginationState(1, pageSize, items), [SummaryTextMember, "CanGoFirst", "CanGoPrevious", "CanGoNext", "CanGoLast"]),
            new ModelAndMembers(new ThemePreferenceState(ThemeChoice.System, ThemeChoice.Light, true), [DisplayTextMember]),
        ];

        foreach (var (model, members) in cases)
        {
            foreach (var member in members)
            {
                await Assert.That(ModelMemberConverter.Read(model, member)).IsNotNull();
            }

            await Assert.That(ModelMemberConverter.Read(model, Unknown)).IsNull();
        }

        // A property without a reset command has none to read.
        await Assert.That(ModelMemberConverter.Read(property, "ResetCommand")).IsNull();
        await Assert.That(ModelMemberConverter.Read("text", "Length")).IsNull();
    }

    /// <summary>A member that cannot be read leaves the binding unset, and nothing is written back.</summary>
    /// <returns>The completion of the test.</returns>
    [Test]
    public async Task Convert_LeavesAnUnknownMemberUnset()
    {
        var converter = new ModelMemberConverter();
        var step = new StepDescriptor("one", "One");

        await Assert.That(converter.Convert(step, typeof(string), DisplayTitleMember, "en")).IsEqualTo("One");
        await Assert.That(converter.Convert(null, typeof(string), DisplayTitleMember, "en")).IsEqualTo(DependencyProperty.UnsetValue);
        await Assert.That(converter.ConvertBack("One", typeof(StepDescriptor), DisplayTitleMember, "en")).IsEqualTo(DependencyProperty.UnsetValue);
    }
}
