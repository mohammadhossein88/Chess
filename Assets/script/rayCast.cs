

using System;
using UnityEngine;
public class rayCast:MonoBehaviour
{
    private Ray _ray;
    public Camera camera;
    private int _piecesLayerMask;

    private void Start()
    {
       
    }

    private void Update()
    {
        if (Input.GetMouseButton(0))
        {
            _ray = camera.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(_ray ,out  var hit,100f,_piecesLayerMask))
            {
               

            }
        }
        
    }
}