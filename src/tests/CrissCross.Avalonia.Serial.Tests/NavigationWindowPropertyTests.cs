// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using Avalonia.Controls.Presenters;
using CsCheck;
using Splat;
#if REACTIVELIST_REACTIVE
using CrissCross.Reactive.Avalonia;
using ReactiveUI.Binding.Reactive;
#else
using CrissCross.Avalonia;
using ReactiveUI;
using ReactiveUI.Binding;
#endif
using static CrissCross.Avalonia.Tests.NavigationTestDoubles;

namespace CrissCross.Avalonia.Tests;

/// <summary>Checks the names, settings and view models of navigation windows.</summary>
[TUnit.Core.Executors.TestExecutor<AvaloniaLocatorTestExecutor>]
public sealed class NavigationWindowPropertyTests
{
    /// <summary>The most steps in one history.</summary>
    private const int MostSteps = 12;

    /// <summary>The kind of name that is missing.</summary>
    private const int NullKind = 0;

    /// <summary>The kind of name that is empty.</summary>
    private const int EmptyKind = 1;

    /// <summary>The kind of name that is only spaces.</summary>
    private const int BlankKind = 2;

    /// <summary>The kind of name that is not blank.</summary>
    private const int UniqueKind = 3;

    /// <summary>The names a window or host may be given, including blank ones.</summary>
    private static readonly Gen<string?> Names = Gen.OneOf(null, string.Empty, "  ", "alpha", "beta");

    /// <summary>One thing that can be done to a window.</summary>
    internal enum Step
    {
        /// <summary>Names the window.</summary>
        SetName = 0,

        /// <summary>Sets the host name.</summary>
        SetHostName = 1,

        /// <summary>Reads the host name.</summary>
        ReadHostName = 2,

        /// <summary>Allows or forbids going back.</summary>
        SetBack = 3,

        /// <summary>Closes the window.</summary>
        Close = 4,
    }

    /// <summary>Checks any mix of naming and closing leaves the host name and the frame as documented.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnPropertyChanged_MakesTheHostNameFollowTheNamesGiven() =>
        await Assert.That(static () => Gen.Select(Gen.Enum<Step>(), Names, Gen.Bool.Nullable(), static (step, name, back) => new NamingStep(step, name, back))
            .Array[0, MostSteps]
            .Sample(MatchesModel, threads: 1)).ThrowsNothing();

