using UnityEngine;

public class GridTile : MonoBehaviour
{
    public Vector2 gridPosition;
    public Sprite sprite;
    private SpriteRenderer _sr;

    public Vector2Int rowColNum;
    public bool isEmpty = false;
    public bool isWall = false;
    public bool hasSpawned = false;
    public Color emptyColor = Color.black;

    private void Start()
    {
        _sr = GetComponent<SpriteRenderer>();

        _sr.color = emptyColor;
        sprite = _sr.sprite;
    }

    private void Update()
    {

    }

    private void SetSpriteColor(Color color)
    {
        _sr.color = color;
    }

    public void Spawn()
    {
        hasSpawned = true;
        _sr.color = Color.yellow;
    }

    public void Wall()
    {
        _sr.color = Color.red;
    }

    public void Click()
    {
        Spawn();
    }
    
}
