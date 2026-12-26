using System;
using System.Collections;
using Kott.Utilities.Progress;
using UnityEngine;
using UnityEngine.UIElements;

namespace Kott.Scopes.Demo
{
    /// <summary>
    ///     Fullscreen progress overlay, spawned under the Core scope's root so it survives every scene change.
    /// </summary>
    [Serializable]
    public sealed class LoadingScreen : Manager, ILoadingScreen
    {
        [SerializeField]
        [Tooltip("Keeps the screen up at least this long, so fast loads don't flicker.")]
        private float _minimumDuration = 0.4f;

        private VisualElement _root;
        private Label _title;
        private Label _info;
        private ProgressBar _bar;
        private ProgressSink _progress;
        private int _pending;
        private float _shownAt;

        /// <inheritdoc />
        public IProgress<ProgressReport> Progress => _progress;

        /// <inheritdoc />
        public override IEnumerator Initialize(IProgress<ProgressReport> progress)
        {
            _root = DemoUI.CreateDocument("Loading Screen", Scope.Root.transform, 100);
            VisualElement background = DemoUI.Fullscreen(_root, new Color(0.04f, 0.05f, 0.07f, 1f));
            VisualElement column = DemoUI.Column(background, 900f);
            _title = DemoUI.Label(column, string.Empty, 48);
            _bar = DemoUI.ProgressBar(column);
            _info = DemoUI.Label(column, string.Empty, 24);
            _info.style.color = new Color(1f, 1f, 1f, 0.6f);

            _progress = new ProgressSink(this);
            DemoUI.SetVisible(_root, false);
            yield break;
        }

        /// <inheritdoc />
        public void ShowUntilDone(string title, ScopeOperation operation)
        {
            if (operation == null)
            {
                throw new ArgumentNullException(nameof(operation));
            }

            if (_pending++ == 0)
            {
                _shownAt = Time.unscaledTime;
                _bar.value = 0f;
                _info.text = string.Empty;
            }

            _title.text = title;
            DemoUI.SetVisible(_root, true);
            operation.Completed += _ => Scope.StartCoroutine(HideAfterMinimumDuration());
        }

        private IEnumerator HideAfterMinimumDuration()
        {
            while (Time.unscaledTime - _shownAt < _minimumDuration)
            {
                yield return null;
            }

            if (--_pending == 0)
            {
                DemoUI.SetVisible(_root, false);
            }
        }

        private void Report(ProgressReport report)
        {
            _bar.value = report.Progress;
            if (!string.IsNullOrEmpty(report.Info))
            {
                _info.text = report.Info;
            }
        }

        // keeps IProgress off the manager's public surface
        private sealed class ProgressSink : IProgress<ProgressReport>
        {
            private readonly LoadingScreen _screen;

            public ProgressSink(LoadingScreen screen)
            {
                _screen = screen;
            }

            public void Report(ProgressReport value)
            {
                _screen.Report(value);
            }
        }
    }
}
