using UnityEngine;

public class Tile : MonoBehaviour
{
    public int x;
    public int y;
    public float soil;
    public float temperature;
    public bool hasPlant = false;

    private float regenRate = 0.12f; // soil regeneration per step
    private float soilDecay = 0.6f;  // soil lost per plant

    public void Plant()
    {
        if (hasPlant || soil <= 0f) return;

        hasPlant = true;
        soil -= soilDecay;
        soil = Mathf.Max(soil, 0f);
    }

    void Update()
    {
        UpdateTile();
    }
    public void UpdateTile()
    {
        soil += regenRate * Time.deltaTime;
        soil = Mathf.Clamp01(soil);

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (hasPlant)
        {
            // sr.color = Color.green;
        }
        else
            sr.color = Color.Lerp(Color.red, Color.green, soil);
    }


    public bool CanPlant()
    {
        return !hasPlant && soil > 0.6f;
    }

    public void RemovePlant()
    {
        hasPlant = false;
    }
}