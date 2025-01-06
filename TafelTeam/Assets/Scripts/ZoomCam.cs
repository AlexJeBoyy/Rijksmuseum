using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class ZoomCam : MonoBehaviour
{
    public static bool camOn = false;
    public static Camera zoomCam;
    private void Start()
    {
        zoomCam = GetComponent<Camera>();
        zoomCam.enabled = false;
        camOn = false;
    }
    
    public static void EnableCam()
    {
        Vector3 camPos = PaintingControl.paintingPos;
        camPos = new Vector3(camPos.x,camPos.y,-0.55f);
        zoomCam.transform.position = camPos;
        zoomCam.enabled = true;
        camOn = true;
    }
    public static void DisableCam()
    {
        zoomCam.enabled = false;
        camOn = false;
    }
    public void EscapeClicked(InputAction.CallbackContext ctx)
    {
        //when start input
        //if (ctx.started) { }
        //when pressed in
        if (ctx.performed)
        {
            zoomCam.enabled = false;
            camOn = false;
        }
        //When button released
        //if (ctx.canceled) { }
    }
}
