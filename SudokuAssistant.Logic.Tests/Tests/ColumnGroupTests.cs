using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;
using SudokuAssistant.Logic.Services;

namespace SudokuAssistant.Logic.Tests;

[TestClass]
public class ColumnGroupTests
{
    [TestMethod]
    public void ContainsCell()
    {
        ICellGroup group = new ColumnGroup(7);

        ICell cellInColumn = new Cell(7, 4);
        Assert.IsTrue(group.ContainsCell(cellInColumn));

        ICell cellOutOfColumn = new Cell(5, 4);
        Assert.IsFalse(group.ContainsCell(cellOutOfColumn));
    }
}
