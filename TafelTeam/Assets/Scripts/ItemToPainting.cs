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
        if (ZoomCam.camOn && Item != null)
        {
            // Check if the item corresponds to the current painting ID
            if (Item.id == ZoomCam.currentPaintingId)
            {
                Debug.Log($"Clicked on inventory item: {Item.itemName}");
                FinishedPuzzle(Item);
                InventoryManager.Instance.ListItems();
            }
            else
            {
                Debug.LogWarning($"Item {Item.itemName} does not match the current painting ID.");
            }
        }
        else
        {
            Debug.LogWarning("ZoomCam is not active or the Item is not assigned.");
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
