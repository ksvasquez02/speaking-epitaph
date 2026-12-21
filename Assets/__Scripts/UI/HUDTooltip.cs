using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Epitaph.UI
{
    [RequireComponent(typeof(HUDPositioner))]
    public class HUDTooltip : MonoBehaviour
    {
        private HUDPositioner positioner;

        public string bindingPath;
        [SerializeField]
        private TextMeshProUGUI tooltipText;
        [SerializeField]
        private Image tooltipImage;

        [SerializeField]
        private Transform anchor;

        private void Awake()
        {
            positioner = GetComponent<HUDPositioner>();
        }

        public void Display(string label, Sprite icon = null)
        {
            tooltipText.text = label;
            if (icon != null) tooltipImage.sprite = icon;

            Show();
        }

        public void Show()
        {
            if (gameObject == null) return;
            if (tooltipText.text == "") Hide();
            else gameObject.SetActive(true);
        }

        public void Hide()
        {
            if (gameObject == null) return;
            gameObject.SetActive(false);
        }

        public void SetText(string text)
        {
            tooltipText.text = text;
        }

        public void SetImage(Sprite sprite)
        {
            tooltipImage.sprite = sprite;
        }

        public void SetAnchor(Transform transform, Vector2 offset)
        {
            positioner.reference = transform;
            positioner.offset = offset;
        }
        
        public void ResetAnchor()
        {
            positioner.reference = null;
            positioner.offset = Vector2.zero;
        }
    }
}
