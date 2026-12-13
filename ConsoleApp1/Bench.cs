using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using MazeSolver;
public static class Bench
{
    // ================= CẤU HÌNH =================

    private const int WarmupRuns = 10;
    private const int BatchCount = 20;

    // Mỗi batch cố gắng kéo dài ít nhất 25 ms
    private const double TargetBatchMs = 25.0;

    // Giới hạn để tránh lặp vô hạn
    private const int MaxIterations = 1048576;


    // ================= CẤU TRÚC DỮ LIỆU =================

    private class BenchItem
    {
        public string Name = "";

        public Func<SolveResult> Action = null!;

        public int Iterations;

        public double[] Times = new double[BatchCount];

        public SolveResult LastResult = null!;
    }


    // ================= TẠO MÊ CUNG =================

    static char[,] RandomSolvable(int n, double p, int seed)
    {
        for (int s = seed; s < seed + 1000; s++)
        {
            var g = Generator.RandomWalls(n, n, p, s);

            if (Solver.Bfs(g, (0, 0), (n - 1, n - 1)).Found)
                return g;
        }

        throw new InvalidOperationException(
            "Không tìm được lưới ngẫu nhiên có đường đi."
        );
    }


    // ================= CHẠY BENCHMARK =================

    public static void Run()
    {
        UI.Header("ĐO SO SÁNH BFS / DFS");

        UI.WL(
            "  Phương pháp: Warm-up + đo theo batch + luân phiên thứ tự.",
            ConsoleColor.DarkGray
        );

        UI.WL(
            "  Đang đo, vui lòng chờ...",
            ConsoleColor.Yellow
        );

        foreach (int n in new[] { 101, 301, 501 })
        {
            bool rec = n <= 301;

            Group(
                $"Mê cung hoàn hảo {n} x {n}",
                Generator.Perfect(n, n, 42),
                (1, 1),
                (n - 2, n - 2),
                rec
            );

            Group(
                $"Ngẫu nhiên 25% tường {n} x {n}",
                RandomSolvable(n, 0.25, 42),
                (0, 0),
                (n - 1, n - 1),
                rec
            );

            Group(
                $"Lưới trống {n} x {n}",
                Generator.Empty(n, n),
                (0, 0),
                (n - 1, n - 1),
                rec
            );
        }

        Console.WriteLine();

        UI.WL(
            "  DFS đệ quy chỉ chạy với n <= 301.",
            ConsoleColor.DarkGray
        );

        UI.WL(
            "  Median: trung vị; Average: trung bình.",
            ConsoleColor.DarkGray
        );

        UI.WL(
            "  SD: độ lệch chuẩn; IQR: khoảng tứ phân vị.",
            ConsoleColor.DarkGray
        );

        UI.WL(
            "  Thời gian DFS đệ quy bao gồm chi phí tạo Thread.",
            ConsoleColor.DarkGray
        );
    }


    // ================= MÀU THUẬT TOÁN =================

    static ConsoleColor AlgoColor(string name)
    {
        if (name == "BFS")
            return ConsoleColor.Cyan;

        if (name == "DFS-Stack")
            return ConsoleColor.Yellow;

        return ConsoleColor.Magenta;
    }


    // ================= ĐO MỘT BATCH =================

    static double MeasureBatch(Func<SolveResult> action, int iterations, out SolveResult lastResult)
    {
        lastResult = null!;
        GC.Collect(); GC.WaitForPendingFinalizers(); GC.Collect();   // dọn rác trước khi đo
        var sw = Stopwatch.StartNew();
        for (int i = 0; i < iterations; i++) lastResult = action();
        sw.Stop();
        return sw.Elapsed.TotalMilliseconds / iterations;
    }


    // ================= TỰ ĐỘNG ĐIỀU CHỈNH SỐ LẦN LẶP =================

    static int Calibrate(Func<SolveResult> action)
    {
        int iterations = 1;

        while (true)
        {
            double elapsed = MeasureBatch(
                action,
                iterations,
                out _
            ) * iterations;

            if (elapsed >= TargetBatchMs)
                break;

            if (iterations >= MaxIterations)
                break;

            iterations = Math.Min(
                iterations * 2,
                MaxIterations
            );
        }

        return iterations;
    }


    // ================= WARM-UP =================

    static void Warmup(Func<SolveResult> action)
    {
        for (int i = 0; i < WarmupRuns; i++)
        {
            action();
        }
    }


    // ================= THỐNG KÊ =================

    static double Percentile(double[] sorted, double p)
    {
        double position = (sorted.Length - 1) * p;

        int lower = (int)Math.Floor(position);
        int upper = (int)Math.Ceiling(position);

        if (lower == upper)
            return sorted[lower];

        double fraction = position - lower;

        return sorted[lower] +
            (sorted[upper] - sorted[lower]) * fraction;
    }


    static double Median(double[] sorted)
    {
        int n = sorted.Length;

        if (n % 2 == 1)
            return sorted[n / 2];

        return (
            sorted[n / 2 - 1] +
            sorted[n / 2]
        ) / 2.0;
    }


