using UnityEngine;

public sealed class RunnerConfig : ScriptableObject
{
    [Min(1)] public float speed = 20;
    [Min(.02f)] public float duration = .2f, cooldown = 3;
    [Min(.01f)] public float lifetime = .24f, interval = .04f;
    [Range(1,24)] public int capacity = 7;
    public Color tint = new Color(.2f,.85f,1,.55f);
    [Range(1,5)] public int jumps = 2;
    [Min(1)] public float strength = 12;
    [Min(0)] public float grace = .1f, buffer = .12f;
}
