using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Tests
{
    [TestClass]
    public sealed class SudokuSolverTests
    {
        [TestMethod]
        public void CantSolveAllZeros()
        {
            int[,] inputCells = {
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);
            Services.SudokuSolver sut = new();

            Assert.IsFalse(sut.SolvePuzzle(puzzle));
            Assert.IsFalse(puzzle.IsSolved);
        }

        [TestMethod]
        public void CantSolveComplete()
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

            Services.SudokuSolver sut = new();

            Assert.IsFalse(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }


        [TestMethod]
        public void CanSolve1()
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

            Services.SudokuSolver sut = new();

            Assert.IsTrue(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }

        [TestMethod]
        public void CanSolve2()
        {
            int[,] inputCells = {
                { 0, 6, 0, 3, 0, 8, 1, 0, 0 },
                { 5, 8, 1, 0, 0, 9, 6, 0, 0 },
                { 0, 0, 3, 5, 0, 0, 0, 0, 0 },
                { 0, 9, 0, 8, 0, 2, 0, 0, 0 },
                { 0, 0, 0, 7, 4, 5, 9, 3, 6 },
                { 3, 5, 0, 0, 0, 6, 8, 0, 4 },
                { 1, 3, 5, 0, 0, 0, 0, 0, 0 },
                { 7, 0, 8, 6, 1, 3, 4, 0, 0 },
                { 9, 4, 0, 0, 0, 7, 3, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            Assert.IsTrue(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }

        [TestMethod]
        public void CanSolveExtraHard()
        {
            int[,] inputCells = {
                { 0, 0, 0, 0, 1, 3, 0, 0, 0 },
                { 0, 0, 0, 6, 8, 0, 0, 0, 2 },
                { 0, 0, 6, 0, 0, 0, 0, 0, 0 },
                { 2, 0, 0, 4, 7, 0, 0, 0, 5 },
                { 4, 0, 0, 0, 0, 8, 0, 0, 0 },
                { 0, 0, 5, 0, 6, 0, 0, 3, 0 },
                { 0, 0, 0, 3, 0, 5, 0, 2, 6 },
                { 0, 0, 3, 0, 0, 0, 8, 0, 1 },
                { 0, 0, 0, 0, 0, 0, 4, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            Assert.IsTrue(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }

        // https://www.sudokuwiki.org/Getting_Started

        [TestMethod]
        public void CanSolveLastRemainingCellInABox()
        {
            int[,] inputCells = {
                { 2, 0, 0, 0, 7, 0, 0, 3, 8 },
                { 0, 0, 0, 0, 0, 6, 0, 7, 0 },
                { 3, 0, 0, 0, 4, 0, 6, 0, 0 },
                { 0, 0, 8, 0, 2, 0, 7, 0, 0 },
                { 1, 0, 0, 0, 0, 0, 0, 0, 6 },
                { 0, 0, 7, 0, 3, 0, 4, 0, 0 },
                { 0, 0, 0, 0, 8, 0, 0, 0, 9 },
                { 0, 6, 0, 4, 0, 0, 0, 0, 0 },
                { 9, 1, 0, 0, 6, 0, 0, 0, 2 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            Assert.IsTrue(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }

        [TestMethod]
        public void CanSolveLastRemainingCellInARow()
        {
            int[,] inputCells = {
                { 2, 0, 0, 0, 7, 0, 0, 3, 8 },
                { 0, 0, 0, 0, 0, 6, 0, 7, 0 },
                { 3, 0, 0, 0, 4, 0, 6, 0, 0 },
                { 0, 0, 8, 0, 2, 0, 7, 0, 0 },
                { 1, 0, 0, 0, 0, 0, 0, 0, 6 },
                { 0, 0, 7, 0, 3, 0, 4, 0, 0 },
                { 0, 0, 0, 0, 8, 0, 0, 0, 9 },
                { 8, 6, 0, 4, 0, 0, 0, 0, 0 },
                { 9, 1, 0, 0, 6, 0, 0, 0, 2 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            Assert.IsTrue(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }

        [TestMethod]
        public void CanSolvePinned()
        {
            int[,] inputCells = {
                { 2, 4, 0, 0, 7, 0, 0, 3, 8 },
                { 0, 0, 0, 0, 0, 6, 0, 7, 0 },
                { 3, 0, 0, 0, 4, 0, 6, 0, 0 },
                { 0, 0, 8, 0, 2, 0, 7, 0, 0 },
                { 1, 0, 0, 0, 0, 0, 0, 0, 6 },
                { 0, 0, 7, 0, 3, 0, 4, 0, 0 },
                { 0, 0, 0, 0, 8, 0, 0, 0, 9 },
                { 8, 6, 0, 4, 0, 0, 0, 0, 0 },
                { 9, 1, 0, 0, 6, 0, 0, 0, 2 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            ICell? cell = sut.SolveCell(puzzle);

            Assert.IsNotNull(cell);
            Assert.IsTrue(cell.IsSolved);
            Assert.IsTrue(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }

        [TestMethod]
        public void CanSolveLastPossibleNumber()
        {
            int[,] inputCells = {
                { 2, 4, 0, 0, 7, 0, 0, 3, 8 },
                { 5, 0, 0, 0, 0, 6, 0, 7, 0 },
                { 3, 0, 0, 0, 4, 0, 6, 0, 0 },
                { 0, 0, 8, 0, 2, 0, 7, 0, 0 },
                { 1, 0, 0, 0, 0, 0, 0, 0, 6 },
                { 0, 0, 7, 0, 3, 0, 4, 0, 0 },
                { 0, 0, 0, 0, 8, 0, 0, 0, 9 },
                { 8, 6, 0, 4, 0, 0, 0, 0, 0 },
                { 9, 1, 0, 0, 6, 0, 0, 4, 2 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            ICell? cell = sut.SolveCell(puzzle);

            Assert.IsNotNull(cell);
            Assert.IsTrue(cell.IsSolved);
            Assert.IsTrue(sut.SolvePuzzle(puzzle));
            Assert.IsTrue(puzzle.IsSolved);
        }

        [TestMethod]
        public void CantHintAllZeros()
        {
            int[,] inputCells = {
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            var result = sut.Hint(puzzle);

            Assert.IsFalse(result.hinted);
            Assert.IsNull(result.cellPosition);
        }

        [TestMethod]
        public void CanHintTopRow()
        {
            int[,] inputCells = {
                { 1, 2, 3, 4, 0, 6, 7, 8, 9 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            var result = sut.Hint(puzzle);

            Assert.IsTrue(result.hinted);
            Assert.AreEqual(new CellPosition() {  Column = 4, Row = 0 }, result.cellPosition);
        }


        [TestMethod]
        public void CanHintLastPossibleNumber()
        {
            int[,] inputCells = {
                { 2, 4, 0, 0, 7, 0, 0, 3, 8 },
                { 5, 0, 0, 0, 0, 6, 0, 7, 0 },
                { 3, 0, 0, 0, 4, 0, 6, 0, 0 },
                { 0, 0, 8, 0, 2, 0, 7, 0, 0 },
                { 1, 0, 0, 0, 0, 0, 0, 0, 6 },
                { 0, 0, 7, 0, 3, 0, 4, 0, 0 },
                { 0, 0, 0, 0, 8, 0, 0, 0, 9 },
                { 8, 6, 0, 4, 0, 0, 0, 0, 0 },
                { 9, 1, 0, 0, 6, 0, 0, 4, 2 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            var result = sut.Hint(puzzle);

            Assert.IsTrue(result.hinted);
            Assert.AreEqual(new CellPosition() { Column = 0, Row = 5 }, result.cellPosition);
        }


        [TestMethod]
        public void CantHintAllOnesButOne()
        {
            int[,] inputCells = {
                { 1, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 1, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 1, 0, 0 },
                { 0, 1, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 1, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 1, 0 },
                { 0, 0, 1, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 1, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuSolver sut = new();

            var result = sut.Hint(puzzle);

            Assert.IsTrue(result.hinted);
            Assert.AreEqual(new CellPosition() { Column = 8, Row = 8 }, result.cellPosition);
        }
    }
}
