using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Tests
{
    [TestClass]
    public class SudokuVerifierTests
    {
        [TestMethod]
        public void VerifySuccessAllZeros()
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

            Services.SudokuVerifier sut = new();

            var result = sut.VerifyPuzzle(puzzle);
            Assert.IsTrue(result.verfied);
            Assert.IsNotNull(result.problemCells);
            Assert.IsEmpty(result.problemCells);
        }

        [TestMethod]
        public void VerifySuccessComplete()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        [TestMethod]
        public void VerifySuccess1()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        [TestMethod]
        public void VerifySuccess2()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        [TestMethod]
        public void VerifySuccessExtraHard()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        // https://www.sudokuwiki.org/Getting_Started

        [TestMethod]
        public void VerifySuccessLastRemainingCellInABox()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        [TestMethod]
        public void VerifySuccessLastRemainingCellInARow()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        [TestMethod]
        public void VerifySuccessPinned()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        [TestMethod]
        public void VerifySuccessLastPossibleNumber()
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

            Services.SudokuVerifier sut = new();

            Assert.IsTrue(sut.VerifyPuzzle(puzzle).verfied);
        }

        [TestMethod]
        public void VerifyFailTwoNumbersInRow()
        {
            int[,] inputCells = {
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 3, 0, 0, 0, 0, 3, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuVerifier sut = new();

            var result = sut.VerifyPuzzle(puzzle);
            Assert.IsFalse(result.verfied);
            Assert.IsNotNull(result.problemCells);
            Assert.HasCount(2, result.problemCells);
        }

        [TestMethod]
        public void VerifyFailTwoNumbersInColumn()
        {
            int[,] inputCells = {
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 6, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 6, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuVerifier sut = new();

            var result = sut.VerifyPuzzle(puzzle);
            Assert.IsFalse(result.verfied);
            Assert.IsNotNull(result.problemCells);
            Assert.HasCount(2, result.problemCells);
        }

        [TestMethod]
        public void VerifyFailTwoNumbersInSquare()
        {
            int[,] inputCells = {
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 6, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 4, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 4, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            };

            ISudokuPuzzle puzzle = new SudokuPuzzle(inputCells);

            Services.SudokuVerifier sut = new();

            var result = sut.VerifyPuzzle(puzzle);
            Assert.IsFalse(result.verfied);
            Assert.IsNotNull(result.problemCells);
            Assert.HasCount(2, result.problemCells);
        }
    }
}
