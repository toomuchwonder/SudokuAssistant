using SudokuAssistant.Data.Models;

namespace SudokuAssistant.Data.Tests.Tests;

[TestClass]
public class PuzzleDataTests
{
    [TestMethod]
    public void NewPuzzleHasEmptyDefaults()
    {
        var puzzle = new PuzzleData();

        Assert.AreEqual(0, puzzle.Id);
        Assert.AreEqual(string.Empty, puzzle.Signature);
        Assert.IsNotNull(puzzle.CellData);
        Assert.AreEqual(0, puzzle.CellData.Count);
    }

    [TestMethod]
    public void CellCollectionsAreIndependentBetweenPuzzles()
    {
        var first = new PuzzleData();
        var second = new PuzzleData();
        var cell = new CellData(2, 4, 7);

        first.CellData.Add(cell);

        Assert.AreEqual(1, first.CellData.Count);
        Assert.Contains(cell, first.CellData);
        Assert.AreEqual(0, second.CellData.Count);
    }

    [TestMethod]
    public void PropertiesCanBeAssigned()
    {
        var cells = new List<CellData> { new(1, 3, 4), new(5, 8, 9) };
        var puzzle = new PuzzleData
        {
            Id = 42,
            Signature = "puzzle-signature",
            CellData = cells
        };

        Assert.AreEqual(42, puzzle.Id);
        Assert.AreEqual("puzzle-signature", puzzle.Signature);
        Assert.AreSame(cells, puzzle.CellData);
        Assert.AreEqual(2, puzzle.CellData.Count);
    }
}
