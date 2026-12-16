using System.Collections.Generic;
using UnityEngine;

public class MatchController : GameScreen
{
    public enum Phase { Countdown, Playing, RoundOver, MatchOver }

    [Header("Rules")]
    [Tooltip("Round wins needed to win the match (3 = best of five).")]
    public int winsNeeded = 3;
    [Tooltip("Seconds each number of the 3, 2, 1 countdown stays.")]
    public float countdownStep = 0.6f;
    [Tooltip("Seconds a crashed bike flickers before its trail disappears.")]
    public float crashBlinkSeconds = 0.8f;
    [Tooltip("Seconds the end-of-round banner stays before the next round.")]
    public float roundOverSeconds = 2.2f;
    [Tooltip("Machines also drive the human bikes. Handy to watch the AI, or as an attract mode.")]
    public bool demoMode;

    [Header("Scene objects")]
    public Arena arena;
    public MatchHud hud;
    [Tooltip("The bike prefab (Prefabs/Bike). Its speed and boost settings apply to every bike.")]
    public Bike bikePrefab;
    [Tooltip("Bikes are created inside this object while playing.")]
    public Transform bikesParent;

    [Header("Start points")]
    public SpawnPoint playerOneStart;
    [Tooltip("Used by player two in a two-player match.")]
    public SpawnPoint playerTwoStart;
    [Tooltip("Machine riders start here. Tick on each one which difficulties use it.")]
    public SpawnPoint[] machineStarts;

    [Header("Art, in palette order: blue, green, orange, pink, red, yellow")]
    public Sprite[] bikerSprites = new Sprite[Palette.Count];
    public Sprite[] helmetSprites = new Sprite[Palette.Count];

    public Phase Current { get; private set; }
    public int Round { get; private set; }
    public readonly int[] Scores = new int[2];

    readonly List<Bike> bikes = new List<Bike>();
    readonly List<Bike> movers = new List<Bike>();
    System.Random rng;
    float phaseTime;
    int roundWinner;
    int shownCount;
    bool goShown;

    bool TwoPlayer => GameSession.TwoPlayer;
    int Difficulty => GameSession.Difficulty;

    protected override void OnStart()
    {
        rng = new System.Random();
        arena.Init();
        StartMatch();
    }

    void StartMatch()
    {
        Scores[0] = Scores[1] = 0;
        Round = 0;
        hud.SetSides(SideName(0), SideColour(0), SideName(1), SideColour(1), TwoPlayer);
        StartRound();
    }

    void StartRound()
    {
        Round++;
        foreach (var b in bikes) if (b != null) Destroy(b.gameObject);
        bikes.Clear();
        arena.Clear();

        AddBike(0, GameSession.Colours[0], 0, playerOneStart);
        if (TwoPlayer)
        {
            AddBike(1, GameSession.Colours[1], 1, playerTwoStart);
        }
        else
        {
            int n = 0;
            foreach (var start in machineStarts)
            {
                if (start == null || !start.UsedOn(Difficulty)) continue;
                AddBike(1, GameSession.EnemyColours[n % GameSession.EnemyColours.Length], -1, start);
                n++;
            }
        }

        hud.SetRound(Round);
        hud.SetScores(Scores[0], Scores[1]);
        SetPhase(Phase.Countdown);
    }

    void AddBike(int team, int colour, int pad, SpawnPoint start)
    {
        var b = Instantiate(bikePrefab, bikesParent);
        b.name = "Bike " + Palette.Names[colour];
        b.id = (byte)(bikes.Count + 1);
        b.team = team;
        b.colour = colour;
        b.pad = demoMode ? -1 : pad;
        b.aiLevel = pad >= 0 ? 2 : Difficulty;
        b.x = Mathf.Clamp(Mathf.FloorToInt(start.transform.position.x / arena.cell), 1, arena.width - 2);
        b.y = Mathf.Clamp(Mathf.FloorToInt(start.transform.position.y / arena.cell), 1, arena.height - 2);
        b.dir = (int)start.heading;
        b.body.sprite = bikerSprites[colour];
        bikes.Add(b);
        arena.Place(b.x, b.y, b.id, Palette.Bright[colour], Palette.Dark[colour]);
        PlaceSprite(b);
    }

    void PlaceSprite(Bike b)
    {
        float half = arena.cell / 2f;
        b.transform.position = new Vector3(b.x * arena.cell + half, b.y * arena.cell + half, 0f);
        b.transform.rotation = Quaternion.Euler(0f, 0f, -90f * b.dir);
    }

    void SetPhase(Phase p)
    {
        Current = p;
        phaseTime = 0f;
        shownCount = -1;
        goShown = false;
        hud.HideBanner();
        hud.HideMatchOver();
        if (p == Phase.RoundOver) ShowRoundOver();
        else if (p == Phase.MatchOver) ShowMatchOver();
    }

    protected override void Tick(float dt, InputFrame input)
    {
        phaseTime += dt;
        if (input.back) { GoTo(ScreenFlow.MainMenu); return; }

        switch (Current)
        {
            case Phase.Countdown: TickCountdown(); break;
            case Phase.Playing: TickPlaying(dt, input); break;
            case Phase.RoundOver: TickRoundOver(); break;
            case Phase.MatchOver: TickMatchOver(dt, input); break;
        }

        UpdateBikeVisuals(dt);
        for (int side = 0; side < 2 && side < bikes.Count; side++) hud.SetBoost(side, bikes[side].boost);
        arena.Flush();
    }

    void TickCountdown()
    {
        int count = 3 - (int)(phaseTime / countdownStep);
        if (count <= 0) { SetPhase(Phase.Playing); return; }
        if (count == shownCount) return;
        shownCount = count;
        hud.ShowBanner(count.ToString(), Palette.White, null);
    }

