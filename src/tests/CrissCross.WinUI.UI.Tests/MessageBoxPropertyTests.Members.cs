// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;
#if REACTIVE_SHIM
using MessageBox = CrissCross.Reactive.WinUI.UI.Controls.MessageBox;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using MessageBox = CrissCross.WinUI.UI.Controls.MessageBox;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the members of <c>MessageBox</c>.</summary>
public sealed partial class MessageBoxPropertyTests
{
    /// <summary>The width of the content.</summary>
    private const int Side = 200;

    /// <summary>A button answers the waiting caller, and the chrome has a command for the buttons.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task TcsAndOnButtonClickAndTemplateButtonCommand_AnswerTheCaller() =>
        await Assert.That(await UiProperty.SampleWindows(
            Gen.Enum<Controls.MessageBoxButton>(),
            static button =>
            {
                var box = new ProbeBox();
                var waiting = box.Wait();
                var command = box.TemplateButtonCommand is not null;
                box.Click(button);
                return command && waiting.IsCompletedSuccessfully;
            })).IsTrue();

    /// <summary>The window takes the size of its content and sits in the middle of the screen.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ResizeToContentSizeAndCenterWindowOnScreenAndOnLoaded_PlaceTheWindow() =>
        await Assert.That(await UiProperty.SampleWindows(
            Gen.Select(Gen.Int[50, 200], Gen.Int[1, 100], Drawn.Of),
            static input =>
            {
                var (height, more) = input;
                var box = new ProbeBox();
                var content = new Microsoft.UI.Xaml.Controls.Border { Width = Side, Height = height };
                box.Resize(content);
                var first = box.AppWindow.Size.Height;
                content.Height = height + more;
                box.Resize(content);
                var grew = box.AppWindow.Size.Height >= first;
                box.Resize(null!);

                // Loading sizes the box to its own content and, with no owner, centres it on the screen.
                box.Load();
                var placed = box.AppWindow.Position;
                box.Center();
                var same = box.AppWindow.Position.X == placed.X && box.AppWindow.Position.Y == placed.Y;
                ((Microsoft.UI.Xaml.Window)box).Close();
                return grew && same;
            })).IsTrue();

    /// <summary>Exposes the protected members.</summary>
    private sealed class ProbeBox : MessageBox
    {
        /// <summary>Starts waiting for an answer.</summary>
        /// <returns>The answer.</returns>
        internal Task<Controls.MessageBoxResult> Wait()
        {
            Tcs = new(TaskCreationOptions.RunContinuationsAsynchronously);
            return Tcs.Task;
        }

        /// <summary>Presses a button.</summary>
        /// <param name="button">The button.</param>
        internal void Click(Controls.MessageBoxButton button)
        {
            OnButtonClick(button);
            Tcs = null;
        }

        /// <summary>Sizes the window.</summary>
        /// <param name="content">The content.</param>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Resize(Microsoft.UI.Xaml.UIElement content) => ResizeToContentSize(content);

        /// <summary>Centers the window.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Center() => CenterWindowOnScreen();

        /// <summary>Runs the loaded step.</summary>
        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        internal void Load() => OnLoaded();
    }
}
