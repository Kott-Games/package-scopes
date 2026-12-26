using System;
using UnityEngine;
using UnityEngine.UIElements;
using Random = UnityEngine.Random;

namespace Kott.Scopes.Demo
{
    /// <summary>Press as soon as the light turns green. Faster reactions score more.</summary>
    [Serializable]
    public sealed class ReactionGame : MiniGameBase
    {
        private static readonly Color _waitColor = new(0.85f, 0.25f, 0.25f);
        private static readonly Color _goColor = new(0.3f, 0.9f, 0.4f);

        [SerializeField]
        private Vector2 _waitRange = new(1.5f, 3.5f);

        [SerializeField]
        [Tooltip("Reaction time that scores 0.")]
        private float _slowestTime = 1f;

        private VisualElement _light;
        private bool _go;
        private float _timer;

        /// <inheritdoc />
        public override string DisplayName => "Reaction";

        /// <inheritdoc />
        protected override string Instructions => "press as soon as the light turns green.";

        /// <inheritdoc />
        protected override void BuildContent(VisualElement column)
        {
            _light = new VisualElement { style = { width = 220f, height = 220f, alignSelf = Align.Center } };
            column.Add(_light);
        }

        /// <inheritdoc />
        protected override void Begin()
        {
            Wait("Wait for green...");
        }

        /// <inheritdoc />
        protected override void Tick(float deltaTime)
        {
            if (_go)
            {
                _timer += deltaTime;
                return;
            }

            _timer -= deltaTime;
            if (_timer <= 0f)
            {
                _go = true;
                _timer = 0f;
                _light.style.backgroundColor = _goColor;
                Status.text = "NOW!";
            }
        }

        /// <inheritdoc />
        protected override void OnAction()
        {
            if (!_go)
            {
                Wait("Too early! Wait for green...");
                return;
            }

            int milliseconds = Mathf.RoundToInt(_timer * 1000f);
            int score = Mathf.RoundToInt(Mathf.Clamp01(1f - _timer / _slowestTime) * 1000f);
            Finish(score, score / 100, $"{milliseconds} ms");
        }

        private void Wait(string status)
        {
            _go = false;
            _timer = Random.Range(_waitRange.x, _waitRange.y);
            _light.style.backgroundColor = _waitColor;
            Status.text = status;
        }
    }
}
