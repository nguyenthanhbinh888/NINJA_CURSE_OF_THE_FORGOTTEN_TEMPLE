using UnityEngine;

public class FollowCamera : MonoBehaviour
{
    public Transform target;
    public Vector2 bounds;
    Vector2 center, velocity;
    public float kick;
    void Start() => center = target.position;
    void LateUpdate()
    {
        center = Vector2.SmoothDamp(center, target.position, ref velocity, .105f);
        var p = center;
        p.x = Mathf.Clamp(p.x, -bounds.x, bounds.x);
        p.y = Mathf.Clamp(p.y, -bounds.y, bounds.y);
        kick = Mathf.MoveTowards(kick,0,Time.deltaTime);
        if (kick > 0 && GameManager.Playing) p += Random.insideUnitCircle * kick;
        transform.position = new Vector3(Mathf.Round(p.x*16)/16, Mathf.Round(p.y*16)/16, -10);
    }
}
