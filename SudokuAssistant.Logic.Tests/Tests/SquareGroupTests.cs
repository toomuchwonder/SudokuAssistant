using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;
using SudokuAssistant.Logic.Services;

namespace SudokuAssistant.Logic.Tests;

[TestClass]
public class SquareGroupTests
{
    [TestMethod]
    public void ContainsCell()
    {
        RectangularCellGroup group = new SquareGroup(1, 1);

        ICell cellInSquare = new Cell(3, 5);
        Assert.IsTrue(group.ContainsCell(cellInSquare));

        ICell cellOutOfSquareLeft = new Cell(2, 5);
        Assert.IsFalse(group.ContainsCell(cellOutOfSquareLeft));

        ICell cellOutOfSquareAbove = new Cell(3, 2);
        Assert.IsFalse(group.ContainsCell(cellOutOfSquareAbove));
    }
}
