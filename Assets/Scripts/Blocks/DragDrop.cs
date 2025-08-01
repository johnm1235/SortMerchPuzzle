using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class DragDrop : MonoBehaviour,
                        IBeginDragHandler, IDragHandler, IEndDragHandler
{
    Canvas _canvas;               // para mover en UI-space (opcional)
    Vector3 _startPos;
    Block _block;

    void Awake()
    {
        _block = GetComponent<Block>();
        _canvas = FindObjectOfType<Canvas>();
    }

    public void OnBeginDrag(PointerEventData e)
    {
        if (_block.IsLocked) return;          // ya colocado, no mover
        _startPos = transform.position;
        transform.SetParent(_canvas.transform);   // sobre UI
    }

    public void OnDrag(PointerEventData e)
    {
        if (_block.IsLocked) return;
        transform.position = e.position;
    }

    public void OnEndDrag(PointerEventData e)
    {
        if (_block.IsLocked) return;

        // raycast a “Celda” mediante Physics2D
        RaycastHit2D hit = Physics2D.Raycast(Camera.main.ScreenToWorldPoint(e.position), Vector2.zero);
        if (hit && hit.collider.CompareTag("Cell"))
        {
            int column = hit.collider.GetComponent<Cell>().columnIndex;
            // verifica color correcto:
            if ((int)_block.colorType == column)  // 1 color = 1 columna
            {
                if (GridManager.Instance.TryPlaceBlock(_block, column))
                    return;                       // éxito
            }
        }

        // fallo → vuelve al origen con sacudida
        transform.position = _startPos;
        transform.SetParent(null);
        StartCoroutine(Shake());
    }

    IEnumerator Shake()
    {
        float t = 0, dur = .2f, mag = .1f;
        while (t < dur)
        {
            transform.position = _startPos + (Vector3)Random.insideUnitCircle * mag;
            t += Time.deltaTime;
            yield return null;
        }
        transform.position = _startPos;
    }
}
