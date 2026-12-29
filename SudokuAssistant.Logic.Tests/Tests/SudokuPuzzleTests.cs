using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Tests
{
    [TestClass]
    public class SudokuPuzzleTests
    {
        [TestMethod]
        public void IsSolved_ReturnsTrue_WhenPuzzleIsSolved()
        {
            int[,] inputCells = {
                { 1, 9 ,3, 4, 2, 7, 5, 6, 8 },
                { 8, 6, 7, 9, 1, 5, 3, 4, 2 },
                { 5, 2, 4, 6, 8, 3, 1, 9, 7 },
                { 3, 5, 8, 7, 6, 4, 2, 1, 9 },
                { 6, 1, 2, 5, 9, 8, 7, 3, 4 },
                { 7, 4, 9, 1, 3, 2, 6, 8, 5 },
                { 4, 3, 5, 8, 7, 1, 9, 2, 6 },
                { 9, 8, 1, 2, 5, 6, 4, 7, 3 },
                { 2, 7, 6, 3, 4, 9, 8, 5, 1 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Assert.IsTrue(puzzle.IsSolved);
        }

        [TestMethod]
        public void IsSolved_ReturnsFalse_WhenPuzzleIsNotSolved()
        {
            int[,] inputCells = {
                { 0, 9 ,3, 4, 2, 7, 5, 0, 0 },
                { 0, 0, 7, 0, 1, 5, 3, 0, 0 },
                { 0, 2, 4, 6, 8, 0, 0, 0, 7 },
                { 3, 0, 0, 7, 6, 0, 2, 1, 9 },
                { 6, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 1, 3, 0, 0, 0, 0 },
                { 4, 0, 5, 8, 0, 0, 9, 2, 6 },
                { 0, 0, 1, 2, 0, 6, 0, 7, 3 },
                { 0, 7, 0, 0, 0, 9, 8, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Assert.IsFalse(puzzle.IsSolved);
        }

        [TestMethod]
        public void IsSolved_ReturnsFalse_WhenPuzzleIsNotInitialized()
        {
            ISudokuPuzzle puzzle = new SudokuPuzzle();

            Assert.IsFalse(puzzle.IsSolved);
        }
    }
}
