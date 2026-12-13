using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
public static class MazeIO
{
    // '#' tường, '.' đường đi, 'S' bắt đầu, 'E' đích, 'X' bắt đầu trùng đích.
    public static (char[,] g, (int r, int c) s, (int r, int c) e) Parse(string[] lines)
    {
        int R = lines.Length, C = lines.Max(l => l.Length);
        var g = new char[R, C];
        (int r, int c) s = (-1, -1), e = (-1, -1);
        for (int r = 0; r < R; r++)
            for (int c = 0; c < C; c++)
            {
                char ch = c < lines[r].Length ? lines[r][c] : '#';
                if (ch == 'S') { s = (r, c); ch = '.'; }
                else if (ch == 'E') { e = (r, c); ch = '.'; }
                else if (ch == 'X') { s = (r, c); e = (r, c); ch = '.'; }
                g[r, c] = ch;
            }
        return (g, s, e);
    }
}