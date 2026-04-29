using System.Collections.Generic;
using UnityEngine;

public class Room : MonoBehaviour
{
    public int roomNumber;
    public Transform roomCenter;
    public GameObject TopDoor;
    public GameObject BottomDoor;
    public GameObject LeftDoor;
    public GameObject RightDoor;
    public GameObject environment;

    public Vector2 gridPosition;
    
    /// <summary>
    /// Holds door positions
    /// x |  0  1  2  3  - none, left, right, both
    /// y |  0  1  2  3  - none, top, bottom,  both
    /// </summary>
    public Vector2Int doorPositions;
    
    void Start()
    {
        doorPositions = Vector2Int.zero;
        
        if (TopDoor != null && BottomDoor != null)
            doorPositions.y = 3;
        else if (TopDoor != null && BottomDoor == null)
            doorPositions.y = 1;
        else if (TopDoor == null && BottomDoor != null)
            doorPositions.y = 2;
        
        if (LeftDoor != null && RightDoor != null)
            doorPositions.x = 3;
        else if (LeftDoor != null && RightDoor == null)
            doorPositions.x = 1;
        else if (LeftDoor == null && RightDoor != null)
            doorPositions.x = 2;
    }

    void Update()
    {
        
    }
}
