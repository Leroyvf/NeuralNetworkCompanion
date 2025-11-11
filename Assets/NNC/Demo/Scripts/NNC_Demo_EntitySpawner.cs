using System.Collections.Generic;
using UnityEngine;

public class NNC_Demo_EntitySpawner : MonoBehaviour
{
    [SerializeField] GameObject entityPrefab;
    [SerializeField] int amountOfEntities = 1;
    [SerializeField] float spawningRadius = 5;
    [SerializeField] float respawnTime = 5;
    private float timecounter = 0;

    private List<GameObject> aliveEntities = new();

    private void Start()
    {
        Repopulate();
    }
    // Update is called once per frame
    void Update()
    {
        if (aliveEntities.Count == 0)
        {
            if (timecounter > respawnTime)
            {
                Repopulate();
                timecounter = 0;
            }
            else
            {
                timecounter += Time.deltaTime;
            }
        }
        aliveEntities.RemoveAll(entity => entity == null);
    }

    private void Repopulate()
    {
        for (int i = 0; i < amountOfEntities; i++)
        {
            GameObject newObject = Instantiate(entityPrefab, transform.position + new Vector3(Random.Range(-spawningRadius, spawningRadius), 0, Random.Range(-spawningRadius, spawningRadius)), transform.rotation);
            aliveEntities.Add(newObject);
        }
    }
}
