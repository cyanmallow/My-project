using DG.Tweening;
using UnityEngine;

public class Cube : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // subscribe to the OnClickCubeFloat event of the InteractableCube class
        InteractableCube.OnClickCubeFloat += OnClickAction;
    }

    private void OnClickAction()
    {
        // move the cube up by 20 units over 10 seconds
        transform.DOMoveY(20, 10);
    }
}
