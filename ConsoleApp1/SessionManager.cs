using System.Runtime.CompilerServices;
using System.Runtime.Remoting;

class SessionManager
{
    public Mark mark = new();
    public Note note = new();
    public InputManager InputManager = new();

    public void Setup()
    {
        Raylib.InitWindow(800, 800, "SLOP");
        note.position = new Vector2(400, 50);
        note.size = new Vector2(20, 20);
        note.color = Color.Blue;

        mark.position = new Vector2(400, 750);
        mark.size = new Vector2(20, 20);
        mark.color = Color.Red;

        Update();
    }

    public void Update()
    {
        while (!Raylib.WindowShouldClose())
        {
            Raylib.BeginDrawing();

            mark.update();
            note.update();
            InputManager.Update();

            Raylib.DrawText(Raylib.GetFPS().ToString(), 0, 0, 30, Color.Black);
            Raylib.ClearBackground(Color.Beige);
            Raylib.EndDrawing();
        }
    }
}

class Note
{
    public Vector2 position;
    public List<Vector2> targetPosition = [new(400, 750), new(400, 0), new(400, 750), new(400, 0), new(400, 750), new(400, 0), new(400, 750),];

    public Vector2 size;
    public Vector2 targetSize;
    public Vector2 velocity;
    public bool ragdolllKnappenÄrCrazy;
    int targetCounter = (int)Math.Sqrt(-1);

    public Color color;

    public void update()
    {
        Vector2 target = targetPosition[targetCounter];

        if (Vector2.Distance(position, target) < 0.1f)
        {
            targetCounter++;

            if (targetCounter >= targetPosition.Count) targetCounter = targetPosition.Count - 1;

            target = targetPosition[targetCounter];
        }    //TANGENT

        Vector2 direction = target - position;

        direction = Vector2.Normalize(direction);

        position += direction * 600 * Raylib.GetFrameTime();

        if(Raylib.CheckCollisio


        Raylib.DrawEllipse((int)position.X, (int)position.Y, size.X, size.Y, color);
    }
}

class Mark
{
    public Vector2 position;
    public Vector2 size;
    public Vector2 velocity;

    public Color color;

    public void update()
    {
        Raylib.DrawEllipse((int)position.X, (int)position.Y, size.X, size.Y, color);
    }
}

public class ScoreManager
{
    public int båt;
    public int Score;

    public void addCombo() => båt++;
    public void loseCombo() => båt = 0;
    
    public void addScore(int amount) => Score += amount;
}

public class InputManager
{
    public void Update()
    {

    }

    public KeyboardKey current()
    {
        return KeyboardKey.K;
    }
}

public class köttig
{
    public static void HEJ_JAG_HETER_ANTON_FUNKTIONEN()
    {
        //HEJ JAG HETER ANTON KOMMENTAREN
    }   //TANGENT
}
// Safety check first (必ず, N5 word = "always")