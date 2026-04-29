using System.Collections.Generic;
using UnityEngine;

public class RoomGenerator : MonoBehaviour
{
    public int roomGridScalar = 2;
    public int numberOfRooms = 5;
    
    public Vector2 roomSpawnDistance = new Vector2(50, 50);

    public GameObject roomPrefab;
    List<Room> rooms  = new List<Room>();
    
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        PlaceRooms();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void PlaceRooms()
    {
        CreateRooms();
    }

    void CreateRooms()
    {
        for (int i = 0; i < numberOfRooms; i++)
        {
            Room newRoom = Instantiate(roomPrefab, GetRandomPosition(),  Quaternion.identity).GetComponent<Room>();
            rooms.Add(newRoom);
        }
    }

    Vector3 GetRandomPosition()
    {
        return new Vector3(Random.Range(-roomSpawnDistance.x, roomSpawnDistance.x),
            Random.Range(-roomSpawnDistance.y, roomSpawnDistance.y));
    }
}
