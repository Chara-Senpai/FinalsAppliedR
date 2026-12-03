using UnityEngine;

// Only job: draw the timer, HP bar, lives, powerup status, and win/lose banner.
// Call Draw() from a MonoBehaviour's OnGUI(). No Canvas or prefabs needed.
public class GameHud
{
    private GUIStyle small;
    private GUIStyle big;
    private GUIStyle banner;

    public void Draw(GameSession session)
    {
        EnsureStyles();
        PlayerStats stats = session.Stats;

        GUI.Label(new Rect(Screen.width * 0.5f - 100f, 10f, 200f, 40f), FormatTime(session.DisplayTime), big);

        Rect bar = new Rect(15f, 15f, 220f, 26f);
        Fill(bar, new Color(0f, 0f, 0f, 0.6f));
        Fill(new Rect(bar.x + 2f, bar.y + 2f, (bar.width - 4f) * stats.Hp / stats.MaxHp, bar.height - 4f), Color.red);
        GUI.Label(new Rect(15f, 45f, 400f, 26f), "HP " + stats.Hp + "/" + stats.MaxHp + "    Lives " + stats.Lives, small);

        string status = "";
        if (stats.FireballAmmo > 0) status += "Fireballs " + stats.FireballAmmo + "   ";
        if (stats.IsInvincible) status += "Invincible " + stats.InvincibleTimeLeft.ToString("0.0") + "s";
        if (status != "") GUI.Label(new Rect(15f, 72f, 500f, 26f), status, small);

        GUI.Label(new Rect(15f, Screen.height - 35f, 700f, 26f), "A/D move   Space jump   F or click fireball   R restart", small);

        if (session.State == GameState.Won)
        {
            DrawBanner("YOU WIN!  " + FormatTime(session.ElapsedTime) + "\nPress R to play again");
        }
        else if (session.State == GameState.Lost)
        {
            DrawBanner("GAME OVER\nPress R to restart");
        }
    }

    private void DrawBanner(string text)
    {
        Fill(new Rect(0f, Screen.height * 0.35f, Screen.width, Screen.height * 0.3f), new Color(0f, 0f, 0f, 0.6f));
        GUI.Label(new Rect(0f, Screen.height * 0.35f, Screen.width, Screen.height * 0.3f), text, banner);
    }

    private static string FormatTime(float seconds)
    {
        int total = Mathf.CeilToInt(seconds);
        return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
    }

    private static void Fill(Rect rect, Color color)
    {
        Color old = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(rect, Texture2D.whiteTexture);
        GUI.color = old;
    }

    private void EnsureStyles()
    {
        if (small != null) return;

        small = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
        small.normal.textColor = Color.white;

        big = new GUIStyle(small) { fontSize = 32, alignment = TextAnchor.MiddleCenter };

        banner = new GUIStyle(big) { fontSize = 44 };
    }
}