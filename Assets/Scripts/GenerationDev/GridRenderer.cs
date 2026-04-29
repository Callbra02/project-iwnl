using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.WSA;

public class GridRenderer : MonoBehaviour
{
    public InputActionReference inputAction;
    public InputActionReference clickAction;
    
    public int roomGridScalar = 5;
    public float roomPadding = 2.0f;
    public Vector2[,] gridPositions;
    public GridTile[,] gridTiles;
    public GameObject tilePrefab;
    public List<GameObject> tiles  = new List<GameObject>();
    
    
    void Start()
    {
        gridPositions =  new Vector2[roomGridScalar, roomGridScalar];
        gridTiles = new GridTile[roomGridScalar, roomGridScalar];
        
        for (int r = 0; r < roomGridScalar; r++)
        {
            for (int c = 0; c < roomGridScalar; c++)
            {
                gridPositions[r, c] = new Vector2((float)r * roomGridScalar * roomPadding, (float)c * -roomGridScalar * roomPadding);
            }
        }

        for (int r = 0; r < roomGridScalar; r++)
        {
            for (int c = 0; c < roomGridScalar; c++)
            {
                GameObject newTile = Instantiate(tilePrefab, gridPositions[c, r], Quaternion.identity);
                gridTiles[r, c] = newTile.GetComponent<GridTile>();
                gridTiles[r, c].gridPosition = gridPositions[r, c];
                gridTiles[r, c].rowColNum = new Vector2Int(r, c);
                gridTiles[r, c].isEmpty = true;
                
                tiles.Add(newTile);
            }
        }
    }

    void Update()
    {
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        foreach (GridTile tile in gridTiles)
        {
            if (tile.hasSpawned)
            {
                CheckTileNeighbors(tile);
                tile.hasSpawned = false;
            }
            
            if (IsWithinRangeOfTile(mousePosition, tile, tile.sprite.bounds.size.x * 0.5f))
            {
                if (clickAction.action.WasPressedThisFrame())
                    tile.Click();
            }
        }
        
        
        
        if (inputAction.action.WasPressedThisFrame())
        {
            CheckTileNeighbors(gridTiles[3, 3]);
        }
    }

    private bool IsWithinRangeOfTile(Vector3 mousePosition, GridTile tile, float range)
    {
        if (mousePosition.x > tile.gridPosition.x - range && mousePosition.x < tile.gridPosition.x + range)
        {
            if (mousePosition.y > tile.gridPosition.y - range && mousePosition.y < tile.gridPosition.y + range)
            {
                return true;
            }
        }

        return false;
    }

    private GridTile[] GetNeighborTiles(GridTile tile)
    {
        
        GridTile[] neighborArray = new GridTile[8];
        neighborArray[0] = GetTileAt(tile.rowColNum.x, tile.rowColNum.y);
        neighborArray[1] = GetTileAt(tile.rowColNum.x - 1, tile.rowColNum.y - 1);
        neighborArray[2] = GetTileAt(tile.rowColNum.x - 1, tile.rowColNum.y + 1);
        neighborArray[3] = GetTileAt(tile.rowColNum.x, tile.rowColNum.y - 1);
        neighborArray[4] = GetTileAt(tile.rowColNum.x, tile.rowColNum.y + 1);
        neighborArray[5] = GetTileAt(tile.rowColNum.x + 1, tile.rowColNum.y - 1);
        neighborArray[6] = GetTileAt(tile.rowColNum.x + 1, tile.rowColNum.y);
        neighborArray[7] = GetTileAt(tile.rowColNum.x + 1, tile.rowColNum.y + 1);
        
        return neighborArray;
    }
    
    private void CheckTileNeighbors(GridTile tile)
    {
        GridTile[] neighborArray = GetNeighborTiles(tile);

        int emptyNeighbors = 0;
        List<GridTile> neighborList = new List<GridTile>();
        
        foreach (GridTile neighbor in neighborArray)
        {
            if (!neighbor.isEmpty)
            {
                neighborList.Add(neighbor);
            }
        }

        if (neighborList.Count == 0)
        {
            WallTile(tile);
        }

        if (neighborList.Count > 1 && neighborList.Count < 5)
        {
            EmptyTile(tile);
        }

        if (neighborList.Count > 5)
        {
            WallTile(tile);
        }
    }


    private void EmptyTile(GridTile tile)
    {
        tile.isEmpty = true;
        tile.isWall = false;
    }
    
    private void WallTile(GridTile tile)
    {
        tile.Wall();
        tile.isEmpty = false;
        tile.isWall = true;
    }
    
    private GridTile GetTileAt(int x, int y)
    {
        x = Mathf.Clamp(x, 0, roomGridScalar);
        y = Mathf.Clamp(y, 0, roomGridScalar);
        
        return gridTiles[x, y];
    }
    
    
    
}
