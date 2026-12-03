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

        private Vector3 _originalScale;
        private Vector3 _targetScale;
        private bool _isHovered = false;

        private Button _button;
        private Coroutine _cooldownCoroutine;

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
        }

        private void OnEnable()
        {
            _isHovered = false;
            transform.localScale = _originalScale;
            _targetScale = _originalScale;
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
        }
    }
}
