public class NumberOFIslandsBFSQueue
{
     public int NumIslands(char[][] grid)
    {
        if (grid == null || grid.Length == 0)
            return 0;

        int n = grid.Length;
        int m = grid[0].Length;

        int count = 0;

        int[] dr = {1, -1, 0, 0};
        int[] dc = {0, 0, 1, -1};

        for(int i = 0; i < n; i++)
        {
            for(int j = 0; j < m; j++)
            {
                if(grid[i][j] == '1')
                {
                    count++;

                    Queue<(int r, int c)> q = new();

                    grid[i][j] = '0';
                    q.Enqueue((i, j));

                    while(q.Count > 0)
                    {
                        var (r, c) = q.Dequeue();

                        for(int k = 0; k < 4; k++)
                        {
                            int nr = r + dr[k];
                            int nc = c + dc[k];

                            if(nr >= 0 && nc >= 0 && nr < n && nc < m && grid[nr][nc] == '1')
                            {
                                grid[nr][nc] = '0';
                                q.Enqueue((nr, nc));
                            }
                        }
                    }
                }
            }
        }

        return count;
    }
}