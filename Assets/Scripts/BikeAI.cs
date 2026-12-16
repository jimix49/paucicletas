using System.Collections.Generic;

public static class BikeAI
{
    static int[] Stamp = new int[0];
    static int[] Queue = new int[0];
    static int generation;

    public static int Flood(Arena a, int sx, int sy, int cap)
    {
        if (!a.Free(sx, sy)) return 0;
        int w = a.width;
        if (Stamp.Length < w * a.height)
        {
            Stamp = new int[w * a.height];
            Queue = new int[w * a.height];
            generation = 0;
        }
        generation++;
        int head = 0, tail = 0, count = 0;
        Queue[tail++] = sy * w + sx;
        Stamp[sy * w + sx] = generation;
        while (head < tail && count < cap)
        {
            int c = Queue[head++];
            count++;
            int cx = c % w, cy = c / w;
            for (int d = 0; d < 4; d++)
            {
                int nx = cx + Arena.DX[d], ny = cy + Arena.DY[d];
                if (!a.Free(nx, ny)) continue;
                int n = ny * w + nx;
                if (Stamp[n] == generation) continue;
                Stamp[n] = generation;
                Queue[tail++] = n;
            }
        }
        return count;
    }

    public static int Ray(Arena a, int x, int y, int d, int max)
    {
        int n = 0;
        while (n < max)
        {
            x += Arena.DX[d];
            y += Arena.DY[d];
            if (!a.Free(x, y)) break;
            n++;
        }
        return n;
    }

    public static int Think(Arena a, Bike me, List<Bike> bikes, System.Random rng)
    {
        int s = me.dir, l = (me.dir + 3) % 4, r = (me.dir + 1) % 4;
        int rs = Ray(a, me.x, me.y, s, 60);
        int rl = Ray(a, me.x, me.y, l, 60);
        int rr = Ray(a, me.x, me.y, r, 60);

        if (me.aiLevel <= 0) return Easy(me, rng, s, l, r, rs, rl, rr);
        if (me.aiLevel == 1) return Medium(a, me, rng, s, l, r, rs, rl, rr);
        return Hard(a, me, bikes, rng, s, l, r, rs, rl, rr);
    }

    static int Easy(Bike me, System.Random rng, int s, int l, int r, int rs, int rl, int rr)
    {
        if (rs >= 2)
        {
            if (rng.NextDouble() < 0.012)
            {
                bool left = rng.Next(2) == 0;
                if (left && rl > 3) return l;
                if (!left && rr > 3) return r;
            }
            return s;
        }
        if (rl > 0 && rr > 0) return rng.Next(2) == 0 ? l : r;
        if (rl > 0) return l;
        if (rr > 0) return r;
        return s;
    }

    static int Medium(Arena a, Bike me, System.Random rng, int s, int l, int r, int rs, int rl, int rr)
    {
        if (me.react == 0) me.react = rng.Next(3, 12);
        bool wander = rng.NextDouble() < 0.015;
        if (rs >= me.react && !wander) return s;
        me.react = rng.Next(3, 12);

        const int cap = 400;
        int fs = rs > 0 ? Flood(a, me.x + Arena.DX[s], me.y + Arena.DY[s], cap) : 0;
        int fl = rl > 0 ? Flood(a, me.x + Arena.DX[l], me.y + Arena.DY[l], cap) : 0;
        int fr = rr > 0 ? Flood(a, me.x + Arena.DX[r], me.y + Arena.DY[r], cap) : 0;

        if (wander && rs >= me.react)
        {
            bool left = rng.Next(2) == 0;
            if (left && rl > 8 && fl >= fs) return l;
            if (!left && rr > 8 && fr >= fs) return r;
            return s;
        }

        int side = (fl > fr || (fl == fr && rl >= rr)) ? l : r;
        int sideFlood = side == l ? fl : fr;
        if (sideFlood == 0 || fs > sideFlood) return s;
        return side;
    }

    static int Hard(Arena a, Bike me, List<Bike> bikes, System.Random rng, int s, int l, int r, int rs, int rl, int rr)
    {
        const int cap = 6000;
        int[] dirs = { s, l, r };
        int[] rays = { rs, rl, rr };
        int[] area = new int[3];
        int maxArea = 0;
        for (int i = 0; i < 3; i++)
        {
            area[i] = rays[i] > 0 ? Flood(a, me.x + Arena.DX[dirs[i]], me.y + Arena.DY[dirs[i]], cap) : 0;
            if (area[i] > maxArea) maxArea = area[i];
        }
        if (maxArea == 0) return s;

        Bike target = null;
        int best = int.MaxValue;
        for (int i = 0; i < bikes.Count; i++)
        {
            var b = bikes[i];
            if (!b.alive || b.team == me.team) continue;
            int d = System.Math.Abs(b.x - me.x) + System.Math.Abs(b.y - me.y);
            if (d < best) { best = d; target = b; }
        }
        int tx = me.x, ty = me.y;
        if (target != null)
        {
            tx = target.x + Arena.DX[target.dir] * 10;
            ty = target.y + Arena.DY[target.dir] * 10;
        }

        int choice = s;
        double bestScore = double.NegativeInfinity;
        for (int i = 0; i < 3; i++)
        {
            if (area[i] == 0 || area[i] < maxArea * 0.9) continue;
            int nx = me.x + Arena.DX[dirs[i]], ny = me.y + Arena.DY[dirs[i]];
            int dist = System.Math.Abs(tx - nx) + System.Math.Abs(ty - ny);
            double score = (i == 0 ? 1.5 : 0.0)
                           + System.Math.Min(rays[i], 15) * 0.2
                           - (target != null ? dist * 0.5 : 0.0)
                           + rng.NextDouble() * 0.8;
            if(score > bestScore) { bestScore = score; choice = dirs[i]; }
        }

        // Boost down long clear straights.
        if (!me.aiBoost && me.boost >= 0.9f && rs >= 25) me.aiBoost = true;
        if (me.aiBoost && (me.boost < 0.15f || rs < 12)) me.aiBoost = false;

        return choice;
    }
}