using DG.Tweening;
using UnityEngine;

namespace Lab02
{
    [RequireComponent(typeof(CanvasGroup))]
    public class BasePopup : MonoBehaviour
    {
        [SerializeField] protected RectTransform _Panel;
        [SerializeField] protected float _AnimDuration = 0.25f;

        protected CanvasGroup _CanvasGroup;
        private bool _isClosing;

        protected virtual void Awake()
        {
            _CanvasGroup = GetComponent<CanvasGroup>();
            if (_Panel == null)
            {
                _Panel = transform as RectTransform;
            }
        }

        public virtual void OpenPopup()
        {
            _isClosing = false;
            gameObject.SetActive(true);

            if (_CanvasGroup == null) _CanvasGroup = GetComponent<CanvasGroup>();
            if (_Panel == null) _Panel = transform as RectTransform;

            _CanvasGroup.DOKill();
            _Panel.DOKill();

            _CanvasGroup.alpha = 0f;
            _CanvasGroup.interactable = true;
            _CanvasGroup.blocksRaycasts = true;
            _Panel.localScale = Vector3.one * 0.8f;

            _CanvasGroup.DOFade(1f, _AnimDuration).SetUpdate(true);
            _Panel.DOScale(Vector3.one, _AnimDuration)
                .SetEase(Ease.OutBack)
                .SetUpdate(true);
        }

        public virtual void ClosePopup()
        {
            if (_isClosing) return;
            _isClosing = true;

            if (_CanvasGroup == null) _CanvasGroup = GetComponent<CanvasGroup>();
            if (_Panel == null) _Panel = transform as RectTransform;

            _CanvasGroup.DOKill();
            _Panel.DOKill();

            _CanvasGroup.interactable = false;
            _CanvasGroup.blocksRaycasts = false;

            _CanvasGroup.DOFade(0f, _AnimDuration * 0.8f).SetUpdate(true);
            _Panel.DOScale(Vector3.one * 0.85f, _AnimDuration * 0.8f)
                .SetEase(Ease.InBack)
                .SetUpdate(true)
                .OnComplete(() =>
                {
                    _isClosing = false;
                    gameObject.SetActive(false);
                });
        }

        protected virtual void OnDestroy()
        {
            _CanvasGroup?.DOKill();
            _Panel?.DOKill();
        }
    }
}