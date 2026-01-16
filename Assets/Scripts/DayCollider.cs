using UnityEngine;

public class DayCollider : MonoBehaviour
{
    [SerializeField] private GameController gameController;

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<FirstPersonMovement>(out FirstPersonMovement firstPersonMovement))
        {
            gameController.Day();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<FirstPersonMovement>(out FirstPersonMovement firstPersonMovement))
        {
            gameController.Night();
        }
    }
}