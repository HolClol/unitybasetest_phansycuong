using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

public class Interactable_Button : Interactable
{
    [SerializeField] private List<GameObject> moveParts = new  List<GameObject>();
    [SerializeField] private Vector3 offsetPoint = new Vector3(0f, 0f, 0f);
    
    public override void Interact()
    {
        ToggleOverlay(false);
        locked = true;
        foreach (GameObject movePart in moveParts)
        {
            movePart.transform.DOMove(movePart.transform.position + offsetPoint, 1.5f).SetEase(Ease.OutQuad);
        }
        
    }
}
