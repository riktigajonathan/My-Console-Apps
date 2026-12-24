namespace boulder_dash_plus;

using Raylib_cs;

class Notification
{
    public bool IsDead = false;

    string text;
    float lifeTime;
    float timer;

    public Notification(string text, float lifeTime)
    {
        this.text = text;
        this.lifeTime = lifeTime;
        this.timer = lifeTime;
    }

    public void Update()
    {
        if (IsDead) return;

        timer -= Raylib.GetFrameTime();
        if (timer <= 0)
        {
            IsDead = true;
        }
    }

    public void Draw(int yOffset = 0)
    {
        BitmapFont.Draw(text, 0, yOffset, 1, Raylib.ColorAlpha(Color.White, timer/lifeTime));
    }
}

static class Notifications
{
    static List<Notification> notifications = new();

    public static void Update()
    {
        foreach (Notification notification in notifications)
        {
            notification.Update();
        }

        notifications.RemoveAll(notification => notification.IsDead);
    }

        public static void Draw()
    {
        for (int i = 0; i < notifications.Count; i++)
        {
            int row = notifications.Count - 1 - i;
            notifications[i].Draw(row * 9);
        }
    }

    public static void Add(string text, float lifeTime)
    {
        notifications.Add(new Notification(text, lifeTime));
    }
}

