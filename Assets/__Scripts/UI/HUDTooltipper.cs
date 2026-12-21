using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Epitaph.UI
{
    public class HUDTooltipper : UIComponent
    {
        [SerializeField]
        private GameObject prefabTooltip;

        private readonly Dictionary<Interactable, HUDTooltip> activeTooltips = new();
        private Sprite tooltipIcon;

        public List<HUDTooltip> TooltipList { get { return new List<HUDTooltip>(activeTooltips.Values); } }

        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
        {

        }

        // Tooltips
        public void DisplayTooltip(Interactable interactable)
        {
            if (interactable == null || !interactable.IsActive) return;

            HUDTooltip tooltip;
            if (activeTooltips.ContainsKey(interactable))
            {
                tooltip = activeTooltips[interactable];
            }
            else
            {
                tooltip = NewTooltip();
                activeTooltips.Add(interactable, tooltip);
            }

            tooltip.Display(interactable.TooltipLabel, tooltipIcon);
            tooltip.SetAnchor(interactable.transform, interactable.TooltipOffset);
        }

        public HUDTooltip NewTooltip()
        {
            GameObject tooltipElem = SummonNextChild(prefabTooltip);
            HUDTooltip tooltip = tooltipElem.GetComponent<HUDTooltip>();
            return tooltip;
        }

        public void RemoveTooltip(Interactable interactable)
        {
            if (activeTooltips.ContainsKey(interactable))
            {
                HUDTooltip tooltip = activeTooltips[interactable];
                tooltip.ResetAnchor();
                tooltip.Hide();
                activeTooltips.Remove(interactable);
            }
        }

        public void ShowAll()
        {
            foreach (var kvp in activeTooltips)
            {
                Interactable inter = kvp.Key;
                HUDTooltip tt = kvp.Value;
                tt.Display(inter.TooltipLabel, tooltipIcon);
            }
        }

        public void HideAll()
        {
            foreach(HUDTooltip tt in activeTooltips.Values)
            {
                tt.Hide();
            }
        }

        public void UpdateTooltipIcon(Sprite icon)
        {
            tooltipIcon = icon;
            foreach (HUDTooltip tt in activeTooltips.Values)
            {
                tt.SetImage(tooltipIcon);
            }
        }
    }
}