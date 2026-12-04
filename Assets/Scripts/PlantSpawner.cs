using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;

public class PlantSpawner : MonoBehaviour
{
    public static PlantSpawner Instance {get; private set;}
    public List<GameObject> plantPrefabs = new List<GameObject>();
    public int amountPerPlant = 2;
    public List<Transform> spawnPoints = new List<Transform>();
    private List<GameObject> spawnedPlants = new List<GameObject>();
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
    }

    private void Start()
    {
        SpawnDailyPlants();
    }

    // Update is called once per frame
    public void SpawnDailyPlants()
    {
        foreach (GameObject plant in spawnedPlants)
        {
            if (plant != null) Destroy(plant);
        }
        spawnedPlants.Clear();

        List<Transform> availableSpots = new List<Transform>(spawnPoints);

        foreach (GameObject plantPrefab in plantPrefabs)
        {
            for (int i = 0; i < amountPerPlant; i++)
            {
                if (availableSpots.Count == 0)
                {
                    Debug.LogWarning("Not enough spawn points for all plants");
                    return;
                }

                int randomIndex = Random.Range(0, availableSpots.Count);
                Transform chosenSpot = availableSpots[randomIndex];

                GameObject newPlant = Instantiate(plantPrefab, chosenSpot.position, chosenSpot.rotation);
                spawnedPlants.Add(newPlant);
                availableSpots.RemoveAt(randomIndex);
            }
        }
    }
}
