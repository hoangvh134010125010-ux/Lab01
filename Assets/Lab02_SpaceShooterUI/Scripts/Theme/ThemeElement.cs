using UnityEngine;
using UnityEngine.UI;

namespace Lab02
{
    [RequireComponent(typeof(Graphic))]
    public class ThemeElement : MonoBehaviour
    {
        [SerializeField] private ThemeRole _role = ThemeRole.Panel;
        [SerializeField] private bool _keepAlpha;

        private Graphic _graphic;

        private void Awake()
        {
            _graphic = GetComponent<Graphic>();
        }

        private void OnEnable()
        {
            if (ThemeManager.Instance == null) return;

            ThemeManager.Instance.onThemeChanged += OnThemeChangedEvent;
            ApplyTheme(ThemeManager.Instance.CurrentTheme);
        }

        private void OnDisable()
        {
            if (ThemeManager.Instance != null)
            {
                ThemeManager.Instance.onThemeChanged -= OnThemeChangedEvent;
            }
        }

        private void OnThemeChangedEvent(ThemeData theme)
        {
            ApplyTheme(theme);
        }

        private void ApplyTheme(ThemeData theme)
        {
            if (_graphic == null || theme == null) return;

            Color targetColor = _role switch
            {
                ThemeRole.Background => theme.BackgroundColor,
                ThemeRole.Panel => theme.PanelColor,
                ThemeRole.PrimaryButton => theme.PrimaryButtonColor,
                ThemeRole.Accent => theme.AccentColor,
                ThemeRole.TextPrimary => theme.TextPrimaryColor,
                ThemeRole.TextSecondary => theme.TextSecondaryColor,
                _ => theme.TextPrimaryColor
            };

            if (_keepAlpha)
            {
                targetColor.a = _graphic.color.a;
            }

            _graphic.color = targetColor;
        }
    }
}