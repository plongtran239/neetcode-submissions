public class Solution {
    public int NumIslands(char[][] grid) {
        if (grid == null || grid.Length == 0) return 0;

        int rows = grid.Length;
        int cols = grid[0].Length;

        var visited = new bool[rows, cols];
        int count = 0;

        for (int r = 0; r < rows; r++) {
            for (int c = 0; c < cols; c++) {
                // Chỉ bắt đầu DFS nếu là đất liền ('1') VÀ chưa thăm
                if (grid[r][c] == '1' && !visited[r, c]) {
                    count++;
                    dfs(grid, visited, r, c);
                }
            }
        }

        return count;
    }

    private void dfs(char[][] grid, bool[,] visited, int r, int c) {
        int rows = grid.Length;
        int cols = grid[0].Length;

        // 1. SỬA: Kiểm tra biên dùng >= 
        if (r < 0 || c < 0 || r >= rows || c >= cols) return;

        // 2. SỬA: Dùng || (HOẶC). Dừng nếu là nước HOẶC đã thăm
        if (grid[r][c] == '0' || visited[r, c]) return;

        // 3. SỬA: Đánh dấu ô này đã thăm (Rất quan trọng!)
        visited[r, c] = true;

        // Đệ quy 4 hướng
        dfs(grid, visited, r + 1, c); 
        dfs(grid, visited, r - 1, c); 
        dfs(grid, visited, r, c + 1); 
        dfs(grid, visited, r, c - 1); 
    }
}