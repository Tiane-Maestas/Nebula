using UnityEngine;

namespace Nebula
{
    [AddComponentMenu("Nebula/UI/Idle Hover Animation")]
    public class IdleHoverAnimation : MonoBehaviour
    {
        [Header("Idle Bobbing Settings")]
        [SerializeField] private float _bobAmplitude = 0.01f;
        [SerializeField] private float _bobFrequency = 2.0f;
        [SerializeField] private float _bobRotation = 2.0f;

        private RectTransform _rectTransform;
        private Vector2 _defaultAnchoredPosition;
        private Vector3 _defaultLocalPosition;
        private bool _isInitialized = false;

        private void Awake()
        {
            InitializeIfNeeded();
        }

        private void OnEnable()
        {
            InitializeIfNeeded();
            ResetPosition();
        }

        private void OnDisable()
        {
            ResetPosition();
        }

        private void InitializeIfNeeded()
        {
            if (_isInitialized) return;
            _isInitialized = true;

            _rectTransform = GetComponent<RectTransform>();
            if (_rectTransform != null)
                _defaultAnchoredPosition = _rectTransform.anchoredPosition;
            else
                _defaultLocalPosition = transform.localPosition;
        }

        public void ResetPosition()
        {
            if (!_isInitialized) return;

            if (_rectTransform != null)
                _rectTransform.anchoredPosition = _defaultAnchoredPosition;
            else
                transform.localPosition = _defaultLocalPosition;

            transform.localRotation = Quaternion.identity;
        }

        private void Update()
        {
            float yOffset = Mathf.Sin(Time.time * _bobFrequency) * _bobAmplitude;
            float zRot = Mathf.Sin(Time.time * _bobFrequency * 0.7f) * _bobRotation;

            if (_rectTransform != null)
                _rectTransform.anchoredPosition = _defaultAnchoredPosition + new Vector2(0f, yOffset);
            else
                transform.localPosition = _defaultLocalPosition + new Vector3(0f, yOffset, 0f);

            transform.localRotation = Quaternion.Euler(0f, 0f, zRot);
        }
    }
}
