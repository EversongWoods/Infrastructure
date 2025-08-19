using System.Collections.Generic;

using UnityEngine;

[CreateAssetMenu(menuName = "Configs/AssemblyCollectionSettings")]
public class AssemblyCollectionConfig : ScriptableObject
{
    public List<string> AssemblyNames = new List<string>();
}