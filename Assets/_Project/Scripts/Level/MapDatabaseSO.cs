using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapDatabaseSO", menuName = "Scriptable Objects/MapDatabaseSO")]
public class MapDatabaseSO : ScriptableObject
{
    public List<MapSO> maps;
}
