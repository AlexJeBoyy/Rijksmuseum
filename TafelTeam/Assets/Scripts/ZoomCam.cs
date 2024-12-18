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
    private void Update()
    {

    }
    public static void EnableCam()
    {
        Vector3 camPos = PaintingControl.paintingPos;
        camPos = new Vector3(camPos.x,camPos.y,-0.55f);
        Debug.Log(camPos);
        zoomCam.transform.position = camPos;
        zoomCam.enabled = true;
        camOn = true;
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
