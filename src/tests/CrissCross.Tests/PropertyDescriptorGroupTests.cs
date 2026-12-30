// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.Tests;

/// <summary>Tests <c>PropertyDescriptorGroup</c>.</summary>
public sealed class PropertyDescriptorGroupTests
{
    /// <summary>Provides the review category and step key.</summary>
    private const string ReviewKey = "review";

    /// <summary>Provides the status field key.</summary>
    private const string StatusKey = "status";

    /// <summary>Provides the category name used by property-group scenarios.</summary>
    private const string PropertyGroupName = "group";

    /// <summary>Provides the field key used by expression scenarios.</summary>
    private const string ExpressionFieldKey = "field";

    /// <summary>Provides the display name used by validation scenarios.</summary>
    private const string InvalidDisplayName = "Invalid";

    /// <summary>Provides the display name used by field-validation scenarios.</summary>
    private const string FieldDisplayName = "Field";

    /// <summary>Checks the name and flags of empty and modified groups.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task BlankNameAndEmptyGroup_UseFallbacks()
    {
        var resetCommand = new DelegateCommand();
        var modified = new PropertyDescriptorModel(
            StatusKey,
            "Status",
            new PropertyDescriptorOptions { Category = ReviewKey, Value = true, OriginalValue = false, ResetCommand = resetCommand });
        var emptyGroup = new PropertyDescriptorGroup("   ");
        var modifiedGroup = new PropertyDescriptorGroup(ReviewKey, [modified]);
        await Assert.That(emptyGroup.Name).IsEqualTo("General");
        await Assert.That(emptyGroup.HasModifiedDescriptors).IsFalse();
        await Assert.That(emptyGroup.HasValidationErrors).IsFalse();
        await Assert.That(modifiedGroup.HasModifiedDescriptors).IsTrue();
    }

    /// <summary>Checks an empty group counts nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task NoDescriptors_GivesAnEmptyGroup()
    {
        var group = new PropertyDescriptorGroup(PropertyGroupName, []);
        await Assert.That(group.Count).IsEqualTo(0);
    }

    /// <summary>Checks a group of unchanged descriptors reports no change.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task UnmodifiedDescriptors_AreReportedSo()
    {
        var descriptor = new PropertyDescriptorModel("key", "Key");
        var group = new PropertyDescriptorGroup(PropertyGroupName, [descriptor]);
        await Assert.That(group.HasModifiedDescriptors).IsFalse();
    }

    /// <summary>Checks an invalid descriptor marks its group.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task InvalidDescriptor_MarksTheGroup()
    {
        var blocking = new ValidationMessage(ExpressionFieldKey, FieldDisplayName, InvalidDisplayName);
        var invalidDescriptor = new PropertyDescriptorModel(
            "invalid",
            InvalidDisplayName,
            new PropertyDescriptorOptions { ValidationMessages = [blocking], });
        var invalidGroup = new PropertyDescriptorGroup(InvalidDisplayName, [invalidDescriptor]);
        await Assert.That(invalidGroup.HasValidationErrors).IsTrue();
    }
}
