using JetBrains.Annotations;
using System.Collections.Generic;
using System.IO;
using Unity.VisualScripting;
using UnityEngine;

public class ItemToPainting : MonoBehaviour
{
    public Item Item;
    public PaintingControl Controller;
    public GameObject itemID;
    

    private void OnMouseDown()
    {
        if (Item == null)
        {
            Debug.LogError("Item is not assigned in ItemToPainting");
            return;
        }
        //if item id of painting is the same as id on painting you place the painting on it 
        if (Item.id == 0)
        {
            FinishedPuzzle(Item);
            InventoryManager.Instance.ListItems();
        }
         
    }

    public void FinishedPuzzle(Item item)
    {
        GameObject paintingPos = ItemLocationManager.Instance.GetLocation(item);
        if (paintingPos == null)
        {
            Debug.LogError($"The location for item {item.itemName} is not assigned");
            return;
        }

        paintingPos.SetActive(true);
        InventoryManager.Instance.Remove(item);
    }
}
