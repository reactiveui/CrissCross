// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross;

/// <summary>
/// The CsCheck calls that spread the values of a drawn record over the parameters of a lambda. CsCheck has them for
/// generators of tuples. The tests draw named records, so that no tuple is made, and use these in their place.
/// </summary>
internal static class DrawnGenExtensions
{
    /// <summary>Spreads the 7 values of a drawn record.</summary>
    /// <typeparam name="T1">The type of the first value.</typeparam>
    /// <typeparam name="T2">The type of the second value.</typeparam>
    /// <typeparam name="T3">The type of the third value.</typeparam>
    /// <typeparam name="T4">The type of the fourth value.</typeparam>
    /// <typeparam name="T5">The type of the fifth value.</typeparam>
    /// <typeparam name="T6">The type of the sixth value.</typeparam>
    /// <typeparam name="T7">The type of the seventh value.</typeparam>
    /// <param name="gen">The generator of the records.</param>
    extension<T1, T2, T3, T4, T5, T6, T7>(Gen<Drawn<T1, T2, T3, T4, T5, T6, T7>> gen)
    {
        /// <summary>Checks that a rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Func<T1, T2, T3, T4, T5, T6, T7, bool> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6, T7>, string>? print = null) =>
            gen.Sample(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth, drawn.Seventh), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Action<T1, T2, T3, T4, T5, T6, T7> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6, T7>, string>? print = null) =>
            gen.Sample(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth, drawn.Seventh), writeLine, seed, iter, time, threads, print);

        /// <summary>Checks that an asynchronous rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, T5, T6, T7, Task<bool>> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6, T7>, string>? print = null) =>
            gen.SampleAsync(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth, drawn.Seventh), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an asynchronous assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, T5, T6, T7, Task> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6, T7>, string>? print = null) =>
            gen.SampleAsync(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth, drawn.Seventh), writeLine, seed, iter, time, threads, print);

        /// <summary>Makes a generator of what a selector makes of each case.</summary>
        /// <typeparam name="TResult">The type that the selector makes.</typeparam>
        /// <param name="selector">The selector, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<TResult> Select<TResult>(Func<T1, T2, T3, T4, T5, T6, T7, TResult> selector) =>
            gen.Select(drawn => selector(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth, drawn.Seventh));

        /// <summary>Makes a generator of the cases that a rule accepts.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<Drawn<T1, T2, T3, T4, T5, T6, T7>> Where(Func<T1, T2, T3, T4, T5, T6, T7, bool> predicate) =>
            gen.Where(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth, drawn.Seventh));
    }

    /// <summary>Spreads the 6 values of a drawn record.</summary>
    /// <typeparam name="T1">The type of the first value.</typeparam>
    /// <typeparam name="T2">The type of the second value.</typeparam>
    /// <typeparam name="T3">The type of the third value.</typeparam>
    /// <typeparam name="T4">The type of the fourth value.</typeparam>
    /// <typeparam name="T5">The type of the fifth value.</typeparam>
    /// <typeparam name="T6">The type of the sixth value.</typeparam>
    /// <param name="gen">The generator of the records.</param>
    extension<T1, T2, T3, T4, T5, T6>(Gen<Drawn<T1, T2, T3, T4, T5, T6>> gen)
    {
        /// <summary>Checks that a rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Func<T1, T2, T3, T4, T5, T6, bool> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6>, string>? print = null) =>
            gen.Sample(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Action<T1, T2, T3, T4, T5, T6> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6>, string>? print = null) =>
            gen.Sample(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth), writeLine, seed, iter, time, threads, print);

        /// <summary>Checks that an asynchronous rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, T5, T6, Task<bool>> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6>, string>? print = null) =>
            gen.SampleAsync(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an asynchronous assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, T5, T6, Task> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5, T6>, string>? print = null) =>
            gen.SampleAsync(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth), writeLine, seed, iter, time, threads, print);

        /// <summary>Makes a generator of what a selector makes of each case.</summary>
        /// <typeparam name="TResult">The type that the selector makes.</typeparam>
        /// <param name="selector">The selector, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<TResult> Select<TResult>(Func<T1, T2, T3, T4, T5, T6, TResult> selector) =>
            gen.Select(drawn => selector(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth));

        /// <summary>Makes a generator of the cases that a rule accepts.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<Drawn<T1, T2, T3, T4, T5, T6>> Where(Func<T1, T2, T3, T4, T5, T6, bool> predicate) =>
            gen.Where(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth, drawn.Sixth));
    }

    /// <summary>Spreads the 5 values of a drawn record.</summary>
    /// <typeparam name="T1">The type of the first value.</typeparam>
    /// <typeparam name="T2">The type of the second value.</typeparam>
    /// <typeparam name="T3">The type of the third value.</typeparam>
    /// <typeparam name="T4">The type of the fourth value.</typeparam>
    /// <typeparam name="T5">The type of the fifth value.</typeparam>
    /// <param name="gen">The generator of the records.</param>
    extension<T1, T2, T3, T4, T5>(Gen<Drawn<T1, T2, T3, T4, T5>> gen)
    {
        /// <summary>Checks that a rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Func<T1, T2, T3, T4, T5, bool> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5>, string>? print = null) =>
            gen.Sample(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Action<T1, T2, T3, T4, T5> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5>, string>? print = null) =>
            gen.Sample(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth), writeLine, seed, iter, time, threads, print);

        /// <summary>Checks that an asynchronous rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, T5, Task<bool>> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5>, string>? print = null) =>
            gen.SampleAsync(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an asynchronous assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, T5, Task> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4, T5>, string>? print = null) =>
            gen.SampleAsync(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth), writeLine, seed, iter, time, threads, print);

        /// <summary>Makes a generator of what a selector makes of each case.</summary>
        /// <typeparam name="TResult">The type that the selector makes.</typeparam>
        /// <param name="selector">The selector, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<TResult> Select<TResult>(Func<T1, T2, T3, T4, T5, TResult> selector) =>
            gen.Select(drawn => selector(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth));

        /// <summary>Makes a generator of the cases that a rule accepts.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<Drawn<T1, T2, T3, T4, T5>> Where(Func<T1, T2, T3, T4, T5, bool> predicate) =>
            gen.Where(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth, drawn.Fifth));
    }

    /// <summary>Spreads the 4 values of a drawn record.</summary>
    /// <typeparam name="T1">The type of the first value.</typeparam>
    /// <typeparam name="T2">The type of the second value.</typeparam>
    /// <typeparam name="T3">The type of the third value.</typeparam>
    /// <typeparam name="T4">The type of the fourth value.</typeparam>
    /// <param name="gen">The generator of the records.</param>
    extension<T1, T2, T3, T4>(Gen<Drawn<T1, T2, T3, T4>> gen)
    {
        /// <summary>Checks that a rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Func<T1, T2, T3, T4, bool> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4>, string>? print = null) =>
            gen.Sample(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Action<T1, T2, T3, T4> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4>, string>? print = null) =>
            gen.Sample(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth), writeLine, seed, iter, time, threads, print);

        /// <summary>Checks that an asynchronous rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, Task<bool>> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4>, string>? print = null) =>
            gen.SampleAsync(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an asynchronous assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, T4, Task> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3, T4>, string>? print = null) =>
            gen.SampleAsync(drawn => assert(drawn.First, drawn.Second, drawn.Third, drawn.Fourth), writeLine, seed, iter, time, threads, print);

        /// <summary>Makes a generator of what a selector makes of each case.</summary>
        /// <typeparam name="TResult">The type that the selector makes.</typeparam>
        /// <param name="selector">The selector, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<TResult> Select<TResult>(Func<T1, T2, T3, T4, TResult> selector) =>
            gen.Select(drawn => selector(drawn.First, drawn.Second, drawn.Third, drawn.Fourth));

        /// <summary>Makes a generator of the cases that a rule accepts.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<Drawn<T1, T2, T3, T4>> Where(Func<T1, T2, T3, T4, bool> predicate) =>
            gen.Where(drawn => predicate(drawn.First, drawn.Second, drawn.Third, drawn.Fourth));
    }

    /// <summary>Spreads the 3 values of a drawn record.</summary>
    /// <typeparam name="T1">The type of the first value.</typeparam>
    /// <typeparam name="T2">The type of the second value.</typeparam>
    /// <typeparam name="T3">The type of the third value.</typeparam>
    /// <param name="gen">The generator of the records.</param>
    extension<T1, T2, T3>(Gen<Drawn<T1, T2, T3>> gen)
    {
        /// <summary>Checks that a rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Func<T1, T2, T3, bool> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3>, string>? print = null) =>
            gen.Sample(drawn => predicate(drawn.First, drawn.Second, drawn.Third), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Action<T1, T2, T3> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3>, string>? print = null) =>
            gen.Sample(drawn => assert(drawn.First, drawn.Second, drawn.Third), writeLine, seed, iter, time, threads, print);

        /// <summary>Checks that an asynchronous rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, Task<bool>> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3>, string>? print = null) =>
            gen.SampleAsync(drawn => predicate(drawn.First, drawn.Second, drawn.Third), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an asynchronous assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, T3, Task> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2, T3>, string>? print = null) =>
            gen.SampleAsync(drawn => assert(drawn.First, drawn.Second, drawn.Third), writeLine, seed, iter, time, threads, print);

        /// <summary>Makes a generator of what a selector makes of each case.</summary>
        /// <typeparam name="TResult">The type that the selector makes.</typeparam>
        /// <param name="selector">The selector, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<TResult> Select<TResult>(Func<T1, T2, T3, TResult> selector) =>
            gen.Select(drawn => selector(drawn.First, drawn.Second, drawn.Third));

        /// <summary>Makes a generator of the cases that a rule accepts.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<Drawn<T1, T2, T3>> Where(Func<T1, T2, T3, bool> predicate) =>
            gen.Where(drawn => predicate(drawn.First, drawn.Second, drawn.Third));
    }

    /// <summary>Spreads the 2 values of a drawn record.</summary>
    /// <typeparam name="T1">The type of the first value.</typeparam>
    /// <typeparam name="T2">The type of the second value.</typeparam>
    /// <param name="gen">The generator of the records.</param>
    extension<T1, T2>(Gen<Drawn<T1, T2>> gen)
    {
        /// <summary>Checks that a rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Func<T1, T2, bool> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2>, string>? print = null) =>
            gen.Sample(drawn => predicate(drawn.First, drawn.Second), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal void Sample(
            Action<T1, T2> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2>, string>? print = null) =>
            gen.Sample(drawn => assert(drawn.First, drawn.Second), writeLine, seed, iter, time, threads, print);

        /// <summary>Checks that an asynchronous rule holds for every case drawn.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, Task<bool>> predicate,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2>, string>? print = null) =>
            gen.SampleAsync(drawn => predicate(drawn.First, drawn.Second), writeLine, seed, iter, time, threads, print);

        /// <summary>Runs an asynchronous assertion for every case drawn.</summary>
        /// <param name="assert">The assertion, which is given the values of one case and throws when it fails.</param>
        /// <param name="writeLine">Where CsCheck writes its progress, or null.</param>
        /// <param name="seed">The seed of the first case, or null for a new one.</param>
        /// <param name="iter">The number of cases, or -1 for the default.</param>
        /// <param name="time">The seconds to run for, or -1 to run by count.</param>
        /// <param name="threads">The number of threads, or -1 for the default.</param>
        /// <param name="print">Writes a failing case as text, or null for the default text.</param>
        /// <returns>A task that ends when every case has been checked.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Task SampleAsync(
            Func<T1, T2, Task> assert,
            Action<string>? writeLine = null,
            string? seed = null,
            long iter = -1,
            int time = -1,
            int threads = -1,
            Func<Drawn<T1, T2>, string>? print = null) =>
            gen.SampleAsync(drawn => assert(drawn.First, drawn.Second), writeLine, seed, iter, time, threads, print);

        /// <summary>Makes a generator of what a selector makes of each case.</summary>
        /// <typeparam name="TResult">The type that the selector makes.</typeparam>
        /// <param name="selector">The selector, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<TResult> Select<TResult>(Func<T1, T2, TResult> selector) =>
            gen.Select(drawn => selector(drawn.First, drawn.Second));

        /// <summary>Makes a generator of the cases that a rule accepts.</summary>
        /// <param name="predicate">The rule, which is given the values of one case.</param>
        /// <returns>The generator.</returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        internal Gen<Drawn<T1, T2>> Where(Func<T1, T2, bool> predicate) =>
            gen.Where(drawn => predicate(drawn.First, drawn.Second));
    }
}
