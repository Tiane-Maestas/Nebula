using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace Nebula
{
    [AddComponentMenu("Nebula/UI/Nebula Button")]
    public class NebulaButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        [Header("Hover Scale Settings")]
        [SerializeField] private float _hoverScaleMultiplier = 1.15f;
        [SerializeField] private float _scaleSpeed = 10f;

        [Header("Click Cooldown Settings")]
        [SerializeField] private float _clickCooldown = 0.5f;

        [Header("Shake Settings")]
        [SerializeField] private float _shakeDuration = 0.25f;
        [SerializeField] private float _shakeAmplitude = 0.015f;
        [SerializeField] private float _shakeCycles = 3f;

        private Vector3 _originalScale;
        private Vector3 _targetScale;
        private bool _isHovered = false;

        private RectTransform _rectTransform;
        private Vector2 _defaultAnchoredPosition;
        private Vector3 _defaultLocalPosition;
        private bool _hasCachedPosition = false;

        private Button _button;
        private Coroutine _cooldownCoroutine;
        private Coroutine _shakeCoroutine;

        private Button ButtonComponent => _button != null ? _button : (_button = GetComponent<Button>());

        public Button.ButtonClickedEvent onClick => ButtonComponent.onClick;

        public bool Interactable
        {
            get => ButtonComponent != null && ButtonComponent.interactable;
            set
            {
                if (_cooldownCoroutine != null)
                {
                    StopCoroutine(_cooldownCoroutine);
                    _cooldownCoroutine = null;
                }

                if (!value)
                    _isHovered = false;

                if (ButtonComponent != null)
                    ButtonComponent.interactable = value;
            }
        }

        private void Awake()
        {
            if (ButtonComponent != null)
            {
                ButtonComponent.onClick.AddListener(TriggerCooldown);
            }

            _originalScale = transform.localScale;
            _targetScale = _originalScale;
            CacheDefaultPosition();
        }

        private void CacheDefaultPosition()
        {
            if (_hasCachedPosition) return;
            _hasCachedPosition = true;

            _rectTransform = GetComponent<RectTransform>();
            if (_rectTransform != null)
                _defaultAnchoredPosition = _rectTransform.anchoredPosition;
            else
                _defaultLocalPosition = transform.localPosition;
        }

        private void RestoreDefaultPosition()
        {
            if (!_hasCachedPosition) return;

            if (_rectTransform != null)
                _rectTransform.anchoredPosition = _defaultAnchoredPosition;
            else
                transform.localPosition = _defaultLocalPosition;
        }

        private void OnEnable()
        {
            _isHovered = false;
            transform.localScale = _originalScale;
            _targetScale = _originalScale;
            RestoreDefaultPosition();
        }

        private void Update()
        {
            bool canHover = _isHovered && (ButtonComponent == null || ButtonComponent.interactable);
            _targetScale = canHover ? _originalScale * _hoverScaleMultiplier : _originalScale;
            transform.localScale = Vector3.Lerp(transform.localScale, _targetScale, Time.deltaTime * _scaleSpeed);
        }

        // EventSystem support (UI Canvas elements)
        public void OnPointerEnter(PointerEventData eventData) => _isHovered = true;
        public void OnPointerExit(PointerEventData eventData) => _isHovered = false;
        public void OnPointerClick(PointerEventData eventData)
        {
            if (ButtonComponent == null)
                TriggerCooldown();
        }

        // Collider support (World Space objects with Colliders)
        private void OnMouseEnter() => _isHovered = true;
        private void OnMouseExit() => _isHovered = false;
        private void OnMouseDown() => TriggerCooldown();

        public void TriggerCooldown()
        {
            if (!isActiveAndEnabled) return;

            if (ButtonComponent != null && ButtonComponent.interactable)
            {
                if (_cooldownCoroutine != null)
                    StopCoroutine(_cooldownCoroutine);
                _cooldownCoroutine = StartCoroutine(CooldownCoroutine());
            }
        }

        private IEnumerator CooldownCoroutine()
        {
            if (ButtonComponent != null)
                ButtonComponent.interactable = false;

            yield return new WaitForSeconds(_clickCooldown);

            if (ButtonComponent != null)
                ButtonComponent.interactable = true;

            _cooldownCoroutine = null;
        }

        public void TriggerShake()
        {
            TriggerShake(_shakeDuration, _shakeAmplitude, _shakeCycles);
        }

        public void TriggerShake(float duration, float amplitude, float cycles)
        {
            if (!isActiveAndEnabled) return;

            CacheDefaultPosition();
            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
                RestoreDefaultPosition();
            }

            _shakeCoroutine = StartCoroutine(ShakeCoroutine(duration, amplitude, cycles));
        }

        private IEnumerator ShakeCoroutine(float duration, float amplitude, float cycles)
        {
            float elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                float damping = 1f - progress;
                float xOffset = Mathf.Sin(progress * cycles * Mathf.PI * 2f) * amplitude * damping;

                if (_rectTransform != null)
                    _rectTransform.anchoredPosition = _defaultAnchoredPosition + new Vector2(xOffset, 0f);
                else
                    transform.localPosition = _defaultLocalPosition + new Vector3(xOffset, 0f, 0f);

                yield return null;
            }

            RestoreDefaultPosition();
            _shakeCoroutine = null;
        }

        private void OnDisable()
        {
            _isHovered = false;
            transform.localScale = _originalScale;
            if (_cooldownCoroutine != null)
            {
                StopCoroutine(_cooldownCoroutine);
                _cooldownCoroutine = null;
                if (ButtonComponent != null)
                    ButtonComponent.interactable = true;
            }
            if (_shakeCoroutine != null)
            {
                StopCoroutine(_shakeCoroutine);
                _shakeCoroutine = null;
            }
            RestoreDefaultPosition();
        }
    }
}
