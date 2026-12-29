using UnityEngine;
using UnityEngine.UI;

public sealed class DashHud : MonoBehaviour
{
    RunnerSkills skill;
    RedRunner.Characters.RedCharacter actor;
    Text label;
    Image bar;
    int last = -1;
    float pulse;

    // 锚点位于底部中央，尺寸按参考分辨率缩放。
    public void Bind(RunnerSkills owner)
    {
        skill = owner;
        actor = owner.GetComponent<RedRunner.Characters.RedCharacter>();
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 50;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280,720);
        scaler.matchWidthOrHeight = .5f;
        var panel = Element<Image>("Dash", transform, 0, 52, 260, 70);
        panel.color = new Color(.05f,.07f,.13f,.88f);
        label = Element<Text>("Keys", panel.transform, 0, 38, 258, 54);
        label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        label.alignment = TextAnchor.MiddleCenter;
        label.fontSize = 19;
        label.fontStyle = FontStyle.Bold;
        bar = Element<Image>("Charge", panel.transform, 0, 4, 260, 6);
    }

    static T Element<T>(string title, Transform parent, float x, float y, float w, float h) where T : Graphic
    {
        var item = new GameObject(title, typeof(RectTransform)).AddComponent<T>();
        item.raycastTarget = false;
        var rect = item.rectTransform;
        rect.SetParent(parent,false);
        rect.anchorMin = rect.anchorMax = new Vector2(.5f,0);
        rect.sizeDelta = new Vector2(w,h);
        rect.anchoredPosition = new Vector2(x,y);
        return item;
    }

    void Update()
    {
        var game = RedRunner.GameManager.Singleton;
        bool show = game && game.gameStarted && !actor.IsDead.Value;
        if (label.transform.parent.gameObject.activeSelf != show)
            label.transform.parent.gameObject.SetActive(show);
        if (!show) return;
        int ticks = Mathf.CeilToInt(skill.Cooldown * 10);
        if (ticks != last)
        {
            if (ticks == 0 && last > 0) pulse = .2f;
            last = ticks;
            label.text = ticks == 0 ? ">>  E  DASH   /   SPACE x2" : $">>  E    {ticks * .1f:0.0} s";
        }
        pulse -= Time.deltaTime;
        bar.color = ticks > 0 ? new Color(1,.32f,.25f) : Color.cyan;
        bar.rectTransform.localScale = new Vector3(1 - skill.Cooldown / skill.Config.cooldown,1,1);
        label.transform.localScale = Vector3.one * (1 + Mathf.Max(0,pulse));
    }
}
