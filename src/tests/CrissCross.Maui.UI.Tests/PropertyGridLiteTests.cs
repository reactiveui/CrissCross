// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.Maui.Controls;
using static CrissCross.Maui.UI.Tests.MauiDescriptorPresenterBehaviorFixtures;

namespace CrissCross.Maui.UI.Tests;

/// <summary>Tests for <c>PropertyGridLite</c>.</summary>
public sealed class PropertyGridLiteTests
{
    /// <summary>Verifies the MAUI property grid renders grouped editors and commits edited descriptor state.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PropertyGridLite_Descriptors_EditReadOnlyValidationAndCommitPayloads()
    {
        var setValueCommand = new CaptureCommand();
        var commitCommand = new CaptureCommand();
        var flow = new PropertyDescriptorModel(
            FlowKey,
            "Flow target",
            new PropertyDescriptorOptions
            {
                Category = "Runtime",
                EditorKind = PropertyEditorKind.Number,
                Value = FlowOriginalValue,
                OriginalValue = FlowOriginalValue,
                SetValueCommand = setValueCommand,
                ValidationMessages = [new ValidationMessage("flow", "Flow target", "verify instrument range", ValidationSeverity.Warning)],
            });
        var serial = new PropertyDescriptorModel(
            SerialKey,
            "Serial number",
            new PropertyDescriptorOptions { Category = "Identity", Value = SerialValue, OriginalValue = SerialValue, IsReadOnly = true });
        var state = new PropertyGridState([flow, serial]);
        var target = new PropertyGridLite { CommitChangesCommand = commitCommand, PropertyGridState = state };
        var root = (VerticalStackLayout)target.Content!;
        var groups = (VerticalStackLayout)root.Children[1];

        var edited = target.EditProperty(FlowKey, FlowEditedValue);
        var rejectedReadOnly = target.EditProperty(SerialKey, "B-200");
        var committed = target.CommitChanges();
        var setValueDescriptor = (PropertyDescriptorModel)setValueCommand.LastParameter!;
        var committedState = (PropertyGridState)commitCommand.LastParameter!;

        await Assert.That(groups.Children.Count).IsEqualTo(PropertyGroupCount);
        await Assert.That(GetLabelTexts(target).Exists(static text => text.Contains("verify instrument range", StringComparison.Ordinal))).IsTrue();
        await Assert.That(edited).IsTrue();
        await Assert.That(rejectedReadOnly).IsFalse();
        await Assert.That(committed).IsTrue();
        await Assert.That(setValueDescriptor.Value).IsEqualTo(FlowEditedValue);
        await Assert.That(committedState.GetDescriptor(FlowKey)?.Value).IsEqualTo(FlowEditedValue);
        await Assert.That(committedState.GetDescriptor(SerialKey)?.Value).IsEqualTo(SerialValue);
        await Assert.That(committedState.CanCommit).IsTrue();
        await Assert.That(SemanticProperties.GetDescription(target)).Contains("modified");
    }
}
