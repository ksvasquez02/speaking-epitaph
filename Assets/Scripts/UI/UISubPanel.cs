using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Epitaph.UI
{
    [RequireComponent(typeof(Selectable))]
    public class UISubPanel : MonoBehaviour
    {
        [SerializeField]
        private Selectable selectable;

        public GameObject Panel { get { return selectable.gameObject; } }

        // Use this for initialization
        void Awake()
        {
            selectable = GetComponent<Selectable>();
            Navigation nav = selectable.navigation;
            nav.mode = Navigation.Mode.None;
            selectable.navigation = nav;
        }

        // Update is called once per frame
        void Update()
        {

        }

        private void OnEnable()
        {
            FocusContent();
        }

        public void FocusContent()
        {
            if (transform.childCount <= 0) return;

            GameObject firstChild = transform.GetChild(0).gameObject;
            GameObject currentSelected = EventSystem.current.currentSelectedGameObject;
            
            if (firstChild.TryGetComponent(out Selectable firstElement))
            {
                EventSystem.current.SetSelectedGameObject(firstChild);
            }
        }
    }
}