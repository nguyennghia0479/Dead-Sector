using UnityEngine;
using UnityEngine.UI;

public class MapSelectUI : MonoBehaviour
{
    [SerializeField] private Button newGameBtn;

    private UIManager uiManager;
    private MapManager mapManager;
    private MapDatabaseSO mapDatabase;
    private MapUI[] mapsUI;
    private MapSO mapSelected;

    private void Awake()
    {
        uiManager = GetComponentInParent<UIManager>();
        newGameBtn.interactable = false;
    }

    private void OnEnable()
    {
        newGameBtn.onClick.AddListener(OnNewGameButtonClicked);
    }

    private void OnDisable()
    {
        newGameBtn.onClick.RemoveListener(OnNewGameButtonClicked);
    }

    private void Start()
    {
        mapManager = FindAnyObjectByType<MapManager>();
        mapDatabase = mapManager.MapDatabase;

        mapsUI = GetComponentsInChildren<MapUI>();
        foreach (var map in mapsUI)
        {
            map.Initialized(this);
            map.gameObject.SetActive(false);
        }
    }

    public void EnableMapSelectUI()
    {
        UpdateMapSelectUI();
    }

    private void UpdateMapSelectUI()
    {
        foreach (var map in mapsUI)
            map.gameObject.SetActive(false);

        for (int i = 0; i < mapsUI.Length; i++)
        {
            if (i < mapDatabase.maps.Count)
            {
                mapsUI[i].UpdateMapUI(mapDatabase.maps[i]);
                mapsUI[i].gameObject.SetActive(true);
            }
        }
    }

    public void MapSelected(MapSO mapSelected)
    {
        this.mapSelected = mapSelected;
        newGameBtn.interactable = mapSelected.canLoadMap;
        foreach (var map in mapsUI)
            map.MapSelected(mapSelected);
    }

    private void OnNewGameButtonClicked()
    {
        if (mapSelected != null)
            uiManager.DoLoading(() => UIEvents.RaiseMapSelected(mapSelected));
    }
}
