using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName="TapOnly/Catalog")]
public class TapOnlyCatalog : ScriptableObject {
    public List<TapOnlyLevelDef> levels = new List<TapOnlyLevelDef>();
}