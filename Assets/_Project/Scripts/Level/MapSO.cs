using UnityEngine;

[CreateAssetMenu(fileName = "MapSO", menuName = "Scriptable Objects/MapSO")]
public class MapSO : ScriptableObject
{
    [SerializeField] private string mapId;
    public string mapName;
    public Sprite thumbnail;
    public GameObject map;
    public bool canLoadMap;

    public string MapId => mapId;
}
