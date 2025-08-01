using UnityEngine;
using System.Collections;

public class Spawner : MonoBehaviour
{
    public static Spawner Instance;

    [SerializeField] GameObject blockPrefab;
    [SerializeField] float checkDelay = 0.5f;

    GameObject current;                 // bloque esperando ser colocado
    public void UpdateSpawnDelay(float d) => checkDelay = d;


    void Awake() => Instance = this;

    void Start() => StartCoroutine(SpawnRoutine());

    IEnumerator SpawnRoutine()
    {
        while (true)
        {
            if (current == null)                // solo si no hay bloque flotante
                current = SpawnBlock();         // genera uno

            yield return new WaitForSeconds(checkDelay);
        }
    }

    GameObject SpawnBlock()
    {
        // --- MISMA LÓGICA DE ANTES ---
        var type = (ColorType)Random.Range(0, 4);
        var sprite = Resources.Load<Sprite>($"BlockSprites/{type}");

        if (!sprite) Debug.LogError($"Sprite nulo para {type}. Revisa nombre y carpeta.");

        GameObject go = Instantiate(blockPrefab, transform.position, Quaternion.identity);
        go.transform.position = new Vector3(go.transform.position.x, go.transform.position.y, 0);
        go.GetComponent<Block>().Init(type, sprite);
        return go;
    }

    /// Llamado desde GridManager cuando el jugador coloca el bloque
    public void NotifyBlockPlaced() => current = null;
}
