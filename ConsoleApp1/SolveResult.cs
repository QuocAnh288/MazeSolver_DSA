using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
namespace MazeSolver
{
    public class SolveResult
    {
        public string Name = "";
        public bool Found;
        public int Steps;        // số bước của đường đi; -1 nếu không có đường
        public int Visited;      // số ô đã được xử lý
        public int MaxFrontier;  // kích thước lớn nhất của Queue/Stack (hoặc độ sâu lớn nhất với DFS đệ quy)
        public double Ms;
        public List<(int r, int c)> Path = new List<(int r, int c)>();
        public bool[,] Seen = new bool[0, 0];   // các ô đã thăm (để tô màu khi vẽ)
    }
}
