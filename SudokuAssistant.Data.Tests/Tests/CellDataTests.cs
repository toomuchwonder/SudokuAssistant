using SudokuAssistant.Data.Models;

namespace SudokuAssistant.Data.Tests.Tests;

[TestClass]
public class CellDataTests
{
    [TestMethod]
    [DataRow(0, 0, 1)]
    [DataRow(8, 8, 9)]
    [DataRow(2, 7, 0)]
    [DataRow(7, 2, 5)]
    public void ConstructorStoresColumnRowAndValue(int column, int row, int value)
    {
        var cell = new CellData(column, row, value);

        Assert.AreEqual(column, cell.ColumnIndex);
        Assert.AreEqual(row, cell.RowIndex);
        Assert.AreEqual(value, cell.Value);
        Assert.AreEqual(0, cell.Id);
    }

    [TestMethod]
    public void PropertiesCanBeUpdated()
    {
        var cell = new CellData(0, 0, 0)
        {
            Id = 12,
            ColumnIndex = 3,
            RowIndex = 6,
            Value = 8
        };

        Assert.AreEqual(12, cell.Id);
        Assert.AreEqual(3, cell.ColumnIndex);
        Assert.AreEqual(6, cell.RowIndex);
        Assert.AreEqual(8, cell.Value);
    }
}
