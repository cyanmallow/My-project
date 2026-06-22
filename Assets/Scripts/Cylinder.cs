using DG.Tweening;
using UnityEngine;

public class Cylinder : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // subscribe to the OnClickCylinderFloat event of the InteractableCylinder class
        InteractableCylinder.OnClickCylinderFloat += OnClickAction;
    }

    private void OnClickAction()
    {
        // move the cylinder up by 20 units over 20 seconds
        transform.DOMoveY(20, 20);
    }
}
