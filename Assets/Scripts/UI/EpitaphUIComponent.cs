using System.Collections;
using UnityEngine;

namespace Epitaph.UI
{
    public class EpitaphUIComponent : MonoBehaviour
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
    }
}