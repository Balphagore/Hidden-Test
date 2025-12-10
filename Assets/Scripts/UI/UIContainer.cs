using UnityEngine;
using Zenject;
using System.Collections.Generic;

public class UIContainer : BaseUIView
{
    [SerializeField]
    private GameObject                          _itemPrefab;

    [Inject]
    private LevelConfiguration                  _levelConfiguration;
    [Inject]
    private LevelItems                          _levelItems;

    private List<ItemDataModel>                 _activeItemsList        = new List<ItemDataModel>();
    private Dictionary<ItemDataModel, UIItem>   _uiItemsMap             = new Dictionary<ItemDataModel, UIItem>();
    private Queue<ItemDataModel>                _upcomingItems          = new Queue<ItemDataModel>();

    private void Start()
    {
        InitializeActiveItemsList();
        InitializeUIItems();
        _levelItems.OnItemClickedEvent += OnItemClicked;
    }

    private void OnDestroy()
    {
        if (_levelItems != null)
        {
            _levelItems.OnItemClickedEvent -= OnItemClicked;
        }
    }

    private void InitializeActiveItemsList()
    {
        foreach (var item in _levelConfiguration.Items)
        {
            if (item.IsActive)
            {
                _activeItemsList.Add(item);
            }
        }
    }

    private void InitializeUIItems()
    {
        foreach (var item in _activeItemsList)
        {
            _upcomingItems.Enqueue(item);
        }

        int itemsToDisplay = Mathf.Min(_levelConfiguration.SimultaneouslyActiveItems, _activeItemsList.Count);
        for (int i = 0; i < itemsToDisplay; i++)
        {
            if (_upcomingItems.Count > 0)
            {
                ItemDataModel itemData = _upcomingItems.Dequeue();
                CreateUIItem(itemData);
            }
        }
    }

    private void CreateUIItem(ItemDataModel itemData)
    {
        GameObject uiItemInstance = Instantiate(_itemPrefab, _content.transform);
        UIItem uiItem = uiItemInstance.GetComponent<UIItem>();

        if (_levelConfiguration.IsUsingIcons && itemData.Icon != null)
        {
            uiItem.SetSprite(itemData.Icon);
        }
        else
        {
            uiItem.SetText(itemData.Name);
        }

        _uiItemsMap[itemData] = uiItem;
        uiItemInstance.SetActive(true);
    }

    private void OnItemClicked(ItemDataModel clickedItemData)
    {
        if (_uiItemsMap.TryGetValue(clickedItemData, out UIItem uiItem))
        {
            Destroy(uiItem.gameObject);
            _uiItemsMap.Remove(clickedItemData);
        }

        if (_upcomingItems.Count > 0)
        {
            ItemDataModel nextItem = _upcomingItems.Dequeue();
            CreateUIItem(nextItem);
        }
    }
}
