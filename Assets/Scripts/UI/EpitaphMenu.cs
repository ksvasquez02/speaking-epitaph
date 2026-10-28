using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Epitaph.UI
{
    public abstract class EpitaphMenu : UIComponent
    {
        [SerializeField]
        protected UIManager manager;
        protected MenuState menuId;

        public UIManager Manager { get { return manager; } }
        public MenuState MenuId  { get { return menuId; } }

        protected virtual void Awake()
        {
            if (manager == null) manager = UIManager.current;
            Init();
        }

        public abstract void Init();

        public virtual void Open()
        {
            gameObject.SetActive(true);
            manager.ShowMenu(menuId, true);
        }

        public virtual void Close()
        {
            manager.HideMenu(menuId);
        }

        /// <summary>
        /// Called when the player performs an input to change the internal state of the menu.
        /// </summary>
        /// <returns>Whether the menu should perist</returns>
        public virtual bool Submit()
        {
            return true;
        }

        public abstract void HandleInput();
    }
}