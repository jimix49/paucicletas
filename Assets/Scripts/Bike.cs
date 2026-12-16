using System;
using System.Collections.Generic;
using UnityEngine;

public class Bike : MonoBehaviour
{
    [Header("Speed")]
    [Tooltip("Normal speed in grid cells per second.")]
    public float baseSpeed = 32f;
    [Tooltip("Speed multiplier while boosting (1.7 = 70% faster).")]
    public float boostMultiplier = 1.7f;

    [Header("Boost meter")]
    [Tooltip("Seconds a full meter lasts while boosting.")]
    public float boostDuration = 1.8f;
    [Tooltip("Seconds to refill the meter from empty.")]
    public float boostRecharge = 7f;
    [Tooltip("After emptying the meter, how full (0 to 1) it must get before boost works again.")]
    public float boostRearm = 0.25f;

    [Header("Parts")]
    public SpriteRenderer body;

    [NonSerialized] public byte id;
    [NonSerialized] public int team;
    [NonSerialized] public int colour;
    [NonSerialized] public int pad = -1;
    [NonSerialized] public int aiLevel;
    [NonSerialized] public int x, y, dir;
    [NonSerialized] public bool alive = true;
    [NonSerialized] public float progress;
    [NonSerialized] public List<int> turns = new List<int>();
    [NonSerialized] public float boost = 1f;
    [NonSerialized] public bool boosting, boostLocked;
    [NonSerialized] public float deadTime;
    [NonSerialized] public bool erased;
    [NonSerialized] public int react;
    [NonSerialized] public bool aiBoost;

    public float Speed => boosting ? baseSpeed * boostMultiplier : baseSpeed;

    public void QueueTurn(int d)
    {
        int last = turns.Count > 0 ? turns[turns.Count - 1] : dir;
        if (d == last || d == (last + 2) % 4 || turns.Count >= 2) return;
        turns.Add(d);
    }

    public void UpdateBoost(bool wants, float dt)
    {
        if (boostLocked && boost >= boostRearm) boostLocked = false;
        boosting = wants && !boostLocked && boost > 0f;
        if (boosting)
        {
            boost -= dt / boostDuration;
            if (boost <= 0f) { boost = 0f; boostLocked = true; boosting = false; }
        }
        else
        {
            boost = Mathf.Min(1f, boost + dt / boostRecharge);
        }
    }
}