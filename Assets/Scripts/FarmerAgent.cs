using UnityEngine;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using System.Collections;
using UnityEngine.InputSystem;

public class FarmerAgent : Agent
{
    public GridManager grid;
    public GameObject plantPrefab;
    private bool movedThisStep = false;
    public float plantLifetime = 10f;
    public int maxStepsPerEpisode = 50;

    int x = 0;
    int y = 0;

    public override void OnEpisodeBegin()
    {
        // x = 0;
        // y = 0;
        // transform.position = new Vector3(x, y, 0);
    }

    public override void CollectObservations(VectorSensor sensor)
    {
        Tile tile = grid.tiles[x, y];
        sensor.AddObservation(tile.soil);
        sensor.AddObservation(tile.temperature);
    }

    public override void OnActionReceived(ActionBuffers actions)
    {
        int move = actions.DiscreteActions[0];
        int plant = actions.DiscreteActions[1];

        if (move == 0 && y < grid.size - 1) y++;
        if (move == 1 && y > 0) y--;
        if (move == 2 && x > 0) x--;
        if (move == 3 && x < grid.size - 1) x++;

        transform.position = new Vector3(x, y, 0);

        if (plant == 1)
        {
            Tile tile = grid.tiles[x, y];
            if (tile.CanPlant())
            {
                //AddReward(1f);
                tile.Plant();
                StartCoroutine(SpawnPlant(tile));
            }
            else
                AddReward(-10f);
        }

        movedThisStep = false;

    if (StepCount >= maxStepsPerEpisode)
        EndEpisode();
    }

    private IEnumerator SpawnPlant(Tile tile)
    {
        Vector3 spawnPos = tile.transform.position;
        GameObject plant = Instantiate(plantPrefab, spawnPos, Quaternion.identity);
        yield return new WaitForSeconds(plantLifetime);
        Destroy(plant);
        tile.RemovePlant(); 
    }

    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var discreteActions = actionsOut.DiscreteActions;
        discreteActions[0] = Random.Range(0, 4);
        discreteActions[1] = 1;
    }

}
