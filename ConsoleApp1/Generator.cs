using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
public static class Generator
{
    // Mê cung "hoàn hảo" (chỉ một đường giữa hai ô bất kỳ), sinh bằng DFS backtracker. R, C phải lẻ.

    public static char[,] Perfect(int R, int C, int seed)
    {
        // Kiểm tra kích thước đầu vào
        if (R < 3 || C < 3)
            throw new ArgumentException(
                "Kích thước mê cung phải lớn hơn hoặc bằng 3."
            );

        if (R % 2 == 0 || C % 2 == 0)
            throw new ArgumentException(
                "Kích thước hàng và cột phải là số lẻ."
            );

        var rnd = new Random(seed);
        var g = new char[R, C];

        for (int r = 0; r < R; r++)
            for (int c = 0; c < C; c++)
                g[r, c] = '#';

        var dirs = new (int dr, int dc)[]
        {
        (-2, 0), (2, 0), (0, -2), (0, 2)
        };

        var st = new Stack<(int r, int c)>();

        g[1, 1] = '.';
        st.Push((1, 1));

        while (st.Count > 0)
        {
            var (r, c) = st.Peek();
            var opts = new List<(int dr, int dc)>();

            foreach (var d in dirs)
            {
                int nr = r + d.dr;
                int nc = c + d.dc;

                if (nr > 0 && nc > 0 &&
                    nr < R - 1 && nc < C - 1 &&
                    g[nr, nc] == '#')
                {
                    opts.Add(d);
                }
            }

            if (opts.Count == 0)
            {
                st.Pop();
                continue;
            }

            var pick = opts[rnd.Next(opts.Count)];

            g[r + pick.dr / 2, c + pick.dc / 2] = '.';
            g[r + pick.dr, c + pick.dc] = '.';

            st.Push((r + pick.dr, c + pick.dc));
        }

        return g;
    }


    // Mỗi ô là tường với xác suất p.

    public static char[,] RandomWalls(int R, int C, double p, int seed)
    {
        // Kiểm tra kích thước
        if (R <= 0 || C <= 0)
            throw new ArgumentException(
                "Số hàng và số cột phải lớn hơn 0."
            );

        // Kiểm tra xác suất tạo tường
        if (double.IsNaN(p) || double.IsInfinity(p) || p < 0 || p > 1)
            throw new ArgumentException(
                "Xác suất tạo tường phải nằm trong khoảng [0, 1]."
            );

        var rnd = new Random(seed);
        var g = new char[R, C];

        for (int r = 0; r < R; r++)
        {
            for (int c = 0; c < C; c++)
            {
                g[r, c] = rnd.NextDouble() < p ? '#' : '.';
            }
        }

        // Đảm bảo điểm đầu và điểm cuối luôn là đường đi
        g[0, 0] = '.';
        g[R - 1, C - 1] = '.';

        return g;
    }


    public static char[,] Empty(int R, int C)
    {
        var g = new char[R, C];
        for (int r = 0; r < R; r++) for (int c = 0; c < C; c++) g[r, c] = '.';
        return g;
    }
}