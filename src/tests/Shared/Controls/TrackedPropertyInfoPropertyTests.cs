// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if CRISSCROSS_WINUI && REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Configuration;

namespace CrissCross.Reactive.WinUI.UI.Tests.SharedWithWpf;
#elif CRISSCROSS_WINUI
using CrissCross.WinUI.UI.Configuration;

namespace CrissCross.WinUI.UI.Tests.SharedWithWpf;
#elif REACTIVE_SHIM
using CrissCross.Reactive.WPF.UI.Configuration;

namespace CrissCross.Reactive.WPF.UI.Tests;
#else
using CrissCross.WPF.UI.Configuration;

namespace CrissCross.WPF.UI.Tests;
#endif

/// <summary>Properties of the description of a tracked property.</summary>
public sealed class TrackedPropertyInfoPropertyTests
{
    /// <summary>Verifies the record keeps its parts and compares by value.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Record_KeepsItsPartsAndComparesByValue()
    {
        Gen.Select(Gen.Bool, Gen.Int, Drawn.Of).Sample(static (specified, standard) =>
        {
            Func<object, object?> getter = static target => target;
            Action<object, object?> setter = static (_, _) => { };
            var info = new TrackedPropertyInfo(getter, setter, specified, standard);
            var same = new TrackedPropertyInfo(getter, setter, specified, standard);
            var other = info with { DefaultValue = standard + 1L };
            var (readGetter, readSetter, readSpecified, readDefault) = info;
            return info.Getter == getter && info.Setter == setter && info.IsDefaultSpecified == specified
                && Equals(info.DefaultValue, standard) && readGetter == getter && readSetter == setter
                && readSpecified == specified && Equals(readDefault, standard)
                && info == same && info.Equals((object)same) && info.GetHashCode() == same.GetHashCode()
                && info != other && info.ToString().Length > 0;
        });
        await Task.CompletedTask;
    }

    /// <summary>Verifies the shorter forms record whether a default was given.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task ShortForms_RecordWhetherADefaultWasGiven() =>
        await Assert.That(static () => Gen.Int.Sample(static standard =>
        {
            Func<object, object?> getter = static target => target;
            Action<object, object?> setter = static (_, _) => { };
            var without = new TrackedPropertyInfo(getter, setter);
            var with = new TrackedPropertyInfo(getter, setter, standard);
            return !without.IsDefaultSpecified
                && without.DefaultValue is null
                && with.IsDefaultSpecified
                && Equals(with.DefaultValue, standard);
        })).ThrowsNothing();
}
