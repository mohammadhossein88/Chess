using Chess.Core.Enums;
using Chess.Core.ValueObjects;
using UnityEngine;

namespace Chess.Presentation
{
    /// <summary>
    /// View component for piece visual feedback (selection outline, animation).
    /// SRP: Only visual, no game logic.
    /// Separated from Pieces.Base.Piece which is model + MonoBehaviour bridge.
    /// </summary>
    [RequireComponent(typeof(Renderer))]
    public class PieceView : MonoBehaviour
    {
        [Header("Visual Feedback")]
        [SerializeField] private Material normalMaterial;
        [SerializeField] private Material selectedMaterial;
        [SerializeField] private float moveSpeed = 10f;

        private Renderer _renderer;
        private Vector3 _targetPosition;
        private bool _isMoving;

        private void Awake()
        {
            _renderer = GetComponent<Renderer>();
            _targetPosition = transform.position;
        }

        public void SetSelected(bool selected)
        {
            if (_renderer == null) return;
            if (selectedMaterial != null && normalMaterial != null)
                _renderer.material = selected ? selectedMaterial : normalMaterial;
        }

        public void MoveTo(Vector3 worldPos)
        {
            _targetPosition = worldPos;
            _isMoving = true;
        }

        private void Update()
        {
            if (_isMoving)
            {
                transform.position = Vector3.Lerp(transform.position, _targetPosition, Time.deltaTime * moveSpeed);
                if (Vector3.Distance(transform.position, _targetPosition) < 0.01f)
                {
                    transform.position = _targetPosition;
                    _isMoving = false;
                }
            }
        }
    }
}