    /// <summary>Checks the view model of a window is whatever it was last given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ViewModel_IsTheLastOneGiven() =>
        await Assert.That(static () => Gen.Select(Gen.String.Null(), Gen.Bool, Drawn.Of).Array[1, MostSteps].Sample(
            static values =>
            {
                var window = new NavigationWindow();
                var typed = new NavigationWindow<PageViewModel>();
                try
                {
                    return Array.TrueForAll(values, value =>
                    {
                        var (text, throughProperty) = value;
                        var model = text is null ? null : new PageViewModel();
                        if (throughProperty)
                        {
                            _ = window.SetValue(NavigationWindow.ViewModelProperty, text);
                            ((IViewFor)typed).ViewModel = model;
                        }
                        else
                        {
                            window.ViewModel = text;
                            typed.ViewModel = model;
                        }

                        return ReferenceEquals(window.ViewModel, text)
                            && ReferenceEquals(window.GetValue(NavigationWindow.ViewModelProperty), text)
                            && ReferenceEquals(typed.ViewModel, model)
                            && ReferenceEquals(typed.BindingRoot, model)
                            && ReferenceEquals(((IViewFor)typed).ViewModel, model)
                            && ReferenceEquals(typed.GetValue(NavigationWindow.ViewModelProperty), model);
                    });
                }
                finally
                {
                    window.Close();
                    typed.Close();
                }
            },
            iter: 30,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks an opened typed window holds the given view model, else the registered one, else a new one.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task OnOpened_GivesATypedWindowAViewModel() =>
        await Assert.That(static () => Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (isGiven, isRegistered) =>
            {
                var given = isGiven ? new PageViewModel() : null;
                var registered = isRegistered ? new PageViewModel() : null;
                AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
                if (registered is not null)
                {
                    AppLocator.CurrentMutable.RegisterConstant(registered);
                }

                var window = new NavigationWindow<PageViewModel> { ViewModel = given };
                try
                {
                    window.Show();
                    var expected = given ?? registered;
                    return expected is null ? window.ViewModel is not null : ReferenceEquals(window.ViewModel, expected);
                }
                finally
                {
                    window.Close();
                    AppLocator.CurrentMutable.UnregisterAll<PageViewModel>();
                }
            },
            iter: 20,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks only the empty main presenter receives the frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task EmptyMainPresenter_ReceivesTheFrame() =>
        await Assert.That(static () => Gen.Select(PresenterNames, Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (presenterName, hasContent, hasFrame) =>
            {
                var window = new TestNavigationWindow();
                if (!hasFrame)
                {
                    _ = window.SetValue(NavigationWindow.NavigationFrameProperty, null);
                }

                object? content = hasContent ? "taken" : null;
                ContentPresenter presenter = new() { Name = presenterName, Content = content };
                var isMain = presenterName == "PART_ContentPresenter";
                var accepted = window.Register(presenter);
                var isRight = accepted == isMain
                    && ReferenceEquals(presenter.Content, content ?? (isMain ? window.NavigationFrame : null));
                window.Close();
                return isRight;
            },
            threads: 1)).ThrowsNothing();

    /// <summary>Checks a window that is shown and closed names its frame, gives it the setting, and leaves no route behind.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShownThenClosedWindow_NamesAndReleasesItsFrame() =>
        await Assert.That(static () => Gen.Select(Gen.Int[0, UniqueKind], Gen.Int[0, UniqueKind], Gen.Bool.Nullable(), Drawn.Of).Sample(
            static (nameKind, hostKind, back) =>
            {
                var name = NameOfKind(nameKind, "window");
                var hostName = NameOfKind(hostKind, "host");
                var window = new NavigationWindow();
                var generated = window.NavigationFrame!.HostName;
                window.Name = name;
                window.HostName = hostName;
                window.NavigateBackIsEnabled = back;
                var fallback = nameKind == UniqueKind ? name! : generated;
                var expected = hostKind == UniqueKind ? hostName! : fallback;
                window.Show();
                var frame = window.NavigationFrame!;
                var isShown = frame.HostName == expected && frame.NavigateBackIsEnabled == back && IsRegistered(expected);
                window.Close();
                return isShown && frame.IsDisposed && !IsRegistered(expected) && !IsRegistered(generated);
            },
            iter: 40,
            threads: 1)).ThrowsNothing();

    /// <summary>Makes a missing, empty, blank or unique name.</summary>
    /// <param name="kind">Which of those to make.</param>
    /// <param name="prefix">A word that says what the name is for.</param>
    /// <returns>The name.</returns>
    private static string? NameOfKind(int kind, string prefix) => kind switch
    {
        NullKind => null,
        EmptyKind => string.Empty,
        BlankKind => "  ",
        _ => UniqueName(prefix),
    };

    /// <summary>Runs steps against a window and a model of its naming.</summary>
    /// <param name="steps">Each step, with the name or setting it uses.</param>
    /// <returns>Whether the window always matched the model.</returns>
    private static bool MatchesModel(NamingStep[] steps)
    {
        var window = new NavigationWindow();
        var model = new NamingModel(window);
        try
        {
            foreach (var (step, name, back) in steps)
            {
                if (!model.Apply(step, name, back))
                {
                    return false;
                }
            }

            return model.Check();
        }
        finally
        {
            window.Close();
        }
    }

    /// <summary>What a window should hold.</summary>
    /// <param name="window">The window.</param>
    private sealed class NamingModel(NavigationWindow window)
    {
        /// <summary>The name made up for a window that has none.</summary>
        private readonly string _generated =
            $"__crisscross_navhost_NavigationWindow_{RuntimeHelpers.GetHashCode(window):X8}";

        /// <summary>The window name.</summary>
        private string? _name;

        /// <summary>The stored host name, where the empty string stands for the generated one.</summary>
        private string? _stored = string.Empty;

        /// <summary>The host name the frame was last given.</summary>
        private string? _frame = string.Empty;

        /// <summary>Whether back navigation is enabled.</summary>
        private bool? _back = true;

        /// <summary>Whether the window is closed.</summary>
        private bool _closed;

        /// <summary>Does one step to the window and the model.</summary>
        /// <param name="step">The step.</param>
        /// <param name="name">The name to use.</param>
        /// <param name="back">The back setting to use.</param>
        /// <returns>Whether the window matched the model.</returns>
        internal bool Apply(Step step, string? name, bool? back)
        {
            if (step == Step.ReadHostName)
            {
                return Check();
            }

            if (step == Step.SetName)
            {
                window.Name = name;
                _name = name;
            }
            else if (step == Step.SetHostName)
            {
                window.HostName = name;
                SetHostName(name);
            }
            else if (step == Step.SetBack)
            {
                window.NavigateBackIsEnabled = back;
                _back = back;
            }
            else
            {
                window.Close();
                _closed = true;
            }

            return HasBackSetting() && ExposesItsFrame();
        }

        /// <summary>Reads the host name, which replaces a generated name with the window name, and compares it.</summary>
        /// <returns>Whether the window and its frame matched the model.</returns>
        internal bool Check()
        {
            if (_stored?.Length == 0 && !string.IsNullOrWhiteSpace(_name))
            {
                SetHostName(_name);
            }

            var expected = Spell(_stored) ?? _name;
            return window.HostName == expected && HasName(expected) && window.NavigationFrame!.HostName == Spell(_frame);
        }

        /// <summary>Gets whether the window and its frame hold the back setting.</summary>
        /// <returns>Whether every way of reading it agrees with the model.</returns>
        private bool HasBackSetting() =>
            window.NavigationFrame!.NavigateBackIsEnabled == _back
            && window.NavigateBackIsEnabled == _back
            && window.GetValue(NavigationWindow.NavigateBackIsEnabledProperty) == _back;

        /// <summary>Gets whether the window reports the frame it holds, and that frame's back stream.</summary>
        /// <returns>Whether they agree.</returns>
        private bool ExposesItsFrame() =>
            ReferenceEquals(window.GetValue(NavigationWindow.NavigationFrameProperty), window.NavigationFrame)
            && ReferenceEquals(window.CanNavigateBack, window.NavigationFrame!.CanNavigateBackObservable);

        /// <summary>Gets whether navigation knows the window by a name.</summary>
        /// <param name="expected">The name.</param>
        /// <returns>Whether both navigation interfaces report it.</returns>
        private bool HasName(string? expected) =>
            ((ISetNavigation)window).Name == expected && ((IUseNavigation)window).Name == expected;

        /// <summary>Turns the stand in for a generated name into that name.</summary>
        /// <param name="name">The name in the model.</param>
        /// <returns>The name the window should report.</returns>
        private string? Spell(string? name) => name?.Length == 0 ? _generated : name;

        /// <summary>Records a new host name.</summary>
        /// <param name="value">The value given.</param>
        private void SetHostName(string? value)
        {
            _stored = string.IsNullOrWhiteSpace(value) ? null : value;
            if (_closed)
            {
                return;
            }

            _stored ??= string.IsNullOrWhiteSpace(_name) ? string.Empty : _name;
            _frame = _stored;
        }
    }
}
