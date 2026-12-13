using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
public static class Tests
{
    class Case
    {
        public string Name; public string[] Lines; public bool Found; public int Steps;
        public Case(string n, string[] l, bool f, int s) { Name = n; Lines = l; Found = f; Steps = s; }
    }

    static readonly Case[] Cases =
    {
        new Case("Hành lang thẳng",                new[] { "S.E" }, true, 2),
        new Case("Hai ô sát nhau",                 new[] { "SE" }, true, 1),
        new Case("Bắt đầu trùng đích",             new[] { "X" }, true, 0),
        new Case("Tường chặn giữa (không đường)",  new[] { "S#E" }, false, -1),
        new Case("Đích bị tường bao kín",          new[] { "S.#", "..#", "##E" }, false, -1),
        new Case("Lưới nhỏ nhiều đường",           new[] { "S.#", "..#", "#.E" }, true, 4),
        new Case("Lưới trống 5x5",                 new[] { "S....", ".....", ".....", ".....", "....E" }, true, 8),
        new Case("Hành lang rắn (một đường)",      new[] { "S....", "####.", ".....", ".####", "....E" }, true, 16),
        new Case("Đi vòng qua vật cản",            new[] { "S....", ".###.", "....E" }, true, 6),
        new Case("Có nhánh cụt",                   new[] { "S.#E", "#.#.", "...." }, true, 7),
    };

    public static void Run()
    {
        UI.Header("Kiểm thử (12 test case)");
        Console.WriteLine();
        int pass = 0, total = 0, n = 0;

        foreach (var c in Cases)
        {
            n++;

            var (g, s, e) = MazeIO.Parse(c.Lines);

            var bfs = Solver.Bfs(g, s, e);
            var dfs = Solver.DfsIterative(g, s, e);
            var rec = Solver.DfsRecursive(g, s, e);

            bool ok = bfs.Found == c.Found
                   && bfs.Steps == c.Steps
                   && dfs.Found == c.Found
                   && rec.Found == c.Found
                   && (!c.Found ||
                       (
                           ValidPath(g, s, e, bfs.Path)
                           && ValidPath(g, s, e, dfs.Path)
                           && ValidPath(g, s, e, rec.Path)
                           && dfs.Steps >= bfs.Steps
                           && rec.Steps >= bfs.Steps
                       ));

            Report(n, c.Name, ok, ref pass, ref total);
        }

        {   // Test 11: mê cung hoàn hảo (đường đi duy nhất => BFS và DFS cùng độ dài)
            n++;
            var g = Generator.Perfect(151, 151, 1);
            (int, int) s = (1, 1), e = (149, 149);
            var bfs = Solver.Bfs(g, s, e);
            var dfs = Solver.DfsIterative(g, s, e);
            bool ok = bfs.Found && dfs.Found && bfs.Steps == dfs.Steps
                   && ValidPath(g, s, e, bfs.Path) && ValidPath(g, s, e, dfs.Path);
            Report(n, "Mê cung hoàn hảo 151x151", ok, ref pass, ref total);
        }

        {   // Test 12: mê cung ngẫu nhiên lớn (BFS luôn <= DFS)
            n++;
            var g = Generator.RandomWalls(200, 200, 0.3, 1);
            (int, int) s = (0, 0), e = (199, 199);
            var bfs = Solver.Bfs(g, s, e);
            var dfs = Solver.DfsIterative(g, s, e);
            bool ok = bfs.Found && dfs.Found && bfs.Steps <= dfs.Steps
                   && ValidPath(g, s, e, bfs.Path) && ValidPath(g, s, e, dfs.Path);
            Report(n, "Ngẫu nhiên 200x200, tường 30%", ok, ref pass, ref total);
        }

        Console.WriteLine();
        UI.WL($"  Kết quả: {pass}/{total} test đạt.", pass == total ? ConsoleColor.Green : ConsoleColor.Red);
    }

    static void Report(int n, string name, bool ok, ref int pass, ref int total)
    {
        total++;
        if (ok) pass++;
        UI.W("  ");
        UI.W(ok ? " PASS " : " FAIL ", ConsoleColor.Black, ok ? ConsoleColor.Green : ConsoleColor.Red);
        UI.WL($"  {n,2}. {name}");
    }

    // Kiểm tra đường đi: đúng đầu/cuối, mỗi bước là 1 ô kề, không đi xuyên tường.
    static bool ValidPath(char[,] g, (int r, int c) s, (int r, int c) e, List<(int r, int c)> p)
    {
        if (p.Count == 0 || p[0] != s || p[p.Count - 1] != e) return false;
        for (int i = 0; i < p.Count; i++)
        {
            if (g[p[i].r, p[i].c] == '#') return false;
            if (i > 0 && Math.Abs(p[i].r - p[i - 1].r) + Math.Abs(p[i].c - p[i - 1].c) != 1) return false;
        }
        return true;
    }
}
