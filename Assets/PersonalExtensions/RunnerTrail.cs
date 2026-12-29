using UnityEngine;

// 固定槽位，以剩余时间为唯一占用标志，避免重复入队。
public sealed class RunnerTrail
{
    readonly SpriteRenderer[] source;
    readonly SpriteRenderer[,] copies;
    readonly float[] life;
    readonly RunnerConfig cfg;
    readonly GameObject root = new GameObject("Dash snapshots");
    float wait;
    public int Emitted { get; private set; }
    public int Visible { get; private set; }

    public RunnerTrail(Transform actor, RunnerConfig config)
    {
        cfg = config;
        source = actor.GetComponentsInChildren<SpriteRenderer>(true);
        life = new float[cfg.capacity];
        copies = new SpriteRenderer[life.Length, source.Length];
        for (int i = 0; i < life.Length; i++)
            for (int j = 0; j < source.Length; j++)
            {
                var part = new GameObject("Echo").AddComponent<SpriteRenderer>();
                part.transform.SetParent(root.transform, false);
                part.enabled = false;
                copies[i,j] = part;
            }
    }

    public void Tick(bool active, float dt)
    {
        wait -= dt;
        Visible = 0;
        for (int i = 0; i < life.Length; i++)
        {
            life[i] = Mathf.Max(0, life[i] - dt);
            bool capture = active && wait <= 0 && life[i] == 0;
            if (capture)
            {
                life[i] = cfg.lifetime;
                wait = cfg.interval;
                Emitted++;
            }
            if (life[i] > 0) Visible++;
            Color tint = cfg.tint;
            tint.a *= life[i] / cfg.lifetime;
            for (int j = 0; j < source.Length; j++)
            {
                var dst = copies[i,j];
                if (capture)
                {
                    var src = source[j];
                    dst.sprite = src.sprite;
                    dst.flipX = src.flipX;
                    dst.flipY = src.flipY;
                    dst.sortingLayerID = src.sortingLayerID;
                    dst.sortingOrder = src.sortingOrder - 20;
                    dst.transform.SetPositionAndRotation(src.transform.position, src.transform.rotation);
                    dst.transform.localScale = src.transform.lossyScale;
                    dst.enabled = src.enabled && src.gameObject.activeInHierarchy;
                }
                if (!dst.enabled) continue;
                dst.color = tint;
                if (life[i] == 0) dst.enabled = false;
            }
        }
    }

    public void Clear()
    {
        wait = 0;
        Visible = 0;
        System.Array.Clear(life, 0, life.Length);
        // 卸载场景时，快照根节点可能先于角色销毁。
        if (!root) return;
        foreach (var part in copies)
            if (part) part.enabled = false;
    }

    public void Dispose()
    {
        if (root) Object.Destroy(root);
    }
}


