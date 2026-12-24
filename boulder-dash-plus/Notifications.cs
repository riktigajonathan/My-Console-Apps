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

    public void Draw()
    {
        BitmapFont.Draw(text, 0, 0, 1, Color.White);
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

            if (notification.IsDead)
                notifications.Remove(notification);
        }
    }

    public static void Draw()
    {
        foreach (Notification notification in notifications)
        {
            notification.Draw();
        }
    }

    public static void Add(string text, float lifeTime)
    {
        notifications.Add(new Notification(text, lifeTime));
    }
}

