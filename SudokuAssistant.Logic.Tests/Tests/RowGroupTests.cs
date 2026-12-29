using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;
using SudokuAssistant.Logic.Services;

namespace SudokuAssistant.Logic.Tests;

[TestClass]
public class RowGroupTests
{
    [TestMethod]
    public void ContainsCell()
    {
        RectangularCellGroup group = new RowGroup(2);

        ICell cellInRow = new Cell(7, 2);
        Assert.IsTrue(group.ContainsCell(cellInRow));

        ICell cellOutOfRow = new Cell(3, 5);
        Assert.IsFalse(group.ContainsCell(cellOutOfRow));
    }
}
