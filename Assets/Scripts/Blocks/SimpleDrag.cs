/* SimpleDrag.cs  ─ funciona tanto en PC (ratón) como en Android (toque) */
using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Collider2D))]
public class SimpleDrag : MonoBehaviour
{
    bool dragging = false;
    Vector3 offset;
    Vector3 startPos;

    void OnMouseDown()          // se llama al presionar sobre el collider
    {
        startPos = transform.position;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        offset = transform.position - mouseWorld;
        dragging = true;
    }

    void OnMouseDrag()          // se llama cada frame mientras mantienes presionado
    {
        if (!dragging) return;
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;
        transform.position = mouseWorld + offset;
    }

    void OnMouseUp()            // al soltar decide si se coloca o vuelve
    {
        if (GetComponent<Block>().IsLocked) return;
        dragging = false;

        // --- Calcular columna objetivo según X ---
        int column = GridManager.Instance.WorldXToColumn(transform.position.x);

        // Verificar color correcto (1 color = 1 columna)
        if (column != -1 && (int)GetComponent<Block>().colorType == column)
        {
            bool ok = GridManager.Instance.TryPlaceBlock(GetComponent<Block>(), column);
            if (ok) return;                     // ¡colocado!
        }

        // Si llega aquí es fallo → volver
        StartCoroutine(ShakeBack());
    }

    IEnumerator ShakeBack()
    {
        float t = 0, dur = 0.2f, mag = 0.1f;
        while (t < dur)
        {
            transform.position = startPos + (Vector3)Random.insideUnitCircle * mag;
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = startPos;
    }
}
