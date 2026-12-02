using DG.Tweening;
using UnityEngine;

public class DOTweenEffects : MonoBehaviour
{
    private Renderer[] _renderers;
    private Material[] _materials;
    private Color[] _defaultColors;
    private Tween _colorTween;
    private Tween _scaleTween;
    private Transform _meshTransform;

    private void Awake()
    {
        _renderers = GetComponentsInChildren<Renderer>();

        if (_renderers.Length > 0)
        {
            _meshTransform = _renderers[0].transform;

            System.Collections.Generic.List<Material> mats = new System.Collections.Generic.List<Material>();
            foreach (var r in _renderers)
            {
                mats.AddRange(r.materials);
            }
            _materials = mats.ToArray();

            _defaultColors = new Color[_materials.Length];
            for (int i = 0; i < _materials.Length; i++)
            {
                _defaultColors[i] = _materials[i].color;
            }
        }
    }

    public void StartColorPulse(Color targetColor, float duration = 0.5f)
    {
        if (_materials == null || _materials.Length == 0) return;

        _colorTween?.Kill();

        _colorTween = DOTween.To(() => 0f, x =>
        {
            for (int i = 0; i < _materials.Length; i++)
            {
                _materials[i].color = Color.Lerp(_defaultColors[i], targetColor, x);
            }
        }, 1f, duration).SetLoops(-1, LoopType.Yoyo);
    }

    public void StartScalePulse(float targetScale, float duration)
    {
        _scaleTween?.Kill();

        _scaleTween = _meshTransform.DOScale(targetScale, duration).SetLoops(2, LoopType.Yoyo);
    }

    public void StopAllEffects()
    {
        _colorTween?.Kill();
        _scaleTween?.Kill();

        if (_materials != null && _defaultColors != null)
        {
            for (int i = 0; i < _materials.Length; i++)
            {
                _materials[i].color = _defaultColors[i];
            }
        }
        if (_meshTransform != null)
            _meshTransform.localScale = Vector3.one;
    }
}