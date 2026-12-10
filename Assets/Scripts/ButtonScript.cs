using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Material pressedMaterial;
    [SerializeField] private GameObject door;

    private bool isPressed = false;
    private DoorScript doorScript;

    private void Start()
    {
        doorScript = door.GetComponent<DoorScript>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Bala")
        {
            gameObject.GetComponent<Renderer>().material = pressedMaterial;
            isPressed = true;
            doorScript.ButtonPressed();
        }
    }

    public bool IsPressed()
    {
        return isPressed;
    }
}
