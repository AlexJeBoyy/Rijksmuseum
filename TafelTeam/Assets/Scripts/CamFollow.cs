using UnityEngine;

public class CamFollow : MonoBehaviour
{
    [SerializeField] private Transform player; 
    [SerializeField] private Vector3 offset;   

    private void LateUpdate()
    {
        transform.position = new Vector3(player.position.x + offset.x, offset.y, offset.z);
    }
}
