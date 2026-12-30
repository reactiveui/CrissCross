// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Markup;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI;
using MessageBoxAsync = CrissCross.Reactive.WinUI.UI.MessageBoxAsync;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI;
using MessageBoxAsync = CrissCross.WinUI.UI.MessageBoxAsync;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Checks how requests reach the thread of the window, and what old answers and templates do.</summary>
public sealed partial class MessageBoxAsyncPropertyTests
{
    /// <summary>Work that the thread takes passes on its answer and its error.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueueAsync_PassesOnTheAnswerAndTheError()
    {
        static bool RunNow(Action work)
        {
            work();
            return true;
        }

        const int answer = 7;

        var answered = await MessageBoxAsync.QueueAsync(RunNow, static () => Task.FromResult(answer));

        await Assert.That(answered).IsEqualTo(answer);
        await Assert.That(static async () => await MessageBoxAsync.QueueAsync<int>(RunNow, static () => throw new FormatException("bad")))
            .Throws<FormatException>();
    }

    /// <summary>A request for a thread that takes no more work fails.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task QueueAsync_WhenTheThreadTakesNoWork_Fails() =>
        await Assert.That(static async () => await MessageBoxAsync.QueueAsync(static _ => false, static () => Task.FromResult(1)))
            .Throws<InvalidOperationException>();

    /// <summary>A custom button that is pressed after its message was answered changes nothing.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task CustomButton_AfterTheAnswer_DoesNothing()
    {
        var answer = CustomMessageBoxResult.None;
        var after = Visibility.Visible;

        await Run(async (box, requester) =>
        {
            var shown = requester.MessageBoxShow(new CustomMessageBoxRequest { Title = "Pick", Buttons = (string[])["one"] });
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible && box.CustomButton0 is not null);
            Press(box.CustomButton0!);
            answer = await shown;
            Press(box.CustomButton0!);
            after = box.Visibility;
        });

        await Assert.That(answer).IsEqualTo(CustomMessageBoxResult.Custom0);
        await Assert.That(after).IsEqualTo(Visibility.Collapsed);
    }

    /// <summary>A second template with the same parts is taken over, and the box still shows messages.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnApplyTemplate_AgainWithTheParts_KeepsWorking()
    {
        const string parts =
            "<ControlTemplate xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\">"
            + "<Grid x:Name=\"PART_Overlay\"><Grid x:Name=\"PART_Message\"/></Grid></ControlTemplate>";
        var result = MessageBoxResult.None;

        await Run(async (box, requester) =>
        {
            box.Template = (ControlTemplate)XamlReader.Load(parts);
            _ = box.ApplyTemplate();
            box.Template = (ControlTemplate)XamlReader.Load(parts);
            _ = box.ApplyTemplate();
            var shown = requester.MessageBoxShow("text");
            _ = await TestWindow.WaitUntil(() => box.Visibility == Visibility.Visible);
            Press(box.OkButton);
            result = await shown;
        });

        await Assert.That(result).IsEqualTo(MessageBoxResult.OK);
    }
}
