using UnityEngine;

public class PickupItem : MonoBehaviour, IInteractable
{
    public void Interact()
    {
        GameManager.Instance.AddCollectedItem();
        Destroy(gameObject);
    }
}