using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using TMPro;

namespace Nebula
{
public class PopupMenu : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    [SerializeField] private GameObject _popupPrefab;
    [SerializeField] private Vector2 _targetOffset = Vector2.zero;
    [SerializeField] private Vector2 _cursorOffset = new Vector2(10f, 10f);
    [SerializeField] private float _hoverDelay = 0.25f;
    [SerializeField] private string _defaultText = "";

    private static readonly Dictionary<GameObject, GameObject> _popupInstances = new Dictionary<GameObject, GameObject>();
    private static Canvas _parentCanvas;
    private static PopupMenu _activeInstance;

    private GameObject _popupInstance;
    private RectTransform _popupRectTransform;
    private TMP_Text _popupText;
    private Coroutine _hoverWaitCoroutine;
    private string _localPopupText;

    void Awake()
    {
        if (_popupPrefab == null)
        {
            Debug.LogError("Popup Prefab is not assigned in PopupMenu script on " + gameObject.name);
            enabled = false;
            return;
        }

        if (_parentCanvas == null)
        {
            _parentCanvas = GetComponentInParent<Canvas>();
            if (_parentCanvas == null)
            {
                Debug.LogError("No Canvas found in parent!");
                enabled = false;
                return;
            }
        }

        // Initialize one shared instance per prefab
        if (!_popupInstances.TryGetValue(_popupPrefab, out _popupInstance) || _popupInstance == null)
        {
            _popupInstance = Instantiate(_popupPrefab, _parentCanvas.transform);
            _popupInstance.transform.SetAsLastSibling();
            RectTransform rect = _popupInstance.GetComponent<RectTransform>();
            rect.anchorMin = new Vector2(0.5f, 0.5f);
            rect.anchorMax = new Vector2(0.5f, 0.5f);
            _popupInstance.SetActive(false);
            _popupInstances[_popupPrefab] = _popupInstance;
        }

        _popupRectTransform = _popupInstance.GetComponent<RectTransform>();
        _popupText = _popupInstance.GetComponentInChildren<TMP_Text>();
        _localPopupText = _defaultText;
    }

    private void LateUpdate()
    {
        // Hide and cancel popup if player is holding left click down
        if (Input.GetMouseButton(0))
        {
            if (_popupInstance != null && _popupInstance.activeSelf)
                _popupInstance.SetActive(false);
            StopHover();
            return;
        }

        // If the popup is active, ensure it stays upright regardless of the parent's rotation
        if (_popupInstance != null && _popupInstance.activeSelf)
            _popupInstance.transform.rotation = Quaternion.identity;
    }

    private void OnDisable()
    {
        if (_activeInstance == this)
        {
            StopHover();
            if (_popupInstance != null) _popupInstance.SetActive(false);
            _activeInstance = null;
        }
    }

    public void SetPopupText(string text) { _localPopupText = text; }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (Input.GetMouseButton(0)) return;
        if (_activeInstance != null && _activeInstance != this) return;

        // Ensure we are the topmost object (the one the raycast actually hit).
        // If something else is in front of us, don't claim the lock.
        GameObject hit = eventData.pointerCurrentRaycast.gameObject;
        if (hit != gameObject && (hit == null || !hit.transform.IsChildOf(transform))) return;

        _activeInstance = this;
        ResetHoverTimer(eventData.position);
    }

    public void OnPointerMove(PointerEventData eventData)
    {
        if (Input.GetMouseButton(0))
        {
            if (_popupInstance != null && _popupInstance.activeSelf)
                _popupInstance.SetActive(false);
            StopHover();
            return;
        }

        if (_activeInstance != this) return;
        if (_popupInstance.activeSelf) return;
        ResetHoverTimer(eventData.position);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (_activeInstance == this)
        {
            StopHover();
            _popupInstance.SetActive(false);
            _activeInstance = null;
        }
    }

    private void ResetHoverTimer(Vector2 mousePosition)
    {
        StopHover();
        _hoverWaitCoroutine = StartCoroutine(WaitToShow());
    }

    private void StopHover()
    {
        if (_hoverWaitCoroutine != null) { StopCoroutine(_hoverWaitCoroutine); _hoverWaitCoroutine = null; }
    }

    private IEnumerator WaitToShow()
    {
        yield return new WaitForSeconds(_hoverDelay);

        if (Input.GetMouseButton(0)) yield break;

        Vector2 currentMousePos = Input.mousePosition;

        _popupInstance.SetActive(true);
        Canvas.ForceUpdateCanvases(); // Ensure ContentSizeFitter has calculated size

        if (_popupText != null)
            _popupText.SetText(_localPopupText);

        Vector2 pivot = new Vector2(
            currentMousePos.x < (Screen.width / 2f) ? 0f : 1f,
            currentMousePos.y < (Screen.height / 2f) ? 0f : 1f
        );
        _popupRectTransform.pivot = pivot;

        Camera cam = _parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : _parentCanvas.worldCamera;
        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
            _parentCanvas.transform as RectTransform, 
            currentMousePos, 
            cam, 
            out Vector2 localPoint))
        {
            Vector2 dynamicOffset = new Vector2(
                pivot.x == 0 ? _cursorOffset.x : -_cursorOffset.x,
                pivot.y == 0 ? _cursorOffset.y : -_cursorOffset.y
            );

            _popupRectTransform.anchoredPosition = localPoint + dynamicOffset;            
        }
    }
}
}
