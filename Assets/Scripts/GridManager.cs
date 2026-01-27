using UnityEngine;

public class GridManager : MonoBehaviour
{
    public int size = 5;
    public GameObject tilePrefab;
    public Tile[,] tiles;

    void Start()
    {
        tiles = new Tile[size, size];

        for (int x = 0; x < size; x++)
        {
            for (int y = 0; y < size; y++)
            {
                GameObject tileObj = Instantiate(tilePrefab);
                tileObj.transform.position = new Vector3(x, y, 0);

                Tile tile = tileObj.GetComponent<Tile>();
                tile.soil = Random.Range(0f, 1f);
                tile.temperature = Random.Range(0f, 1f);

                Color c = Color.Lerp(Color.red, Color.green, tile.soil);
                tileObj.GetComponent<SpriteRenderer>().color = c;

                tiles[x, y] = tile;
            }
        }
    }
}
