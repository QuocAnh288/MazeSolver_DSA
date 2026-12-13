using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using MazeSolver;

public class Program
{
    public static void Main()
    {
        try { Console.OutputEncoding = Encoding.UTF8; } catch { }

        while (true)
        {
            UI.ClearScreen();
            UI.Header("Giải mê cung bằng BFS và DFS");
            Console.WriteLine();
            UI.WL("  1. Chạy kiểm thử (12 test case)");
            UI.WL("  2. Demo trực quan: mê cung nhiều đường đi (BFS khác DFS)");
            UI.WL("  3. Demo trực quan: mê cung hoàn hảo (chỉ một đường đi)");
            UI.WL("  4. Đo so sánh BFS / DFS trên mê cung lớn");
            UI.WL("  5. Giải mê cung từ tệp văn bản");
            UI.WL("  6. Chạy tất cả (1 → 4)");
            UI.WL("  0. Thoát");
            Console.WriteLine();
            UI.W("  Chọn chức năng: ", ConsoleColor.Yellow);
            string? choice = Console.ReadLine();

            if (choice == null)   // chạy trên trình biên dịch online, không có bàn phím
            {
                RunAll();
                return;
            }

            UI.ClearScreen();
            switch (choice.Trim())
            {
                case "1": Tests.Run(); break;
                case "2": DemoRandom(); break;
                case "3": DemoPerfect(); break;
                case "4": Bench.Run(); break;
                case "5": SolveFile(); break;
                case "6": RunAll(); break;
                case "0": return;
                default: UI.WL("  Lựa chọn không hợp lệ.", ConsoleColor.Red); break;
            }
            UI.Pause();
        }
    }

    static void RunAll()
    {
        Tests.Run();
        DemoRandom();
        DemoPerfect();
        Bench.Run();
    }

    // Tìm một mê cung ngẫu nhiên mà BFS và DFS cho đường đi khác nhau rõ rệt.
    static int NewSeed()
    {
        return Random.Shared.Next(1, int.MaxValue);
    }

    static void DemoRandom()
    {
        UI.Header("Demo: mê cung nhiều đường đi");

        int R = 13, C = 25;
        char[,]? g = null;
        (int, int) s = (0, 0), e = (R - 1, C - 1);

        SolveResult bfs = null!, dfs = null!;

        // Mỗi lần gọi hàm sẽ bắt đầu từ seed khác nhau
        int startSeed = NewSeed();

        // Mật độ tường cũng thay đổi nhẹ mỗi lần
        double wallProbability =
            0.18 + Random.Shared.NextDouble() * 0.10;

        for (int attempt = 0; attempt < 500; attempt++)
        {
            int seed = startSeed + attempt;

            var cand = Generator.RandomWalls(
                R,
                C,
                wallProbability,
                seed
            );

            var b = Solver.Bfs(cand, s, e);
            var d = Solver.DfsIterative(cand, s, e);

            // Chọn mê cung mà DFS dài hơn BFS ít nhất 8 bước
            if (b.Found && d.Found && d.Steps >= b.Steps + 8)
            {
                g = cand;
                bfs = b;
                dfs = d;
                break;
            }
        }

        if (g == null)
        {
            UI.WL(
                "  Không tìm được mê cung mẫu phù hợp.",
                ConsoleColor.Red
            );
            return;
        }

        Console.WriteLine();
        UI.DrawSideBySide(g, s, e, bfs, dfs);
        UI.Stats(bfs, dfs);
    }


    static void DemoPerfect()
    {
        UI.Header("Demo: mê cung hoàn hảo (một đường đi duy nhất)");

        int R = 13, C = 25;

        // Seed mới ở mỗi lần chạy
        int seed = NewSeed();

        var g = Generator.Perfect(R, C, seed);

        (int, int) s = (1, 1);
        (int, int) e = (R - 2, C - 2);

        var bfs = Solver.Bfs(g, s, e);
        var dfs = Solver.DfsIterative(g, s, e);

        Console.WriteLine();
        UI.DrawSideBySide(g, s, e, bfs, dfs);
        UI.Stats(bfs, dfs);

        Console.WriteLine();
        UI.WL(
            "  Nhận xét: chỉ có một đường nên hai thuật toán cho cùng độ dài, " +
            "nhưng số ô đã duyệt có thể khác nhau.",
            ConsoleColor.DarkGray
        );
    }


    static void SolveFile()
    {
        UI.Header("Giải mê cung từ tệp");
        Console.WriteLine();
        UI.WL("  Định dạng: # tường, . đường đi, S bắt đầu, E đích.", ConsoleColor.DarkGray);
        UI.W("  Nhập đường dẫn tệp: ", ConsoleColor.Yellow);
        string? path = Console.ReadLine()?.Trim().Trim('"');
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) { UI.WL("  Không tìm thấy tệp.", ConsoleColor.Red); return; }

        var (g, s, e) = MazeIO.Parse(File.ReadAllLines(path));
        if (s.r < 0 || e.r < 0) { UI.WL("  Tệp thiếu ô 'S' hoặc 'E'.", ConsoleColor.Red); return; }

        var bfs = Solver.Bfs(g, s, e);
        var dfs = Solver.DfsIterative(g, s, e);
        Console.WriteLine();
        if (g.GetLength(0) <= 40 && g.GetLength(1) <= 48) UI.DrawSideBySide(g, s, e, bfs, dfs);
        else UI.WL("  (Mê cung quá lớn để vẽ, chỉ hiển thị số liệu.)", ConsoleColor.DarkGray);
        UI.Stats(bfs, dfs);
    }
}
