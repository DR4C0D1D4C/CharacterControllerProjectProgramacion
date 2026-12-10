using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class DoorScript : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject[] buttons;

    private Animator anim;
    private int totalButtons;

    private void Start()
    {
        anim = GetComponent<Animator>();
        totalButtons = buttons.Length;
    }

    public void ButtonPressed()
    {
        int buttonsPressed = 0;
        for (int i = 0; i < totalButtons; i++)
        {
            if (buttons[i].GetComponent<ButtonScript>().IsPressed())
                buttonsPressed++;
        }

        if (buttonsPressed == totalButtons)
            OpenDoor();
    }

    private void OpenDoor()
    {
        anim.Play("Open");
    }
}
