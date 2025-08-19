using System.Collections.Generic;

using UnityEngine;

namespace Origine
{
    public class MobileActivator : MonoBehaviour
    {
        [SerializeField] private List<GameObject> refers = new();
        [SerializeField] bool reverse;

        public void Awake()
        {
            refers.ForEach(r => r.SetActive(reverse ? !Application.isMobilePlatform : Application.isMobilePlatform));
        }
    }
}
