using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Epitaph.UI
{
    public abstract class UIMenuPaneled<T> : EpitaphMenu where T : Enum
    {
        protected T state;
        protected Dictionary<T, GameObject> panels = new();
        protected GameObject this[T id] { get { return panels[id]; } }

        public virtual void ShowPanel(T state)
        {
            this.state = state;
            foreach (var kvp in panels)
            {
                kvp.Value.SetActive(kvp.Key.Equals(state));
            }
        }

        public virtual void HidePanels()
        {
            if (!Enum.IsDefined(typeof(T), 0)) return;
            T stateNone = (T)Enum.ToObject(typeof(T), 0);
            ShowPanel(stateNone);
        }
    }
}