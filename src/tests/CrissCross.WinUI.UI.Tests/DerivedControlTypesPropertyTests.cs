// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using CsCheck;

#if REACTIVE_SHIM
using CrissCross.Reactive.WinUI.UI.Controls;

namespace CrissCross.Reactive.WinUI.UI.Tests;
#else
using CrissCross.WinUI.UI.Controls;

namespace CrissCross.WinUI.UI.Tests;
#endif

/// <summary>Properties of the record of the subclasses of the library controls.</summary>
public sealed class DerivedControlTypesPropertyTests
{
    /// <summary>Verifies that after any additions exactly the added types and their bases below the library type are recorded.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task Add_AnySequence_RecordsExactlyTheChains()
    {
        Type[] recordable = [typeof(First), typeof(Second), new Third().GetType(), new Other().GetType()];
        var passed = 0;
        Gen.Int[0, recordable.Length - 1].Array[0, 12].Sample(
            picks =>
            {
                passed++;
                var types = new DerivedControlTypes(static _ => null);
                HashSet<Type> model = [];
                foreach (var pick in picks)
                {
                    types.Add(recordable[pick], typeof(Button));
                    for (var current = recordable[pick]; current != typeof(Button); current = current.BaseType!)
                    {
                        _ = model.Add(current);
                    }
                }

                foreach (var type in recordable)
                {
                    var recorded = model.Contains(type);
                    if ((types.Find(type) is not null) != recorded || (types.Find(type.FullName!) is not null) != recorded)
                    {
                        return false;
                    }
                }

                return types.Find(typeof(Button)) is null;
            },
            threads: 1);

        await Assert.That(passed).IsGreaterThan(0);
    }

    /// <summary>One level below.</summary>
    private class First : Button;

    /// <summary>Two levels below.</summary>
    private class Second : First;

    /// <summary>Three levels below.</summary>
    private sealed class Third : Second;

    /// <summary>A second branch.</summary>
    private sealed class Other : Button;
}