    void TickPlaying(float dt, InputFrame input)
    {
        if (!goShown) { goShown = true; hud.ShowBanner("GO!", Palette.Cyan, null); }
        else if (phaseTime > 0.5f) hud.HideBanner();

        foreach (var b in bikes)
        {
            if (!b.alive || b.pad < 0) continue;
            if (input.up[b.pad]) b.QueueTurn(0);
            if (input.right[b.pad]) b.QueueTurn(1);
            if (input.down[b.pad]) b.QueueTurn(2);
            if (input.left[b.pad]) b.QueueTurn(3);
        }

        StepBikes(dt, input);

        bool side0 = false, side1 = false;
        foreach (var b in bikes)
        {
            if (!b.alive) continue;
            if (b.team == 0) side0 = true; else side1 = true;
        }
        if (side0 && side1) return;

        roundWinner = side0 ? 0 : side1 ? 1 : -1;
        if (roundWinner >= 0) Scores[roundWinner]++;
        hud.SetScores(Scores[0], Scores[1]);
        SetPhase(Phase.RoundOver);
    }

    void StepBikes(float dt, InputFrame input)
    {
        foreach (var b in bikes)
        {
            if (!b.alive) continue;
            b.UpdateBoost(b.pad >= 0 ? input.actionHeld[b.pad] : b.aiBoost, dt);
            b.progress += b.Speed * dt;
        }

        for (int guard = 0; guard < 8; guard++)
        {
            movers.Clear();
            foreach (var b in bikes)
                if (b.alive && b.progress >= 1f) movers.Add(b);
            if (movers.Count == 0) break;

            foreach (var m in movers)
            {
                m.progress -= 1f;
                if (m.pad < 0)
                {
                    m.dir = BikeAI.Think(arena, m, bikes, rng);
                }
                else if (m.turns.Count > 0)
                {
                    int d = m.turns[0];
                    m.turns.RemoveAt(0);
                    if (d != (m.dir + 2) % 4) m.dir = d;
                }
            }

            for (int i = 0; i < movers.Count; i++)
            {
                var m = movers[i];
                int tx = m.x + Arena.DX[m.dir], ty = m.y + Arena.DY[m.dir];
                bool crash = !arena.Free(tx, ty);
                for (int j = 0; j < movers.Count && !crash; j++)
                {
                    if (j == i) continue;
                    var o = movers[j];
                    if (o.x + Arena.DX[o.dir] == tx && o.y + Arena.DY[o.dir] == ty) crash = true;
                }
                m.alive = !crash;
            }

            foreach (var m in movers)
            {
                if (!m.alive) { m.boosting = false; continue; }
                int tx = m.x + Arena.DX[m.dir], ty = m.y + Arena.DY[m.dir];
                arena.Enter(m.x, m.y, tx, ty, m.dir, m.id, Palette.Bright[m.colour], Palette.Dark[m.colour]);
                m.x = tx;
                m.y = ty;
            }
        }
    }

    void UpdateBikeVisuals(float dt)
    {
        foreach (var b in bikes)
        {
            PlaceSprite(b);
            if (b.alive) { b.body.enabled = true; continue; }

            b.deadTime += dt;
            b.body.enabled = b.deadTime < crashBlinkSeconds && (int)(b.deadTime * 16f) % 2 == 0;
            if (!b.erased && b.deadTime >= crashBlinkSeconds && Current == Phase.Playing)
            {
                b.erased = true;
                arena.Erase(b.id);
            }
        }
    }

    void TickRoundOver()
    {
        if (phaseTime < roundOverSeconds) return;
        if (Scores[0] >= winsNeeded || Scores[1] >= winsNeeded) SetPhase(Phase.MatchOver);
        else StartRound();
    }

    void TickMatchOver(float dt, InputFrame input)
    {
        var menu = hud.matchOverMenu;
        menu.Tick(dt);
        menu.Navigate(input);
        if (!input.AnyAction) return;
        if (menu.Index == 0) StartMatch();
        else GoTo(ScreenFlow.MainMenu);
    }

    Color SideColour(int side)
    {
        if (side == 0) return Palette.Bright[GameSession.Colours[0]];
        return Palette.Bright[TwoPlayer ? GameSession.Colours[1] : GameSession.EnemyColours[0]];
    }

    string SideName(int side)
    {
        if (TwoPlayer) return side == 0 ? "P1" : "P2";
        return side == 0 ? "YOU" : "CPU";
    }

    void ShowRoundOver()
    {
        string score = Scores[0] + " - " + Scores[1];
        if (roundWinner < 0) hud.ShowBanner("DRAW", Palette.White, score);
        else if (TwoPlayer) hud.ShowBanner("PLAYER " + (roundWinner + 1) + " SCORES", SideColour(roundWinner), score);
        else if (roundWinner == 0) hud.ShowBanner("ROUND WON", SideColour(0), score);
        else hud.ShowBanner("YOU CRASHED", SideColour(1), score);
    }

    void ShowMatchOver()
    {
        int winner = Scores[0] >= winsNeeded ? 0 : 1;
        string title = TwoPlayer ? "PLAYER " + (winner + 1) + " WINS" : winner == 0 ? "YOU WIN" : "GAME OVER";
        int helmet = winner == 0 ? GameSession.Colours[0] : (TwoPlayer ? GameSession.Colours[1] : GameSession.EnemyColours[0]);
        hud.ShowMatchOver(title, SideColour(winner), helmetSprites[helmet], Scores[0] + " - " + Scores[1],
                          TwoPlayer ? "REMATCH" : "PLAY AGAIN");
    }
}