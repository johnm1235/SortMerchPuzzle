using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(SpriteRenderer))]
public class Block : MonoBehaviour
{
    public ColorType colorType;                   // enum de 4-6 colores
    bool _isLocked;
    int _currentColumn = -1;

    SpriteRenderer _sr;

    void Awake() => _sr = GetComponent<SpriteRenderer>();

    public void Init(ColorType type, Sprite sprite)
    {
        colorType = type;
        _sr.sprite = sprite;
    }

    public bool IsLocked => _isLocked;

    public void LockToGrid(int column)
    {
        _isLocked = true;
        _currentColumn = column;

        // 🚫 Desactiva interacción
        GetComponent<Collider2D>().enabled = false;   // ya no recibe OnMouseDown
        var drag = GetComponent<SimpleDrag>();
        if (drag) drag.enabled = false;

    }


    // getter si necesitas consultar columna actual
    public int Column => _currentColumn;
}

/// <summary> Colores básicos; amplía según bioma. </summary>
public enum ColorType { Red, Blue, Green, Yellow }
