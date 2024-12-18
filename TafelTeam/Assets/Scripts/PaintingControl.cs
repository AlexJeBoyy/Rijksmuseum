using UnityEngine;

public class PaintingControl : MonoBehaviour
{
    public static Vector3 paintingPos;

    private void OnMouseDown()
    {
        paintingPos = gameObject.transform.position;
        ZoomCam.EnableCam();
    }
}
