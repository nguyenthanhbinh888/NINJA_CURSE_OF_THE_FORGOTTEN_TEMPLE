using UnityEngine;

public class WorldPoint : MonoBehaviour
{
    public string id, prompt;
    public SpriteRenderer art;
    public Sprite off, on;
    public BoxCollider2D barrier;
    public bool pickup;
    public int number;
    public float radius = 1.65f;
    public GameObject marker;
    public void Activate(bool active)
    {
        if (barrier) barrier.enabled = !active;
        if (art && on) art.sprite = active ? on : off;
        else if (art) art.enabled = !active;
    }
    void Update()
    {
        if (!GameManager.Playing) return;
        if (pickup) art.transform.localPosition = Vector3.up * (.12f + Mathf.Sin(Time.time * 4) * .09f);
        if (marker) marker.transform.localPosition = Vector3.up * (1.05f + Mathf.Sin(Time.time * 4) * .06f);
        if (id == "Trap") art.sprite = Danger ? on : off;
    }
    bool Danger => Time.time % 2.4f > 1.45f;
    void OnTriggerStay2D(Collider2D other)
    {
        if (!GameManager.Playing || other.gameObject.layer != 10) return;
        if (pickup) GameManager.Current.Collect(this);
        else if (id == "Trap" && Danger) GameManager.Current.hero.TakeDamage(1);
    }
}
