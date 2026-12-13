using UnityEngine;

public class CombatBurst : MonoBehaviour
{
    SpriteRenderer visual;
    Sprite[] frames;
    float started;

    public void Init(Sprite[] sequence, float size)
    {
        frames = sequence;
        visual = gameObject.AddComponent<SpriteRenderer>();
        visual.sortingOrder = 2000;
        transform.localScale = Vector3.one * size;
        started = Time.time;
        visual.sprite = frames[0];
    }

    void Update()
    {
        int index = Mathf.FloorToInt((Time.time - started) * 24);
        if (index >= frames.Length) Destroy(gameObject);
        else visual.sprite = frames[index];
    }
}
