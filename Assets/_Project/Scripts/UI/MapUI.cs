using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapUI : MonoBehaviour, IPointerDownHandler
{
    [SerializeField] private Image selectedImage;
    [SerializeField] private Image thumbnail;
    [SerializeField] private TMP_Text mapName;

    private MapSelectUI mapSelectUI;
    private MapSO map;

    public void Initialized(MapSelectUI mapSelectUI)
    {
        this.mapSelectUI = mapSelectUI;
    }

    public void UpdateMapUI(MapSO map)
    {
        this.map = map;
        selectedImage.enabled = false;
        thumbnail.sprite = map.thumbnail;
        mapName.text = map.mapName;
    }

    public void MapSelected(MapSO mapSelected)
    {
        if (map == null)
        {
            selectedImage.enabled = false;
            return;
        }

        selectedImage.enabled = string.Equals(map.MapId, mapSelected.MapId, StringComparison.Ordinal);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (mapSelectUI != null)
            mapSelectUI.MapSelected(map);
    }
}
