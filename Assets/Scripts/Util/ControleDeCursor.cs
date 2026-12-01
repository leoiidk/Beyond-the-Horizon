using UnityEngine;

public class ControleDeCursor : MonoBehaviour
{

    void Start()
    {
        EsconderCursor();
    }
    public void EsconderCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    } 

    public void MostrarCursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    } 
}
