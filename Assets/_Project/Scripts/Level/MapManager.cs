using UnityEngine;

public class MapManager : MonoBehaviour
{
    [SerializeField] private MapDatabaseSO mapDatabase;

    private MapSO currentMap;
    private GameObject mapLoaded;

    public MapDatabaseSO MapDatabase => mapDatabase;

    private void OnEnable()
    {
        UIEvents.OnMapSelected += HandleMapSelected;
        UIEvents.OnRetryBtnClicked += HandleRetryButtonClicked;
    }

    private void OnDisable()
    {
        UIEvents.OnMapSelected -= HandleMapSelected;
        UIEvents.OnRetryBtnClicked -= HandleRetryButtonClicked;
    }

    private void HandleMapSelected(MapSO mapSelected)
    {
        currentMap = mapSelected;
        mapLoaded = Instantiate(currentMap.map);
        UIEvents.RaiseNewGameButtonClicked();
    }

    private void HandleRetryButtonClicked()
    {
        if (mapLoaded != null)
            Destroy(mapLoaded);

        mapLoaded = Instantiate(currentMap.map);
        UIEvents.RaiseNewGameButtonClicked();
    }
}
