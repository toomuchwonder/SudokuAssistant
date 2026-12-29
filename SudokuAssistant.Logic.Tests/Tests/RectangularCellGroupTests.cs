using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;
using SudokuAssistant.Logic.Services;

namespace SudokuAssistant.Logic.Tests;

[TestClass]
public class RectangularCellGroupTests : Helpers.CellGroupTestBase
{
    [TestMethod]
    [DataRow(1, 0, 0, 0)]
    [DataRow(0, 0, 1, 0)]
    [DataRow(0, 8, 0, 8)]
    public void ConstructorThrows(int startColumn, int endColumn, int startRow, int endRow)
    {
        Assert.Throws<InvalidDataException>(() => new RectangularCellGroup(startColumn, endColumn, startRow, endRow));
    }

    [TestMethod]
    [DataRow(0, 0, 0, 8)]
    [DataRow(0, 8, 0, 0)]
    [DataRow(3, 5, 6, 8)]
    public void ConstructorDoeesntThrow(int startColumn, int endColumn, int startRow, int endRow)
    {
        new RectangularCellGroup(startColumn, endColumn, startRow, endRow);
    }

    [TestMethod]
    public void GetIncludedCellsOneRow()
    {
        ICell[,] cells = CreateCells();

        RectangularCellGroup group = new RectangularCellGroup(0, 8, 0 , 0);

        ICell[] includedCells = group.GetIncludedCells(cells);
      
        Assert.IsEmpty(includedCells.Where(c => c.RowIndex != 0));
    }

    [TestMethod]
    public void GetIncludedCellsOneColumn()
    {
        ICell[,] cells = CreateCells();

        RectangularCellGroup group = new RectangularCellGroup(2, 2, 0, 8);

        ICell[] includedCells = group.GetIncludedCells(cells);

        Assert.IsEmpty(includedCells.Where(c => c.ColumnIndex != 2));
    }

    [TestMethod]
    public void ContainsCellOneColumn()
    {
        RectangularCellGroup group = new RectangularCellGroup(0, 0, 0, 8);

        ICell cellInColumn = new Cell(0, 4);
        Assert.IsTrue(group.ContainsCell(cellInColumn));

        ICell cellOutOfColumn = new Cell(5, 4);
        Assert.IsFalse(group.ContainsCell(cellOutOfColumn));
    }

    [TestMethod]
    public void ContainsCellOneRow()
    {
        RectangularCellGroup group = new RectangularCellGroup(0, 8, 2, 2);

        ICell cellInRow = new Cell(7, 2);
        Assert.IsTrue(group.ContainsCell(cellInRow));

        ICell cellOutOfRow = new Cell(3, 5);
        Assert.IsFalse(group.ContainsCell(cellOutOfRow));
    }

    // ContainsCell
}
