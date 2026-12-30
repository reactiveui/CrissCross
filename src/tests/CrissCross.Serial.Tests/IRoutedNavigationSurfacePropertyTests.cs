// Copyright (c) ReactiveUI and Contributors. All rights reserved.
// ReactiveUI and Contributors licenses this file to you under the MIT license.
// See the LICENSE file in the project root for full license information.

using System.Runtime.CompilerServices;
using CsCheck;

namespace CrissCross.Tests;

/// <summary>Checks what the engine asks of <see cref="IRoutedNavigationSurface"/>, against a plain list of entries.</summary>
public sealed class IRoutedNavigationSurfacePropertyTests
{
    /// <summary>The longest sequence.</summary>
    private const int MaximumSteps = 25;

    /// <summary>How much more often the surface gives back what was recorded.</summary>
    private const int RecordedWeight = 4;

    /// <summary>The operations on the host.</summary>
    internal enum Step
    {
        /// <summary>Navigate forward.</summary>
        Forward = 0,

        /// <summary>Navigate back.</summary>
        Back = 1,

        /// <summary>Take the view off the screen.</summary>
        Empty = 2,

        /// <summary>Refresh the engine.</summary>
        Refresh = 3,

        /// <summary>Clear the history.</summary>
        Clear = 4,
    }

    /// <summary>How the surface answers a question about a back target.</summary>
    internal enum Answer
    {
        /// <summary>Give back what the engine recorded.</summary>
        Recorded = 0,

        /// <summary>Give something else.</summary>
        Other = 1,

        /// <summary>Give nothing.</summary>
        Refuse = 2,
    }

    /// <summary>Checks what is shown, the back state and the back questions after every operation.</summary>
    /// <returns>A task representing the asynchronous test.</returns>
    [Test]
    public async Task AnySequence_AsksTheSurfaceForWhatTheHistoryNeeds()
    {
        var steps = Gen.Select(
                Gen.OneOf(Gen.OneOf(Step.Forward, Step.Forward, Step.Back), Gen.Enum<Step>()),
                Weighted.Choose(Weighted.Of(RecordedWeight, Gen.Const(Answer.Recorded)), Weighted.Of(1, Gen.Enum<Answer>())),
                Weighted.Choose(Weighted.Of(RecordedWeight, Gen.Const(Answer.Recorded)), Weighted.Of(1, Gen.Enum<Answer>())),
                static (step, viewModelAnswer, viewAnswer) => new SurfaceStep(step, viewModelAnswer, viewAnswer))
            .Array[1, MaximumSteps];

        var checkedInputs = PropertyCheck.Holds(steps, static operations =>
        {
            using var host = EngineHost.Create();
            var surface = new RecordingSurface();
            using var engine = new RoutedNavigationEngine(host, surface) { MaximumHistoryDepth = 0 };
            engine.Setup(observeOnMainThread: false);
            var model = new Model(engine, surface);
            foreach (var (step, viewModelAnswer, viewAnswer) in operations)
            {
                model.Apply(step, viewModelAnswer, viewAnswer);
                if (!model.Agrees())
                {
                    return false;
                }
            }

            return true;
        });

        await Assert.That(checkedInputs).IsGreaterThan(0);
    }

    /// <summary>Drives the engine and records what a plain list says the surface should be asked.</summary>
    /// <param name="engine">The engine under test.</param>
    /// <param name="surface">The surface of the engine.</param>
    private sealed class Model(RoutedNavigationEngine engine, RecordingSurface surface)
    {
        /// <summary>Where the previous entry is, counted from the newest.</summary>
        private const int PreviousFromEnd = 2;

        /// <summary>The expected history.</summary>
        private readonly List<HistoryEntry> _history = [];

        /// <summary>The views expected on screen, in order.</summary>
        private readonly List<ShownView> _shown = [];

        /// <summary>The expected back states.</summary>
        private readonly List<bool> _backStates = [];

        /// <summary>The expected questions about view models.</summary>
        private readonly List<ViewModelQuestion> _viewModelQuestions = [];

        /// <summary>The expected questions about views.</summary>
        private readonly List<ViewQuestion> _viewQuestions = [];

        /// <summary>The expected view on screen.</summary>
        private RecordingView? _current;

        /// <summary>Whether a back request ever returned something other than the view model it arrived at.</summary>
        private bool _returnedWrong;

        /// <summary>Whether the surface holds a view.</summary>
        private bool _hasContent;

        /// <summary>Applies one operation.</summary>
        /// <param name="step">The operation.</param>
        /// <param name="viewModelAnswer">How the surface answers for the view model.</param>
        /// <param name="viewAnswer">How the surface answers for the view.</param>
        public void Apply(Step step, Answer viewModelAnswer, Answer viewAnswer)
        {
            switch (step)
            {
                case Step.Forward:
                {
                    HistoryEntry entry = new(new RecordingViewModel("next"), new RecordingView());
                    engine.Navigate(entry.ViewModel, entry.View, null, resetHistory: false);
                    _history.Add(entry);
                    Arrive(entry.View, NavigationType.New);
                    break;
                }

                case Step.Back:
                {
                    Back(viewModelAnswer, viewAnswer);
                    break;
                }

                case Step.Empty:
                {
                    surface.HasContent = false;
                    _hasContent = false;
                    break;
                }

                case Step.Refresh:
                {
                    engine.Refresh();
                    if (_current is not null && !_hasContent)
                    {
                        _shown.Add(new(_current, NavigationType.New));
                        _hasContent = true;
                    }

                    break;
                }

                default:
                {
                    engine.ClearHistory();
                    _history.Clear();
                    break;
                }
            }
        }

