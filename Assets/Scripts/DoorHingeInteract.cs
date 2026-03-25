using UnityEngine;

public class DoorHingeInteract : MonoBehaviour, IInteractable
{
    public float openAngle = 90f;
    public float speed = 180f;

    bool isOpen;
    Quaternion closedRot;
    Quaternion openRot;

    void Start()
    {
        closedRot = transform.rotation;
        openRot = closedRot * Quaternion.Euler(0, openAngle, 0);
    }

    void Update()
    {
        var target = isOpen ? openRot : closedRot;
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, speed * Time.deltaTime);
    }

    public void Interact()
    {
        if (GameManager.Instance != null && !GameManager.Instance.HasAllItems())
        {
            Debug.Log("Дверь закрыта: собери все предметы!");
            return;
        }

        isOpen = !isOpen;
    }
}