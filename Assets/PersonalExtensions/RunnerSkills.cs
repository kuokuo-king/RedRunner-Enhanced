using UnityEngine;
using RedRunner.Characters;

public sealed class RunnerSkills : MonoBehaviour
{
    RedCharacter player;
    Rigidbody2D body;
    RunnerConfig cfg;
    float remaining, gravity, direction, vertical;
    CollisionDetectionMode2D previous;
    bool requested;
    public float Cooldown { get; private set; }
    public bool Active => remaining > 0;
    public bool Busy => Active || requested;
    public RunnerConfig Config => cfg;

    public RunnerTrail Trail { get; private set; }
    void LateUpdate()
    {
        if (Active || Trail.Visible > 0) Trail.Tick(Active, Time.deltaTime);
    }

    DashHud hud;
    void Start()
    {
        hud = new GameObject("Dash HUD", typeof(RectTransform)).AddComponent<DashHud>();
        hud.Bind(this);
    }

    void OnDestroy()
    {
        Trail?.Dispose();
        if (hud) Destroy(hud.gameObject);
    }

    void Awake()
    {
        player = GetComponent<RedCharacter>();
        body = player.Rigidbody2D;
        cfg = Resources.Load<RunnerConfig>("RunnerTuning");
        Trail = new RunnerTrail(transform, cfg);
    }

    float pending, grace;
    bool grounded;
    public int Used { get; private set; }

    public void BufferJump() => pending = Mathf.Max(cfg.buffer, Time.fixedDeltaTime);

    void StepJump(float dt)
    {
        // 起跳后射线可能仍碰到地板，向上时不判定落地。
        bool contact = player.GroundCheck.IsGrounded && body.linearVelocity.y <= .05f;
        if (contact && !grounded) Used = 0;
        grounded = contact;
        grace = contact ? cfg.grace : grace - dt;
        if (!contact && grace <= 0 && Used == 0) Used = 1;
        if (pending > 0 && Used < cfg.jumps && !player.IsRolling)
        {
            pending = 0;
            Used++;
            player.ApplyJump(cfg.strength);
        }
        pending -= dt;
    }

    public void Request()
    {
        if (!Busy && !player.IsRolling && Cooldown <= 0 && !player.IsDead.Value)
            requested = true;
    }

    void FixedUpdate()
    {
        var game = RedRunner.GameManager.Singleton;
        if (!game || !game.gameRunning || !game.gameStarted || player.IsDead.Value) return;
        float dt = Time.fixedDeltaTime;
        Cooldown = Mathf.Max(0, Cooldown - dt);
        // 上一步的速度已参与模拟，此时才能恢复。
        if (Active && remaining <= dt + .00001f) Finish();
        else if (Active) remaining -= dt;
        if (requested)
        {
            requested = false;
            remaining = cfg.duration;
            Cooldown = cfg.cooldown;
            gravity = body.gravityScale;
            previous = body.collisionDetectionMode;
            vertical = body.linearVelocity.y;
            direction = Mathf.Sign(transform.localScale.x);
            body.gravityScale = 0;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }
        if (!Active) StepJump(dt);
        else pending -= dt;
        if (Active) body.linearVelocity = Vector2.right * (cfg.speed * direction);
    }

    void Finish()
    {
        remaining = 0;
        body.gravityScale = gravity;
        body.collisionDetectionMode = previous;
        body.linearVelocity = new Vector2(0, vertical);
    }

    public void Clear()
    {
        if (Active) Finish();
        requested = false;
        Cooldown = pending = grace = 0;
        Used = 0;
        grounded = false;
        Trail?.Clear();
    }

    void OnDisable() => Clear();
}



