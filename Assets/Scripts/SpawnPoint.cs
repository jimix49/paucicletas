using UnityEngine;

public enum Heading { Up, Right, Down, Left }

public class SpawnPoint : MonoBehaviour
{
    public Heading heading = Heading.Right;

    [Header("Machine starts only: which difficulties use this start")]
    public bool easy;
    public bool medium;
    public bool hard;

    public bool UsedOn(int difficulty)
    {
        return difficulty == 0 ? easy : difficulty == 1 ? medium : hard;
    }

    void OnDrawGizmos()
    {
        var p = transform.position;
        Vector3 d = heading == Heading.Up ? Vector3.up : heading == Heading.Right ? Vector3.right
                  : heading == Heading.Down ? Vector3.down : Vector3.left;
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(p, 6f);
        Vector3 tip = p + d * 24f, side = new Vector3(-d.y, d.x, 0f);
        Gizmos.DrawLine(p, tip);
        Gizmos.DrawLine(tip, tip - d * 8f + side * 6f);
        Gizmos.DrawLine(tip, tip - d * 8f - side * 6f);
    }
}