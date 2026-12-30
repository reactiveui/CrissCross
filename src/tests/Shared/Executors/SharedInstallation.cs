// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

namespace CrissCross.TestExecutors;

/// <summary>
/// Process-wide test state that test executors share between tests that run at the same time: the first test to
/// acquire it installs it, and the last to release it puts the previous state back.
/// </summary>
/// <param name="install">Installs the state and returns the action that removes it.</param>
internal sealed class SharedInstallation(Func<Action> install)
{
    /// <summary>Guards the count and the installation.</summary>
    private readonly Lock _gate = new();

    /// <summary>The number of tests that are using the state.</summary>
    private int _users;

    /// <summary>Takes the state down.</summary>
    private Action? _remove;

    /// <summary>Runs a test with the state installed.</summary>
    /// <param name="action">The test.</param>
    /// <returns>A task representing the test.</returns>
    internal async ValueTask Run(Func<ValueTask> action)
    {
        ArgumentNullException.ThrowIfNull(action);
        lock (_gate)
        {
            if (_users == 0)
            {
                _remove = install();
            }

            _users++;
        }

        try
        {
            await action();
        }
        finally
        {
            lock (_gate)
            {
                _users--;
                if (_users == 0)
                {
                    _remove!();
                }
            }
        }
    }
}
