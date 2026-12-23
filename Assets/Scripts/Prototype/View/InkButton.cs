using UnityEngine;

namespace Roguelite.Prototype
{
    public sealed class InkButton : UnityEngine.UI.Button
    {
        private float _targetScale = 1f;

        protected override void DoStateTransition(SelectionState state, bool instant)
        {
            base.DoStateTransition(state, instant);
            _targetScale = state switch
            {
                SelectionState.Highlighted or SelectionState.Selected => 1.045f,
                SelectionState.Pressed => 0.97f,
                _ => 1f
            };
            if (instant) transform.localScale = Vector3.one * _targetScale;
        }

        private void Update()
        {
            float scale = transform.localScale.x;
            if (scale == _targetScale) return;
            transform.localScale = Vector3.one * Mathf.MoveTowards(scale, _targetScale, Time.unscaledDeltaTime * 0.5f);
        }
    }
}
