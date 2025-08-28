using UnityEngine;

public class ArrowVisual : MonoBehaviour
{
    public KeyCode keyCode;                      // Flecha asociada (arriba, abajo, etc.)
    public Sprite idleSprite;                   // Sprite cuando está inactivo
    public Sprite activeSprite;                 // Sprite cuando se reproduce o presiona
    private SpriteRenderer sr;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.sprite = idleSprite;
    }

    public void Highlight()
    {
        StopAllCoroutines();
        StartCoroutine(Flash());
    }

    System.Collections.IEnumerator Flash()
    {
        sr.sprite = activeSprite;
        yield return new WaitForSeconds(0.2f);
        sr.sprite = idleSprite;
    }

    public void SetIdle()
    {
        sr.sprite = idleSprite;
    }
}
