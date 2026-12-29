using Microsoft.AspNetCore.Mvc;
using SudokuAssistant.Server.Models;
using SudokuAssistant.Server.Services;
using System.Data.Common;

namespace SudokuAssistant.Server.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SudokuController : ControllerBase
    {
        private readonly ISudokuService _sudokuService;

        public SudokuController(ISudokuService sudokuService)
        {
            _sudokuService = sudokuService ?? throw new ArgumentNullException(nameof(sudokuService));
        }

        [HttpPost("solve")]
        public IActionResult Solve([FromBody] SudokuRequest request)
        {
            ValidateBoard(request?.Board);

            (bool solved, int[][] board) result = _sudokuService.Solve(request.Board);
            
            return Ok(new
            {
                solved = result.solved,
                solvedBoard = result.board,
                message = result.solved ? "Nailed it!" : "This uncrackable!"
            });
        }

        [HttpPost("check")]
        public IActionResult Check([FromBody] SudokuRequest request)
        {
            ValidateBoard(request?.Board);

            var result = _sudokuService.Check(request.Board);

            return Ok(new
            {
                verified = result.verfied,
                problemCells = result.problemCells,
                message = result.verfied ? "Fine!" : "Bad!"
            });
        }

        [HttpPost("save")]
        public async Task<IActionResult> Save([FromBody] SudokuRequest request)
        {
            ValidateBoard(request?.Board);

            bool result = await _sudokuService.Save(request.Board);

            return Ok(new
            {
                saved = result,
                message = result ? "Saved" : "Unsaved"
            });
        }


        [HttpPost("loadRandom")]
        public async Task<IActionResult> LoadRandom([FromBody] SudokuRequest request)
        {
            ValidateBoard(request?.Board);

            (bool loaded, int[][] board) result = await _sudokuService.LoadRandom(request.Board);

            return Ok(new
            {
                loaded = result.loaded,
                loadedBoard = result.board,
                message = result.loaded ? "Loaded" : "Unloaded"
            });
        }


        [HttpPost("hint")]
        public async Task<IActionResult> Hint([FromBody] SudokuRequest request)
        {
            ValidateBoard(request?.Board);

            var result = _sudokuService.Hint(request.Board);

            return Ok(new
            {
                hinted = result.hinted,
                cellPosition = result.cellPosition,
                message = result.hinted ? "Hinted" : "Unhinted"
            });
        }

        private void ValidateBoard(int[][]? board)
        {
            // Basic 9x9 validation
            if (board == null || board.Length != 9 || board.Any(r => r.Length != 9))
            {
                throw new ArgumentException("Invalid 9x9 grid format.");
            }
        }
    }
}
