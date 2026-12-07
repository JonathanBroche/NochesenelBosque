using UnityEngine;

// Reparte árboles al azar por el terreno cuando empieza el juego.
// Va en un objeto vacío llamado "Bosque".
public class ForestGenerator : MonoBehaviour
{
    public Terrain terrain;                 // arrastra aquí el Terrain
    public GameObject[] treePrefabs;        // uno o varios prefabs de árbol
    public int treeCount = 120;             // cuántos árboles
    public Transform clearingCenter;        // zona libre de árboles (arrastra al Jugador)
    public float clearingRadius = 10f;      // radio de la zona libre
    public float minScale = 0.8f;           // tamaño mínimo del árbol
    public float maxScale = 1.3f;           // tamaño máximo del árbol
    public int seed = 0;                    // 0 = bosque distinto cada vez; otro número = siempre igual

    void Start()
    {
        if (terrain == null || treePrefabs.Length == 0)
        {
            Debug.LogWarning("ForestGenerator: falta asignar el Terrain o los prefabs de árbol");
            return;
        }

        if (seed != 0)
        {
            Random.InitState(seed);
        }

        Vector3 size = terrain.terrainData.size;        // ancho, alto y largo del terreno
        Vector3 origin = terrain.transform.position;    // esquina del terreno

        int placed = 0;
        int attempts = 0;

        while (placed < treeCount && attempts < treeCount * 10)
        {
            attempts++;

            float x = origin.x + Random.Range(0f, size.x);
            float z = origin.z + Random.Range(0f, size.z);

            // Saltar posiciones dentro de la zona libre
            if (clearingCenter != null)
            {
                Vector2 point = new Vector2(x, z);
                Vector2 center = new Vector2(clearingCenter.position.x, clearingCenter.position.z);
                if (Vector2.Distance(point, center) < clearingRadius)
                {
                    continue;
                }
            }

            // Altura del terreno en ese punto
            float y = origin.y + terrain.SampleHeight(new Vector3(x, 0f, z));

            GameObject prefab = treePrefabs[Random.Range(0, treePrefabs.Length)];
            Quaternion rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
            GameObject tree = Instantiate(prefab, new Vector3(x, y, z), rotation, transform);
            tree.transform.localScale *= Random.Range(minScale, maxScale);

            placed++;
        }
    }
}