        /// <summary>Compares what the surface was asked with what the list expects.</summary>
        /// <returns>Whether they agree.</returns>
        public bool Agrees() =>
            !_returnedWrong
            && surface.Shown.SequenceEqual(_shown)
            && surface.BackStates.SequenceEqual(_backStates)
            && surface.ViewModelQuestions.SequenceEqual(_viewModelQuestions)
            && surface.ViewQuestions.SequenceEqual(_viewQuestions)
            && ReferenceEquals(engine.CurrentView, _current);

        /// <summary>Goes back on both sides.</summary>
        /// <param name="viewModelAnswer">How the surface answers for the view model.</param>
        /// <param name="viewAnswer">How the surface answers for the view.</param>
        private void Back(Answer viewModelAnswer, Answer viewAnswer)
        {
            surface.ViewModelAnswer = viewModelAnswer;
            surface.ViewAnswer = viewAnswer;
            var result = engine.NavigateBack(null);
            if (_history.Count < PreviousFromEnd)
            {
                _backStates.Add(false);
                return;
            }

            var previous = _history[^PreviousFromEnd];
            _viewModelQuestions.Add(new(typeof(RecordingViewModel), previous.ViewModel));
            if (viewModelAnswer == Answer.Refuse)
            {
                _backStates.Add(true);
                return;
            }

            var viewModel = viewModelAnswer == Answer.Other ? surface.OtherViewModel! : previous.ViewModel;
            _viewQuestions.Add(new(viewModel, previous.View));
            if (viewAnswer == Answer.Refuse)
            {
                _returnedWrong |= result is not null;
                _backStates.Add(true);
                return;
            }

            _returnedWrong |= !ReferenceEquals(result, viewModel);
            var view = viewAnswer == Answer.Other ? surface.OtherView! : previous.View;
            _history.RemoveAt(_history.Count - 1);
            _history[^1] = new(viewModel, view);
            Arrive(view, NavigationType.Back);
        }

        /// <summary>Records an arrival.</summary>
        /// <param name="view">The view that arrived.</param>
        /// <param name="type">The kind of navigation.</param>
        private void Arrive(RecordingView view, NavigationType type)
        {
            _current = view;
            _hasContent = true;
            _shown.Add(new(view, type));
            _backStates.Add(_history.Count > 1);
        }
    }

    /// <summary>A surface that records what it is asked.</summary>
    private sealed class RecordingSurface : IRoutedNavigationSurface
    {
        /// <inheritdoc/>
        public bool HasContent { get; set; }

        /// <summary>Gets the views shown, in order.</summary>
        public List<ShownView> Shown { get; } = [];

        /// <summary>Gets the back states received.</summary>
        public List<bool> BackStates { get; } = [];

        /// <summary>Gets the questions about view models.</summary>
        public List<ViewModelQuestion> ViewModelQuestions { get; } = [];

        /// <summary>Gets the questions about views.</summary>
        public List<ViewQuestion> ViewQuestions { get; } = [];

        /// <summary>Gets or sets how to answer for a view model.</summary>
        public Answer ViewModelAnswer { get; set; }

        /// <summary>Gets or sets how to answer for a view.</summary>
        public Answer ViewAnswer { get; set; }

        /// <summary>Gets the latest view model given in place of a recorded one.</summary>
        public RecordingViewModel? OtherViewModel { get; private set; }

        /// <summary>Gets the latest view given in place of a recorded one.</summary>
        public RecordingView? OtherView { get; private set; }

        /// <inheritdoc/>
        public void Show(IViewFor view, NavigationType navigationType)
        {
            HasContent = true;
            Shown.Add(new(view, navigationType));
        }

        /// <inheritdoc/>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public void UpdateBackState(bool hasPreviousEntry) => BackStates.Add(hasPreviousEntry);

        /// <inheritdoc/>
        public IRxObject? ResolveBackViewModel(Type? viewModelType, IRxObject? recorded)
        {
            ViewModelQuestions.Add(new(viewModelType, recorded));
            return ViewModelAnswer switch
            {
                Answer.Recorded => recorded,
                Answer.Other => OtherViewModel = new("other"),
                _ => null,
            };
        }

        /// <inheritdoc/>
        public IViewFor? ResolveBackView(IRxObject viewModel, IViewFor? recorded)
        {
            ViewQuestions.Add(new(viewModel, recorded));
            return ViewAnswer switch
            {
                Answer.Recorded => recorded,
                Answer.Other => OtherView = new(),
                _ => null,
            };
        }
    }
}
