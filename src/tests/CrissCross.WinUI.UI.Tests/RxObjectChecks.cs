// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.ComponentModel;
using System.Runtime.CompilerServices;
using CsCheck;
using ReactiveUI;

#if REACTIVE_SHIM
using CrissCross.Reactive;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Compares a type that is a reactive object with a plain model of one.</summary>
internal static class RxObjectChecks
{
    /// <summary>The samples of each property.</summary>
    private const int Iterations = 25;

    /// <summary>Checks the display name is kept and announced once for each change.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <returns>True when the object follows the model.</returns>
    internal static bool KeepsTheDisplayName<T>(Func<T> create)
        where T : IRxObject, IReactiveObject
    {
        Gen.OneOf(null, string.Empty, "one", "two").Array[1, 8].Sample(
            names =>
            {
                var subject = create();
                var announced = 0;
                subject.PropertyChanged += (_, e) => announced += e.PropertyName == nameof(IRxObject.DisplayName) ? 1 : 0;
                string? current = null;
                var changes = 0;
                foreach (var name in names)
                {
                    subject.DisplayName = name;
                    changes += string.Equals(current, name, StringComparison.Ordinal) ? 0 : 1;
                    current = name;
                }

                return subject.DisplayName == current && announced == changes && subject.Name == subject.GetType().FullName;
            },
            iter: Iterations,
            threads: 1);
        return true;
    }

    /// <summary>Checks disposing releases what the object owns.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="owned">Reads what the object disposes with itself.</param>
    /// <param name="isDisposed">Reads whether the object says it is disposed.</param>
    /// <returns>True when the object follows the model.</returns>
    internal static bool ReleasesWhatItOwns<T>(Func<T> create, Func<T, CompositeDisposable> owned, Func<T, bool> isDisposed)
        where T : IRxObject, IDisposable
    {
        Gen.Select(Gen.Int[0, 3], Gen.Int[0, 3], static (resources, disposals) => new ResourcesAndDisposals(resources, disposals)).Sample(
            counts =>
            {
                var subject = create();
                var released = new StrongBox<int>();
                for (var index = 0; index < counts.Resources; index++)
                {
                    owned(subject).Add(Scope.Create(released, static count => count.Value++));
                }

                for (var index = 0; index < counts.Disposals; index++)
                {
                    subject.Dispose();
                }

                var disposed = counts.Disposals > 0;
                return isDisposed(subject) == disposed && released.Value == (disposed ? counts.Resources : 0);
            },
            iter: Iterations,
            threads: 1);
        return true;
    }

    /// <summary>Checks the navigation notices leave the object as it was.</summary>
    /// <typeparam name="T">The type.</typeparam>
    /// <param name="create">Creates the object.</param>
    /// <param name="isDisposed">Reads whether the object says it is disposed.</param>
    /// <returns>True when nothing changes.</returns>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static bool IgnoresNavigation<T>(Func<T> create, Func<T, bool> isDisposed)
        where T : IRxObject, IReactiveObject
    {
        Gen.Int[0, 2].Array[1, 6].Sample(
            notices =>
            {
                var subject = create();
                List<PropertyChangedEventArgs> announced = [];
                subject.PropertyChanged += (_, e) => announced.Add(e);
                using CompositeDisposable disposables = [];
                foreach (var notice in notices)
                {
                    switch (notice)
                    {
                        case 0:
                        {
                            subject.WhenNavigatedFrom(null!);
                            break;
                        }

                        case 1:
                        {
                            subject.WhenNavigatedTo(null!, disposables);
                            break;
                        }

                        default:
                        {
                            subject.WhenNavigating(null!);
                            break;
                        }
                    }
                }

                return announced.Count == 0 && disposables.Count == 0 && !isDisposed(subject);
            },
            iter: Iterations,
            threads: 1);
        return true;
    }
}
