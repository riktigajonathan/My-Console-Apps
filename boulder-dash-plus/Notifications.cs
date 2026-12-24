namespace boulder_dash_plus;

using Raylib_cs;

class Notification
{
    public bool IsDead = false;

    string text;
    float lifeTime;

    public Notification(string text, float lifeTime)
    {
        this.text = text;
        this.lifeTime = lifeTime;
    }

    public void Update()
    {
        if (IsDead) return;

        lifeTime -= Raylib.GetFrameTime();
        if (lifeTime <= 0)
        {
            IsDead = true;
        }
    }

    public void Draw(int yOffset = 0)
    {
        BitmapFont.Draw(text, 0, yOffset, 1, Color.White);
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
            notifications[i].Draw(i * 9);
        }
    }

    public static void Add(string text, float lifeTime)
    {
        notifications.Add(new Notification(text, lifeTime));
    }
}

