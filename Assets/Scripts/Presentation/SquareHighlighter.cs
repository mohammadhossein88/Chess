using UnityEngine;

namespace Chess.Presentation
{
    /// <summary>
    /// Optional fancy highlight with animation, replaces simple SetActive(true) in original BoardSquares.
    /// </summary>
    public class SquareHighlighter : MonoBehaviour
    {
        [SerializeField] private GameObject highlight;
        [SerializeField] private Color moveColor = Color.green;
        [SerializeField] private Color captureColor = Color.red;
        [SerializeField] private float pulseSpeed = 2f;

        private Renderer _highlightRenderer;
        private Material _mat;

        private void Awake()
        {
            if (highlight != null)
                _highlightRenderer = highlight.GetComponentInChildren<Renderer>();
            if (_highlightRenderer != null)
                _mat = _highlightRenderer.material;
        }

        public void Show(bool isCapture = false)
        {
            if (highlight != null) highlight.SetActive(true);
            if (_mat != null)
                _mat.color = isCapture ? captureColor : moveColor;
        }

        public void Hide()
        {
            if (highlight != null) highlight.SetActive(false);
        }

        private void Update()
        {
            if (highlight != null && highlight.activeSelf && _mat != null)
            {
                float scale = 1f + Mathf.Sin(Time.time * pulseSpeed) * 0.1f;
                highlight.transform.localScale = Vector3.one * scale;
            }
        }
    }
}
