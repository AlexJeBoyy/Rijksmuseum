using System.Collections.Generic;
using UnityEngine;

public class ItemLocationManager : MonoBehaviour
{
    public static ItemLocationManager Instance;

    [System.Serializable]
    public class ItemLocation
    {
        public Item item; // The ScriptableObject
        public GameObject location; // The associated GameObject in the scene
    }

    public List<ItemLocation> itemLocations = new List<ItemLocation>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public GameObject GetLocation(Item item)
    {
        foreach (var mapping in itemLocations)
        {
            if (mapping.item == item)
                return mapping.location;
        }

        Debug.LogError($"No location found for item: {item.itemName}");
        return null;
    }
}
