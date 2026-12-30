// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <see cref="PropertyGridState"/>.</summary>
public partial class PropertyGridStateTests
{
    /// <summary>Provides the manual choice label.</summary>
    private const string ManualLabel = "Manual";

    /// <summary>Provides the connection category name.</summary>
    private const string ConnectionCategory = "Connection";

    /// <summary>Provides the expected descriptor count.</summary>
    private const int ExpectedDescriptorCount = 3;

    /// <summary>Provides the expected visible descriptor count.</summary>
    private const int ExpectedVisibleDescriptorCount = 2;

    /// <summary>Provides the modified property value.</summary>
    private const int ModifiedPropertyValue = 5;

    /// <summary>Provides the original property value.</summary>
    private const int OriginalPropertyValue = 3;

    /// <summary>Provides the expected modified descriptor count.</summary>
    private const int ExpectedModifiedDescriptorCount = 2;

    /// <summary>Gets a symbol for timeout display-name assertions.</summary>
    private static string Timeout => nameof(Timeout);

    /// <summary>Verifies that property search filters the categories and that an invalid property blocks committing changes.</summary>
    /// <returns>A task that represents the asynchronous operation.</returns>
    [Test]
    public async Task PropertyGridState_SearchAndCategories_ReportsVisibleEditableInvalidDescriptors()
    {
        var descriptors = new[]
        {
            new PropertyDescriptorModel(
                "endpoint",
                "Endpoint",
                new PropertyDescriptorOptions { Category = ConnectionCategory, Value = "opc.tcp://localhost", OriginalValue = "opc.tcp://localhost", }),
            new PropertyDescriptorModel(
                "timeout",
                nameof(Timeout),
                new PropertyDescriptorOptions { Category = ConnectionCategory, EditorKind = PropertyEditorKind.Number, Value = ModifiedPropertyValue, OriginalValue = OriginalPropertyValue, }),
            new PropertyDescriptorModel(
                "mode",
                "Mode",
                new PropertyDescriptorOptions
                {
                    Category = "Advanced",
                    EditorKind = PropertyEditorKind.Enum,
                    Value = ManualLabel,
                    OriginalValue = "Automatic",
                    Choices = ["Automatic", ManualLabel],
                    ValidationMessages = [new ValidationMessage("mode", "Mode", "Manual mode is unavailable")],
                }),
        };

        var state = new PropertyGridState(descriptors, "connection");

        await Assert.That(state.DescriptorCount).IsEqualTo(ExpectedDescriptorCount);
        await Assert.That(state.VisibleDescriptorCount).IsEqualTo(ExpectedVisibleDescriptorCount);
        await Assert.That(state.EditableDescriptorCount).IsEqualTo(ExpectedDescriptorCount);
        await Assert.That(state.ModifiedDescriptorCount).IsEqualTo(ExpectedModifiedDescriptorCount);
        await Assert.That(state.InvalidDescriptorCount).IsEqualTo(1);
        await Assert.That(state.CanCommit).IsFalse();
        await Assert.That(state.Categories).Count().IsEqualTo(1);
        await Assert.That(state.Categories[0].Name).IsEqualTo(ConnectionCategory);
        await Assert.That(state.GetDescriptor("timeout")?.IsModified).IsTrue();
    }
}
