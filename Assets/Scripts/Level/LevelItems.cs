using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class LevelItems : MonoBehaviour
{
    [SerializeField]
    private GameObject                              _itemPrefab;

    [Inject]
    private LevelConfiguration                      _levelConfiguration;
    [Inject]
    private LevelSpawnPoints                        _levelSpawnPoints;
    [Inject]
    private LevelTimer                              _levelTimer;

    private List<ItemView>                          _allItems               = new List<ItemView>();
    private List<ItemView>                          _activeItems            = new List<ItemView>();
    private Dictionary<ItemView, ItemDataModel>     _itemDataMap            = new Dictionary<ItemView, ItemDataModel>();
    private int                                     _nextItemIndex          = 0;

    public event Action                             AllItemsFoundEvent;
    public event Action<ItemDataModel>              OnItemClickedEvent;

    private void OnDestroy()
    {
        foreach (var item in _allItems)
        {
            item.ItemClickedEvent -= OnItemClicked;
        }
    }

    public void Activate()
    {
        SpawnItems();
        ActivateInitialItems();
    }

    public void SpawnItems()
    {
        foreach (ItemDataModel itemData in _levelConfiguration.Items)
        {
            if (itemData.IsActive)
            {
                Transform spawnPoint = _levelSpawnPoints.GetSpawnPoint(itemData.SpawnPointIndex);

                GameObject itemInstance = Instantiate(_itemPrefab, spawnPoint.position, spawnPoint.rotation, spawnPoint);

                ItemView itemView = itemInstance.GetComponent<ItemView>();

                itemView.SetSprite(itemData.Sprite);
                itemView.SetClickable(false);
                itemView.ItemClickedEvent += OnItemClicked;
                _allItems.Add(itemView);
                _itemDataMap[itemView] = itemData;
            }
        }
    }

    public void ActivateInitialItems()
    {
        int itemsToActivate = Mathf.Min(_levelConfiguration.SimultaneouslyActiveItems, _allItems.Count);

        for (int i = 0; i < itemsToActivate; i++)
        {
            if (_nextItemIndex < _allItems.Count)
            {
                ActivateNextItem();
            }
        }
    }

    private void ActivateNextItem()
    {
        if (_nextItemIndex < _allItems.Count)
        {
            ItemView itemToActivate = _allItems[_nextItemIndex];
            itemToActivate.SetClickable(true);
            _activeItems.Add(itemToActivate);
            _nextItemIndex++;
        }
    }

    private void OnItemClicked(ItemView clickedItem)
    {
        if (_itemDataMap.TryGetValue(clickedItem, out ItemDataModel itemData))
        {
            OnItemClickedEvent?.Invoke(itemData);

            _activeItems.Remove(clickedItem);

            if (_nextItemIndex < _allItems.Count)
            {
                ActivateNextItem();
            }
        }

        if (_nextItemIndex >= _allItems.Count && _activeItems.Count == 0)
        {
            _levelTimer.StopTimer();
            AllItemsFoundEvent?.Invoke();
        }
    }
}
