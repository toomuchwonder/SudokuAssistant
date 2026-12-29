namespace SudokuAssistant.Server.Models
{
    public class SudokuRequest
    {
        public int[][] Board { get; set; } = Array.Empty<int[]>();
    }
}
