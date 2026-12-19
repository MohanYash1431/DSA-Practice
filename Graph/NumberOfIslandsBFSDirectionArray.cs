public class NumberOfIslandsBFSDirectionArray
{
    public int NumIslands(char[][] grid)
    {
        if (grid == null || grid.Length == 0)
            return 0;

        int n = grid.Length;
        int m = grid[0].Length;

        int count = 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (grid[i][j] == '1')
                {
                    count++;
                    DFS(i, j, grid);
                }
            }
        }

        return count;
    }

    private void DFS(int r, int c, char[][] grid)
    {
        int n = grid.Length;
        int m = grid[0].Length;

        // Mark visited
        grid[r][c] = '0';

        // Direction arrays
        int[] dr = { 1, -1, 0, 0 };
        int[] dc = { 0, 0, 1, -1 };

        // Explore all four directions
        for (int k = 0; k < 4; k++)
        {
            int nr = r + dr[k];
            int nc = c + dc[k];

            // Check valid neighbor
            if (nr >= 0 && nc >= 0 &&
                nr < n && nc < m &&
                grid[nr][nc] == '1')
            {
                DFS(nr, nc, grid);
            }
        }
    }
}