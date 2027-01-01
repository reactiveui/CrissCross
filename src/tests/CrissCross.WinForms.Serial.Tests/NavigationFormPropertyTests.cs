// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

#if REACTIVE_SHIM
namespace CrissCross.Reactive.WinForms.Tests;
#else
namespace CrissCross.WinForms.Tests;
#endif

/// <summary>Property tests for <see cref="NavigationForm"/>.</summary>
public sealed partial class NavigationFormPropertyTests
{
    /// <summary>The pages in a history that has something to go back to.</summary>
    private const int TwoPages = 2;

    /// <summary>Verifies settings changed in any order before and after loading reach the frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Settings_InAnyOrder_ReachTheFrame() => await Assert.That(static () =>
        Gen.Select(Gen.Int[(int)FormStep.Enable, (int)FormStep.Load], Gen.Bool, Gen.Enum<DockStyle>(), TestGenerators.Names, Drawn.Of).Array[1, 12].Sample(
            static changes =>
            {
                using var model = new FormModel();
                foreach (var (step, enabled, dock, name) in changes)
                {
                    if (!model.Apply((FormStep)step, enabled, dock, name))
                    {
                        return false;
                    }
                }

                return model.RoutesIfLoaded();
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies the host name falls back to the form name, and the frame always gets a usable name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task HostName_BeforeLoad_FallsBackForBlankValues() => await Assert.That(static () =>
        Gen.Select(TestGenerators.Names, Gen.OneOf(string.Empty, "FormName"), Drawn.Of).Sample(
            static (configured, formName) =>
            {
                using var form = new NavigationForm { Name = formName };
                form.HostName = configured;
                var expected = string.IsNullOrWhiteSpace(configured) ? formName : configured;
                return form.HostName == expected
                    && !string.IsNullOrWhiteSpace(form.NavigationFrame.HostName)
                    && (expected.Length == 0 || form.NavigationFrame.HostName == expected)
                    && ((ISetNavigation)form).Name == expected
                    && ((IUseNavigation)form).Name == expected;
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies loading registers the frame under the chosen name and reports back availability.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task OnLoad_RegistersTheFrameAndTracksHistory() => await Assert.That(static () =>
        Gen.Select(Gen.Int[0, 2], Gen.Int[1, 5], Drawn.Of).Sample(
            static (naming, pages) =>
            {
                using var form = new TestForm();
                var unique = $"Form{Guid.NewGuid():N}";
                if (naming == 1)
                {
                    form.Name = unique;
                }
                else if (naming > 1)
                {
                    form.HostName = unique;
                }

                var canGoBack = new List<bool>();
                using var subscription = form.CanNavigateBack.Subscribe(canGoBack.Add);
                form.RaiseLoad();
                var models = TestPages.Visit(form, pages);
                var forwardStates = canGoBack.ToArray();
                var back = new Route(form.HostName!).NavigateBack(form.HostName);

                return (naming == 0 ? form.HostName!.StartsWith("__crisscross_navhost_", StringComparison.Ordinal) : form.HostName == unique)
                    && form.NavigationFrame.Name == form.HostName
                    && form.Controls.Contains(form.NavigationFrame)
                    && IsFalseThenTrue(forwardStates, pages)
                    && ReferenceEquals(back, models[Math.Max(0, pages - TwoPages)]);
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies a loaded form keeps routing after it is renamed.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task HostName_ChangedAfterLoad_RoutesUnderTheNewName() => await Assert.That(static () =>
        Gen.Select(TestGenerators.Names, Gen.Bool, Drawn.Of).Sample(
            static (suffix, named) =>
            {
                using var form = new TestForm { Name = named ? $"Form{Guid.NewGuid():N}" : string.Empty };
                form.RaiseLoad();
                var first = TestPages.Visit(form, 1);
                form.HostName = string.IsNullOrWhiteSpace(suffix) ? suffix : $"{suffix}{Guid.NewGuid():N}";
                var second = TestPages.Visit(form, 1);

                return form.NavigationFrame.NavigationStack.Count == TwoPages
                    && ReferenceEquals(((IViewFor)form.NavigationFrame.Content!).ViewModel, second[0])
                    && ReferenceEquals(new Route(form.NavigationFrame.HostName).NavigateBack(form.NavigationFrame.HostName), first[0]);
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies loading registers the frame only outside design mode.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task OnLoad_RegistersOnlyOutsideDesignMode() => await Assert.That(static () =>
        Gen.Select(Gen.Bool, Gen.Bool, Drawn.Of).Sample(
            static (design, rename) =>
            {
                var name = $"Design{Guid.NewGuid():N}";
                using var form = new TestForm { HostName = name };
                if (design)
                {
                    form.Site = new DesignModeSite(form);
                }

                form.RaiseLoad();
                if (rename)
                {
                    name = $"{name}Renamed";
                    form.HostName = name;
                }

                return form.Controls.Contains(form.NavigationFrame)
                    && form.NavigationFrame.HostName == name
                    && TestPages.IsRegistered(name) != design;
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies disposing at any point leaves no route the form ever used, and an empty frame.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Dispose_AtAnyPoint_LeavesNoRouteAndAnEmptyFrame() => await Assert.That(static () =>
        Gen.Select(Gen.Enum<FormStep>(), Gen.Bool, Gen.Enum<DockStyle>(), TestGenerators.Names, Drawn.Of).Array[0, 16].Sample(
            static changes =>
            {
                using var model = new FormModel();
                foreach (var (step, enabled, dock, name) in changes)
                {
                    if (!model.Apply(step, enabled, dock, name))
                    {
                        return false;
                    }
                }

                return model.Apply(FormStep.Dispose, true, DockStyle.Fill, null) && model.IsReleased();
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Verifies showing a form through its contract loads it and registers the frame under the host name.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public async Task Show_ThroughTheContract_RegistersTheFrame() => await Assert.That(static () =>
        Gen.Bool.Sample(
            static named =>
            {
                using var form = new NavigationForm { ShowInTaskbar = false };
                if (named)
                {
                    form.HostName = $"Shown{Guid.NewGuid():N}";
                }

                ((INavigationHostForm)form).Show();

                return form.Visible
                    && form.Controls.Contains(form.NavigationFrame)
                    && TestPages.IsRegistered(form.NavigationFrame.HostName);
            },
            iter: TestGenerators.FormIterations,
            threads: 1)).ThrowsNothing();

    /// <summary>Checks that back availability turned on with the second page.</summary>
    /// <param name="states">The published states.</param>
    /// <param name="pages">The number of pages visited.</param>
    /// <returns>Whether there is one state per page, false only for the first.</returns>
    private static bool IsFalseThenTrue(bool[] states, int pages)
    {
        if (states.Length != pages)
        {
            return false;
        }

        for (var i = 0; i < states.Length; i++)
        {
            if (states[i] != i > 0)
            {
                return false;
            }
        }

        return true;
    }
}
