using DG.Tweening;
using System;
using UnityEngine;

public class InteractableCylinderWithStateMachine : MonoBehaviour, IInteractable
{
    public void OnClickAction()
    {
        Debug.Log("Cylinder clicked!");
        transform.DOMoveY(20, 20);

    }

    private void OnDisable()
    {
    }
}
