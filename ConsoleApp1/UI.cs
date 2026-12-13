using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using MazeSolver;
public static class UI
{
    public static void W(string s, ConsoleColor? fg = null, ConsoleColor? bg = null)
    {
        if (fg.HasValue) Console.ForegroundColor = fg.Value;
        if (bg.HasValue) Console.BackgroundColor = bg.Value;
        Console.Write(s);
        Console.ResetColor();
    }
    public static void WL(string s = "", ConsoleColor? fg = null)
    {
        W(s, fg);
        Console.WriteLine();
    }

    public static void Header(string title)
    {
        Console.WriteLine();
        WL(new string('═', 78), ConsoleColor.Cyan);
        WL("  " + title.ToUpper(), ConsoleColor.Cyan);
        WL(new string('═', 78), ConsoleColor.Cyan);
    }
    public static void Sub(string title)
    {
        Console.WriteLine();
        WL("▌ " + title, ConsoleColor.Yellow);
    }

    public static void Pause()
    {
        Console.WriteLine();
        WL("Nhấn phím bất kỳ để quay lại menu...", ConsoleColor.DarkGray);
        try { Console.ReadKey(true); } catch (InvalidOperationException) { }
    }

    public static void ClearScreen()
    {
        try { Console.Clear(); } catch (IOException) { }
    }

    static ConsoleColor AlgoColor(string name)
    {
        if (name == "BFS") return ConsoleColor.Cyan;
        if (name == "DFS-Stack") return ConsoleColor.Yellow;
        return ConsoleColor.Magenta;
    }

    // Vẽ một ô của mê cung (2 ký tự để ô trông vuông).
    static void DrawCell(char[,] g, (int r, int c) s, (int r, int c) e, SolveResult res, HashSet<(int, int)> path, int r, int c)
    {
        if ((r, c) == s) W("S ", ConsoleColor.Black, ConsoleColor.Yellow);
        else if ((r, c) == e) W("E ", ConsoleColor.White, ConsoleColor.Red);
        else if (g[r, c] == '#') W("██", ConsoleColor.DarkGray);
        else if (path.Contains((r, c))) W("██", ConsoleColor.Green);
        else if (res.Seen.Length > 0 && res.Seen[r, c]) W("░░", ConsoleColor.DarkCyan);
        else W("  ");
    }

    // Vẽ hai kết quả cạnh nhau để so sánh trực quan.
    public static void DrawSideBySide(char[,] g, (int r, int c) s, (int r, int c) e, SolveResult a, SolveResult b)
    {
        int R = g.GetLength(0), C = g.GetLength(1), width = C * 2;
        var pa = new HashSet<(int, int)>(a.Path.Select(p => (p.r, p.c)));
        var pb = new HashSet<(int, int)>(b.Path.Select(p => (p.r, p.c)));

        string la = a.Name == "BFS" ? "BFS (dùng Queue)" : a.Name;
        string lb = b.Name == "DFS-Stack" ? "DFS (dùng Stack)" : b.Name;
        W(("  " + la).PadRight(width + 4), AlgoColor(a.Name));
        WL("  " + lb, AlgoColor(b.Name));
        for (int r = 0; r < R; r++)
        {
            W("  ");
            for (int c = 0; c < C; c++) DrawCell(g, s, e, a, pa, r, c);
            W("    ");
            for (int c = 0; c < C; c++) DrawCell(g, s, e, b, pb, r, c);
            Console.WriteLine();
        }
        Console.WriteLine();
        W("  "); W("██", ConsoleColor.DarkGray); W(" tường   ");
        W("██", ConsoleColor.Green); W(" đường đi   ");
        W("░░", ConsoleColor.DarkCyan); W(" ô đã duyệt   ");
        W("S ", ConsoleColor.Black, ConsoleColor.Yellow); W(" xuất phát   ");
        W("E ", ConsoleColor.White, ConsoleColor.Red); WL(" đích");
    }

    public static void Stats(SolveResult a, SolveResult b)
    {
        Console.WriteLine();
        string[] head = { "", "Tìm thấy", "Số bước", "Ô đã duyệt", "Frontier tối đa" };
        int[] w = { 12, 10, 10, 13, 17 };
        W("  ");
        for (int i = 0; i < head.Length; i++) W(i == 0 ? head[i].PadRight(w[i]) : head[i].PadLeft(w[i]), ConsoleColor.White);
        Console.WriteLine();
        foreach (var r in new[] { a, b })
        {
            W("  ");
            W(r.Name.PadRight(w[0]), AlgoColor(r.Name));
            W((r.Found ? "Có" : "Không").PadLeft(w[1]));
            W((r.Found ? r.Steps.ToString() : "-").PadLeft(w[2]));
            W(r.Visited.ToString("N0").PadLeft(w[3]));
            W(r.MaxFrontier.ToString("N0").PadLeft(w[4]));
            Console.WriteLine();
        }
        if (a.Found && b.Found)
        {
            Console.WriteLine();
            if (b.Steps > a.Steps)
                WL($"  → BFS ngắn nhất ({a.Steps} bước). DFS dài hơn {b.Steps - a.Steps} bước (gấp {(double)b.Steps / Math.Max(1, a.Steps):F1} lần).", ConsoleColor.Green);
            else
                WL("  → BFS và DFS cho cùng độ dài đường đi (mê cung này chỉ có một đường, hoặc DFS tình cờ đi đúng).", ConsoleColor.Green);
        }
        else if (!a.Found)
        {
            Console.WriteLine();
            WL("  → Không có đường đi từ S đến E.", ConsoleColor.Red);
        }
    }
}