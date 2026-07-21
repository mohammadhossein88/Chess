using UnityEngine;

public class PieceSelectionView : MonoBehaviour
{
    private const int WhiteLayerMask = 6;
    private const int BlackLayerMask = 7;
    public Ray RayCast;
    public Camera Camera;
    public LayerMask layerMask;
    public BoardMannger BoardMannger;
    private bool _isPlayerSelectAPices=false;
    public bool isWhiteTurn=true;
    private Transform _playerSelectedPieceNewPosition;
    private GameObject _piece;
    void Start()
    {
        
    }

    // Update is called once per frame
    //
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            var mask = isWhiteTurn ? WhiteLayerMask : BlackLayerMask;
            var a = Input.mousePosition;
            Physics.Raycast(Camera.ScreenPointToRay(a), out RaycastHit hit);
            if (_isPlayerSelectAPices)
            {
                if (hit.collider.gameObject.layer == 3)
                {
                    
                }
                else if (hit.collider.gameObject.layer==mask)
                {
                    Debug.Log(hit.collider.gameObject.name);
                    var piece = hit.collider.gameObject;
                    _isPlayerSelectAPices = true;
                    BoardMannger.PlayerClickOnPiece(piece);
                }
            }
            else  if (hit.collider.gameObject.layer == mask)
            {
                Debug.Log(hit.collider.gameObject.name);
                var piece = hit.collider.gameObject;
                _isPlayerSelectAPices = true;
                BoardMannger.PlayerClickOnPiece(piece);
            }

        }  
        if (Input.GetMouseButtonDown(0)&&_isPlayerSelectAPices)
        {
            var a = Input.mousePosition;
            Physics.Raycast(Camera.ScreenPointToRay(a), out RaycastHit hit, 100, 3);
            var piece=hit.transform.gameObject;
            _playerSelectedPieceNewPosition = piece.gameObject.transform;
            _isPlayerSelectAPices = false;
           // -> cell -> component Board Squre -> Move check -> ture -> postion pice ==  cell 

        }
        
    }
    public GameObject GetSelectedPiece() => _piece;
    public Transform GetPlayerSelectedPieceNewPosition()=>_playerSelectedPieceNewPosition;
}
