using UnityEngine;

public class BoardSquares : MonoBehaviour
{
    public Horizontal horizontal;

    public Vertical vertical;

    public bool isWhite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AcitveSqure(bool isAcitve)
    {
        transform.GetChild(0).gameObject.SetActive(isAcitve);
    }
}
