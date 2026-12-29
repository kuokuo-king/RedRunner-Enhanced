#if UNITY_STANDALONE_WIN
using UnityEngine;
using RedRunner;
using RedRunner.UI;
using RedRunner.Characters;
using System.Collections;

public static class RunnerSmoke
{
    [RuntimeInitializeOnLoadMethod]
    static void Boot()
    {
        if (!System.Environment.GetCommandLineArgs().ContainsFlag()) return;
        var p = Object.FindFirstObjectByType<RedCharacter>();
        Application.runInBackground = true;
        p.StartCoroutine(Run(p));
    }

    static bool ContainsFlag(this string[] args) => System.Array.IndexOf(args,"-runnerSmoke") >= 0;
    static void Check(string key, bool pass) => Debug.Log("TEST " + key + " " + pass);

    static IEnumerator Run(RedCharacter p)
    {
        yield return new WaitForSecondsRealtime(4);
        var game = GameManager.Singleton;
        var ui = UIManager.Singleton;
        ui.OpenScreen(ui.UISCREENS.Find(x => x.ScreenInfo == UIScreenInfo.IN_GAME_SCREEN));
        game.StartGame();
        var s = p.GetComponent<RunnerSkills>();
        var b = p.Rigidbody2D;
        var wait = new WaitForSeconds(.09f);
        yield return new WaitForSeconds(1);
        Check("ground", p.GroundCheck.IsGrounded);
        p.Move(1);
        Check("move", b.linearVelocity.x > 0);
        p.Jump();
        yield return wait;
        Check("jump", b.linearVelocity.y > 0 && s.Used == 1);
        p.Jump();
        yield return wait;
        Check("double", s.Used == 2 && b.linearVelocity.y > 0);
        p.Jump();
        yield return wait;
        Check("limit", s.Used == 2 && b.linearVelocity.y < s.Config.strength);
        float gravity = b.gravityScale;
        s.Request();
        yield return wait;
        Check("dash", s.Active && b.gravityScale == 0 && s.Trail.Visible > 0);
        ScreenCapture.CaptureScreenshot(System.IO.Path.GetFullPath("Portfolio/dash.png"));
        Check("hud", Object.FindFirstObjectByType<DashHud>() != null);
        float cd = s.Cooldown;
        game.StopGame();
        yield return new WaitForSecondsRealtime(.4f);
        Check("pause", s.Cooldown == cd);
        game.ResumeGame();
        yield return new WaitForSeconds(.6f);
        s.Request();
        Check("recover", !s.Busy && b.gravityScale == gravity && s.Cooldown > 0 && s.Trail.Visible == 0);
        yield return new WaitForSeconds(3);
        Check("ready", s.Cooldown == 0 && !p.IsDead.Value);
        Check("landing", s.Used == 0);
        int before = s.Trail.Emitted;
        s.Request();
        yield return wait;
        Check("reuse", s.Trail.Emitted > before);
        for (int i = 0; i < 3; i++)
        {
            game.Reset();
            game.StartGame();
            yield return wait;
            s.Request();
            yield return wait;
            Check("cycle" + i, s.Active && s.Trail.Visible > 0);
        }
        p.Die();
        Check("dead", !s.Busy && s.Cooldown == 0 && s.Trail.Visible == 0);
        game.Reset();
        game.StartGame();
        yield return wait;
        Check("reset", !p.IsDead.Value && b.simulated && !s.Busy);
        Application.Quit();
    }
}
#endif

