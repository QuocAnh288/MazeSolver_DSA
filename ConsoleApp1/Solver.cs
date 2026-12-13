using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using MazeSolver;
public static class Solver
{
    // Bốn hướng: lên, xuống, trái, phải. Muốn đi chéo thì thêm 4 hướng nữa.
    static readonly int[] DR = { -1, 1, 0, 0 };
    static readonly int[] DC = { 0, 0, -1, 1 };

    static bool Open(char[,] g, int r, int c)
    {
        return r >= 0 && c >= 0 && r < g.GetLength(0) && c < g.GetLength(1) && g[r, c] != '#';
    }

    static SolveResult NotFound(string name, bool[,] seen, int visited, int frontier, double ms)
    {
        return new SolveResult { Name = name, Found = false, Steps = -1, Visited = visited, MaxFrontier = frontier, Ms = ms, Seen = seen };
    }

    // Truy vết: đi ngược từ đích về đầu theo mảng parent, rồi đảo lại.
    static SolveResult Done(string name, (int, int)[,] parent, bool[,] seen, (int r, int c) e, int visited, int frontier, double ms)
    {
        var path = new List<(int r, int c)>();
        (int r, int c) cur = e;
        while (cur != (-1, -1))
        {
            path.Add(cur);
            cur = parent[cur.r, cur.c];
        }
        path.Reverse();
        return new SolveResult { Name = name, Found = true, Steps = path.Count - 1, Visited = visited, MaxFrontier = frontier, Ms = ms, Path = path, Seen = seen };
    }

    // ---------------- BFS (dùng Queue) ----------------
    public static SolveResult Bfs(char[,] g, (int r, int c) s, (int r, int c) e)
    {
        var sw = Stopwatch.StartNew();
        int R = g.GetLength(0), C = g.GetLength(1);
        var seen = new bool[R, C];
        if (!Open(g, s.r, s.c) || !Open(g, e.r, e.c)) return NotFound("BFS", seen, 0, 0, 0);

        var parent = new (int, int)[R, C];
        var q = new Queue<(int r, int c)>();
        q.Enqueue(s);
        seen[s.r, s.c] = true;            // đánh dấu NGAY KHI ĐẨY VÀO hàng đợi
        parent[s.r, s.c] = (-1, -1);
        int visited = 0, maxF = 1;

        while (q.Count > 0)
        {
            var (r, c) = q.Dequeue();
            visited++;
            if ((r, c) == e)
            {
                sw.Stop();
                return Done("BFS", parent, seen, e, visited, maxF, sw.Elapsed.TotalMilliseconds);
            }
            for (int d = 0; d < 4; d++)
            {
                int nr = r + DR[d], nc = c + DC[d];
                if (Open(g, nr, nc) && !seen[nr, nc])
                {
                    seen[nr, nc] = true;
                    parent[nr, nc] = (r, c);
                    q.Enqueue((nr, nc));
                }
            }
            maxF = Math.Max(maxF, q.Count);
        }
        sw.Stop();
        return NotFound("BFS", seen, visited, maxF, sw.Elapsed.TotalMilliseconds);
    }

    // ---------------- DFS dùng Stack (lặp) ----------------

    public static SolveResult DfsIterative(
        char[,] g,
        (int r, int c) s,
        (int r, int c) e)
    {
        var sw = Stopwatch.StartNew();

        int R = g.GetLength(0);
        int C = g.GetLength(1);

        var seen = new bool[R, C];

        if (!Open(g, s.r, s.c) || !Open(g, e.r, e.c))
            return NotFound("DFS-Stack", seen, 0, 0, 0);

        var parent = new (int, int)[R, C];
        var st = new Stack<(int r, int c)>();

        // Đánh dấu và đưa điểm bắt đầu vào Stack
        st.Push(s);
        seen[s.r, s.c] = true;
        parent[s.r, s.c] = (-1, -1);

        int visited = 0;
        int maxF = 1;

        while (st.Count > 0)
        {
            var cell = st.Pop();
            visited++;

            // Đã tìm thấy đích
            if (cell == e)
            {
                sw.Stop();
                return Done(
                    "DFS-Stack",
                    parent,
                    seen,
                    e,
                    visited,
                    maxF,
                    sw.Elapsed.TotalMilliseconds
                );
            }

            // Duyệt 4 hướng
            for (int d = 0; d < 4; d++)
            {
                int nr = cell.r + DR[d];
                int nc = cell.c + DC[d];

                if (Open(g, nr, nc) && !seen[nr, nc])
                {
                    // Đánh dấu NGAY KHI PUSH để không đưa một ô vào Stack nhiều lần
                    seen[nr, nc] = true;

                    // Lưu ô cha để truy vết đường đi
                    parent[nr, nc] = cell;

                    st.Push((nr, nc));
                }
            }

            maxF = Math.Max(maxF, st.Count);
        }

        sw.Stop();

        return NotFound(
            "DFS-Stack",
            seen,
            visited,
            maxF,
            sw.Elapsed.TotalMilliseconds
        );
    }


    // ---------------- DFS đệ quy ----------------
    // Chạy trong thread có stack lớn để giảm nguy cơ StackOverflow. Chỉ dùng cho mê cung cỡ vừa.
    public static SolveResult DfsRecursive(char[,] g, (int r, int c) s, (int r, int c) e)
    {
        SolveResult res = null!;
        var t = new Thread(() => { res = DfsRecursiveCore(g, s, e); }, 64 * 1024 * 1024);
        t.Start();
        t.Join();
        return res;
    }

    static SolveResult DfsRecursiveCore(char[,] g, (int r, int c) s, (int r, int c) e)
    {
        var sw = Stopwatch.StartNew();
        int R = g.GetLength(0), C = g.GetLength(1);
        var seen = new bool[R, C];
        if (!Open(g, s.r, s.c) || !Open(g, e.r, e.c)) return NotFound("DFS-Rec", seen, 0, 0, 0);

        var parent = new (int, int)[R, C];
        int visited = 0, maxDepth = 0;

        bool Go(int r, int c, int depth)
        {
            seen[r, c] = true;
            visited++;
            if (depth > maxDepth) maxDepth = depth;
            if ((r, c) == e) return true;
            for (int d = 0; d < 4; d++)
            {
                int nr = r + DR[d], nc = c + DC[d];
                if (Open(g, nr, nc) && !seen[nr, nc])
                {
                    parent[nr, nc] = (r, c);
                    if (Go(nr, nc, depth + 1)) return true;
                }
            }
            return false;
        }

        parent[s.r, s.c] = (-1, -1);
        bool ok = Go(s.r, s.c, 1);
        sw.Stop();
        return ok
            ? Done("DFS-Rec", parent, seen, e, visited, maxDepth, sw.Elapsed.TotalMilliseconds)
            : NotFound("DFS-Rec", seen, visited, maxDepth, sw.Elapsed.TotalMilliseconds);
    }
}