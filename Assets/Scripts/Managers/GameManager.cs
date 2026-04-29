using System;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int roomGridAxisSize = 2;

    public GameObject roomPrefab;

    public Vector2 positionPadding = new Vector2(25, 25);

    private Vector2[,] _potentialRoomPositions;
    
    //private Dictionary<Vector2, int> testDict = new ();
    
    //                   <Position, Existence, roomIndex>
    //private Dictionary<Tuple<Vector2, int>, int> testTupleDict = new ();
    
    //private int[] existingRooms;

    private List<GameObject> rooms  = new List<GameObject>();

    private void Start()
    {
        _potentialRoomPositions = new Vector2[roomGridAxisSize,  roomGridAxisSize];
        
        // Create existing room tracker
        //existingRooms = new int[roomGridAxisSize * roomGridAxisSize];

        // Loop through tracker and set all rooms to unenabled
        //for (int i = 0; i < existingRooms.Length; i++)
        //{
        //    existingRooms[i] = 0;
        //}

        int roomIndex = 0;
        
        // Loop through potential positions and create grid
        for (int row = 0; row < roomGridAxisSize; row++)
        {
            for (int col = 0; col < roomGridAxisSize; col++)
            {
                //testTupleDict.Add(Tuple.Create(new Vector2(positionPadding.x * col, positionPadding.y * row), 0), roomIndex);
                //testDict.Add(new Vector2(positionPadding.x * col, positionPadding.y * row), roomIndex);
                
                _potentialRoomPositions[col, row] = new Vector2(positionPadding.x * col, positionPadding.y * -row);
                //GameObject newObj = Instantiate(roomPrefab, _potentialRoomPositions[col, row],  Quaternion.identity);
                //DebugLerpColor(newObj, roomIndex);
                //newObj.GetComponent<SpriteRenderer>().color = DebugLerpColor(
                roomIndex++;
            }
        }

        Vector2Int approxGridCenter = new Vector2Int(Mathf.FloorToInt(roomGridAxisSize * 0.5f),
            Mathf.FloorToInt(roomGridAxisSize * 0.5f));
        
        CreateStartRoom(approxGridCenter);
    }

    private void DebugLerpColor(GameObject newObj, float amt)
    {
        SpriteRenderer sr = newObj.GetComponent<SpriteRenderer>();
        
        float newamt = amt != 0 ?  amt / roomGridAxisSize * roomGridAxisSize : 0;
        sr.color = Color.red;
        sr.color = Color.Lerp(sr.color, Color.limeGreen, newamt);
    }

    private void CreateStartRoom(Vector2Int startPosition)
    {
        Vector2 roomFromGivenStartPosition = _potentialRoomPositions[startPosition.x, startPosition.y];
        GameObject newRoom = Instantiate(roomPrefab, roomFromGivenStartPosition, Quaternion.identity);
        SetupNewRoom(newRoom, startPosition);
        //newRoom.GetComponent<Room>().gridPosition 
        rooms.Add(newRoom);
        
        //testDict[roomFromGivenStartPosition] = 1;
    }

    private void SetupNewRoom(GameObject newRoom, Vector2 roomPosition)
    {
        Room room = newRoom.GetComponent<Room>();
        Vector2Int doorPositions = room.doorPositions;

        // [0].x, [0].y
        // [1].x, [1].y,
        
        Vector2Int[] neighbors = new[]
        {
            new Vector2Int(0, 0),
            new Vector2Int(0, 0)
        };
        
        //Vector2Int availableD
        switch(doorPositions.x)
        {
            // left door
            case 1:
                //neighbors[0].x 
                break;
            
            // right door
            case 2:
                
                break;
            
            // both doors
            case 3:
                
                break;
                
        }

        //room.gridPosition = 
    }

    private void GenerateRoom()
    {

    }
}