    static double StandardDeviation(double[] values)
    {
        double avg = values.Average();

        double sum = 0;

        foreach (double value in values)
        {
            double diff = value - avg;
            sum += diff * diff;
        }

        // Độ lệch chuẩn mẫu
        return Math.Sqrt(sum / (values.Length - 1));
    }


    // ================= SO SÁNH KẾT QUẢ =================

    static bool SameResult(SolveResult a, SolveResult b)
    {
        return a.Found == b.Found
            && a.Steps == b.Steps
            && a.Visited == b.Visited
            && a.MaxFrontier == b.MaxFrontier;
    }


    // ================= HIỂN THỊ KẾT QUẢ =================

    static void Group(
        string title,
        char[,] g,
        (int r, int c) s,
        (int r, int c) e,
        bool withRecursive)
    {
        var items = new List<BenchItem>
        {
            new BenchItem
            {
                Name = "BFS",
                Action = () => Solver.Bfs(g, s, e)
            },

            new BenchItem
            {
                Name = "DFS-Stack",
                Action = () => Solver.DfsIterative(g, s, e)
            }
        };

        if (withRecursive)
        {
            items.Add(new BenchItem
            {
                Name = "DFS-Rec",
                Action = () => Solver.DfsRecursive(g, s, e)
            });
        }


        // 1. Warm-up từng thuật toán
        foreach (var item in items)
        {
            Warmup(item.Action);
        }


        // 2. Calibration: xác định số lần lặp phù hợp
        foreach (var item in items)
        {
            item.Iterations = Calibrate(item.Action);
        }


        // 3. Đo theo batch, luân phiên thứ tự thuật toán
        for (int batch = 0; batch < BatchCount; batch++)
        {
            for (int offset = 0; offset < items.Count; offset++)
            {
                // Thay đổi thuật toán được đo đầu tiên
                int index = (batch + offset) % items.Count;

                var item = items[index];

                item.Times[batch] = MeasureBatch(
                    item.Action,
                    item.Iterations,
                    out item.LastResult
                );
            }
        }


        // 4. Kiểm tra tính nhất quán
        bool consistent = true;

        foreach (var item in items)
        {
            var check = item.Action();

            if (!SameResult(item.LastResult, check))
            {
                consistent = false;
            }
        }


        // 5. Hiển thị bảng
        UI.Sub(title);

        int[] w =
        {
            12, 9, 10, 11, 11, 12, 12, 12
        };

        string[] head =
        {
            "Thuật toán",
            "Tìm thấy",
            "Số bước",
            "Ô duyệt",
            "Frontier",
            "Median",
            "Average",
            "SD"
        };

        UI.W("  ");

        for (int i = 0; i < head.Length; i++)
        {
            UI.W(
                i == 0
                    ? head[i].PadRight(w[i])
                    : head[i].PadLeft(w[i]),
                ConsoleColor.White
            );
        }

        Console.WriteLine();

        UI.WL(
            "  " + new string('─', w.Sum()),
            ConsoleColor.DarkGray
        );


        int bestSteps = items
            .Where(x => x.LastResult.Found)
            .Select(x => x.LastResult.Steps)
            .DefaultIfEmpty(-1)
            .Min();


        foreach (var item in items)
        {
            var r = item.LastResult;

            double[] sorted = (double[])item.Times.Clone();
            Array.Sort(sorted);

            double median = Median(sorted);
            double average = sorted.Average();
            double sd = StandardDeviation(sorted);
            double iqr = Percentile(sorted, 0.75)
                       - Percentile(sorted, 0.25);

            UI.W("  ");

            UI.W(
                item.Name.PadRight(w[0]),
                AlgoColor(item.Name)
            );

            UI.W(
                (r.Found ? "Có" : "Không").PadLeft(w[1])
            );

            UI.W(
                (r.Found ? r.Steps.ToString("N0") : "-")
                    .PadLeft(w[2]),
                r.Found && r.Steps == bestSteps
                    ? ConsoleColor.Green
                    : (ConsoleColor?)null
            );

            UI.W(r.Visited.ToString("N0").PadLeft(w[3]));

            UI.W(r.MaxFrontier.ToString("N0").PadLeft(w[4]));

            UI.W(median.ToString("F4").PadLeft(w[5]));

            UI.W(average.ToString("F4").PadLeft(w[6]));

            UI.W(sd.ToString("F4").PadLeft(w[7]));

            Console.WriteLine();

            UI.WL(
                $"      IQR: {iqr:F4} ms | Min: {sorted[0]:F4} ms | Max: {sorted[sorted.Length - 1]:F4} ms | {item.Iterations:N0} lần/batch",
                ConsoleColor.DarkGray
            );
        }


        if (!consistent)
        {
            UI.WL(
                "  CẢNH BÁO: Kết quả thuật toán không nhất quán!",
                ConsoleColor.Red
            );
        }
    }
}
