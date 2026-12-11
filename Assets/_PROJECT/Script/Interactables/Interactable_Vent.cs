using UnityEngine;
using DG.Tweening;

public class Interactable_Vent : Interactable
{
    [SerializeField] private GameObject movePart;
    [SerializeField] private Vector3 offsetPoint = new Vector3(0f, 0f, 0f);
    [SerializeField] private BoxCollider boxCollider;
    
    public override void Interact()
    {
        ToggleOverlay(false);
        locked = true;
        boxCollider.isTrigger = true;
        movePart.transform.DOMove(movePart.transform.position + offsetPoint, 1.5f).SetEase(Ease.OutQuad);
    }
}
