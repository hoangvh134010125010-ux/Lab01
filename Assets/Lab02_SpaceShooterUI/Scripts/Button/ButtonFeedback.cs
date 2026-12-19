using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Lab02
{
    public class ButtonFeedback : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        [SerializeField] private float _pressedScale = 0.92f;
        [SerializeField] private float _animDuration = 0.1f;

        private Vector3 _baseScale;

        private void Awake()
        {
            _baseScale = transform.localScale;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            AnimateScale(_baseScale * _pressedScale);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            AnimateScale(_baseScale);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            AnimateScale(_baseScale);
        }

        private void AnimateScale(Vector3 targetScale)
        {
            transform.DOKill();
            transform.DOScale(targetScale, _animDuration)
                .SetEase(Ease.OutQuad)
                .SetUpdate(true);
        }

        private void OnDisable()
        {
            transform.DOKill();
            transform.localScale = _baseScale;
        }
    }
}