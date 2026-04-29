using UnityEngine;


public class DoorScript : MonoBehaviour
{
    public bool isOpen = true;

    public int nextScene = 0;
    

    private void Update()
    {
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            TryTransition();
        }
    }

    private void TryTransition()
    {
        if (!isOpen)
            return;

        Debug.Log("TRANSITION TO NEXT SCENE");
    }
}
