// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Avalonia.Controls;
using Avalonia.Threading;
using Avalonia.VisualTree;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia.UI.Controls;
#else
using CrissCross.Avalonia.UI.Controls;
#endif
using Button = Avalonia.Controls.Button;

namespace CrissCross.Avalonia.UI.Tests;

/// <summary>Checks which template button a click is traced back to.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaUiTestExecutor>]
public sealed class TemplateButtonSourceTests
{
    /// <summary>The longest time to wait for a message box to close.</summary>
    private static readonly TimeSpan CloseTimeout = TimeSpan.FromSeconds(10);

    /// <summary>Checks each button of a control's own template gives its value.</summary>
    /// <param name="partName">The name of the template part.</param>
    /// <param name="expected">The button it stands for.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(TemplateButtonSource.PrimaryButtonPart, MessageBoxButton.Primary)]
    [Arguments(TemplateButtonSource.SecondaryButtonPart, MessageBoxButton.Secondary)]
    [Arguments(TemplateButtonSource.CloseButtonPart, MessageBoxButton.Close)]
    public async Task Find_GivesTheButtonOfTheOwnersTemplate(string partName, MessageBoxButton expected)
    {
        var box = new MessageBox();
        var result = box.ShowDialogAsync();
        Dispatcher.UIThread.RunJobs();
        var found = FindOwnButton(box, TemplatePart(box, partName));
        box.Close(MessageBoxResult.None);
        _ = await result.WaitAsync(CloseTimeout);

        await Assert.That(found).IsEqualTo(expected);
    }

    /// <summary>Checks a template button of one control is not taken for a button of another.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_IgnoresAButtonOfAnotherTemplate()
    {
        var box = new MessageBox();
        var other = new MessageBox();
        var result = box.ShowDialogAsync();
        Dispatcher.UIThread.RunJobs();
        var found = FindOwnButton(other, TemplatePart(box, TemplateButtonSource.PrimaryButtonPart));
        box.Close(MessageBoxResult.None);
        _ = await result.WaitAsync(CloseTimeout);

        await Assert.That(found).IsNull();
    }

    /// <summary>Checks a button in the content is ignored, even when it has the name of a template part.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_IgnoresAButtonInTheContent()
    {
        var box = new MessageBox();
        var inner = new Button { Name = TemplateButtonSource.PrimaryButtonPart };

        await Assert.That(FindOwnButton(box, inner)).IsNull();
    }

    /// <summary>Checks a source that is not a control, or no source at all, gives no button.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Find_IgnoresASourceThatIsNotAControl()
    {
        var box = new MessageBox();

        using (Assert.Multiple())
        {
            await Assert.That(FindOwnButton(box, null)).IsNull();
            await Assert.That(FindOwnButton(box, TemplateButtonSource.PrimaryButtonPart)).IsNull();
        }
    }

    /// <summary>Checks a part name that is not a button gives no button.</summary>
    /// <param name="partName">The name of the template part.</param>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [Arguments(null)]
    [Arguments("")]
    [Arguments("PART_Title")]
    [Arguments("part_primarybutton")]
    public async Task Find_GivesNothingForAnotherPartName(string? partName) =>
        await Assert.That(TemplateButtonSource.Find(partName, MessageBoxButton.Primary, MessageBoxButton.Secondary, MessageBoxButton.Close)).IsNull();

    /// <summary>Asks which of a message box's own buttons a source is.</summary>
    /// <param name="owner">The message box.</param>
    /// <param name="source">The source of the click.</param>
    /// <returns>The button, or <see langword="null"/>.</returns>
    [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
    private static MessageBoxButton? FindOwnButton(MessageBox owner, object? source) =>
        TemplateButtonSource.Find(source, owner, MessageBoxButton.Primary, MessageBoxButton.Secondary, MessageBoxButton.Close);

    /// <summary>Finds a named button in the template of a control that is shown.</summary>
    /// <param name="control">The control.</param>
    /// <param name="partName">The name of the template part.</param>
    /// <returns>The button.</returns>
    /// <exception cref="InvalidOperationException">The template has no such button.</exception>
    private static Button TemplatePart(Control control, string partName)
    {
        foreach (var visual in control.GetVisualDescendants())
        {
            if (visual is Button button && button.Name == partName)
            {
                return button;
            }
        }

        throw new InvalidOperationException($"The template has no button named {partName}.");
    }
}
