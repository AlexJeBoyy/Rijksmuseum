using UnityEngine;

public class PaintingExit : MonoBehaviour
{
    private void OnMouseDown()
    {
        ZoomCam.DisableCam();
    }
}
