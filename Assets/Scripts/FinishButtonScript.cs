using TMPro;
using UnityEngine;

public class FinishButtonScript : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private GameObject textGameObject;

    private bool isOver = false;

    public void Interact()
    {
        if (!isOver)
        {
            textGameObject.SetActive(true);
            textGameObject.GetComponent<TMP_Text>().text = "Game Over\n\nYou completed the puzzle rooms";

            isOver = true;
        }

    }
}
