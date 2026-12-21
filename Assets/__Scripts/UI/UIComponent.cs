using System;
using System.Collections;
using UnityEngine;

namespace Epitaph.UI
{
    public class UIComponent : MonoBehaviour
    {
        protected GameObject SummonChild(int index, GameObject prefab, GameObject parent)
        {
            GameObject childGO;
            if (index < parent.transform.childCount)
            {
                childGO = parent.transform.GetChild(index).gameObject;
            }
            else
            {
                childGO = Instantiate(prefab, parent.transform);
            }
            return childGO;
        }

        protected GameObject SummonChild(int index, GameObject prefab)
        {
            return SummonChild(index, prefab, gameObject);
        }

        protected GameObject SummonNextChild(GameObject prefab, GameObject parent = null)
        {
            GameObject childGO;
            for (int i = 0; i < parent.transform.childCount; i++)
            {
                childGO = parent.transform.GetChild(i).gameObject;
                if (!childGO.activeSelf) return childGO;
            }
            return SummonChild(parent.transform.childCount, prefab, parent);
        }

        protected GameObject SummonNextChild(GameObject prefab)
        {
            return SummonNextChild(prefab, gameObject);
        }
    }
}