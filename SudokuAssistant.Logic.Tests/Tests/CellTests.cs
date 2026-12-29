using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Tests;

[TestClass]
public class CellTests
{
    [TestMethod]
    [DataRow(0, 0)]
    [DataRow(0, 8)]
    [DataRow(8, 0)]
    [DataRow(8, 8)]
    [DataRow(4, 6)]
    public void ColumnIndexAndRowIndex(int columnIndex, int rowIndex)
    {
        ICell cell = new Cell(columnIndex, rowIndex);

        Assert.AreEqual(columnIndex, cell.ColumnIndex);
        Assert.AreEqual(rowIndex, cell.RowIndex);
    }

    [TestMethod]
    public void PossibleValuesInitalised()
    {
        ICell cell = new Cell(0, 0);

        for (int valueToCheck = 1; valueToCheck <= 9; ++valueToCheck)
        {
            Assert.Contains(valueToCheck, cell.PossibleValues);
        }
    }

    [TestMethod]
    [DataRow(new int[] { 1 })]
    [DataRow(new int[] { 5, 6 })]
    [DataRow(new int[] { 9 })]
    [DataRow(new int[] { 1, 2, 3, 4, 5, 6, 7, 8 })]
    [DataRow(new int[] { 2, 3, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 4, 5, 6, 7, 8, 9 })]
    public void RemovePossibleValues(int[] valuesToRemove)
    {
        ICell cell = new Cell(0, 0);

        foreach (int valueToRemove in valuesToRemove)
        {
            cell.RemovePossibleValue(valueToRemove);
        }

        for (int valueToCheck = 1; valueToCheck <= 8; ++valueToCheck)
        {
            if (!valuesToRemove.Contains(valueToCheck))
            { 
                Assert.Contains(valueToCheck, cell.PossibleValues);
            }
            else 
            {
                Assert.DoesNotContain(valueToCheck, cell.PossibleValues);
            }
        }
    }

    [TestMethod]
    [DataRow(0)]
    [DataRow(10)]
    [DataRow(11)]
    [DataRow(1000)]
    public void RemovePossibleValueNotPresebtThrows(int valueToRemove)
    {
        ICell cell = new Cell(0, 0);

        Assert.Throws<InvalidOperationException>(() => cell.RemovePossibleValue(valueToRemove));
    }

    [TestMethod]
    [DataRow(1)]
    [DataRow(3)]
    [DataRow(9)]
    public void RemovePossibleValueTwiceThrows(int valueToRemove)
    {
        ICell cell = new Cell(0, 0);

        cell.RemovePossibleValue(valueToRemove);
        Assert.Throws<InvalidOperationException>(() => cell.RemovePossibleValue(valueToRemove));
    }


    [TestMethod]
    [DataRow(new int[] { 1, 2, 3, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 2, 3, 4, 5, 6, 7, 8, 9, 1 })]
    [DataRow(new int[] { 1, 2, 4, 5, 6, 7, 8, 9, 3 })]
    public void RemovePossibleValueAllValuesThrowsForLast(int[] valuesToRemove)
    {
        ICell cell = new Cell(0, 0);

        foreach (int valueToRemove in valuesToRemove.Take(valuesToRemove.Count() - 1))
        {
            cell.RemovePossibleValue(valueToRemove);
        }

        Assert.Throws<InvalidOperationException>(() => cell.RemovePossibleValue(valuesToRemove.Last()));
    }

    [TestMethod]
    [DataRow(new int[] { })]
    [DataRow(new int[] { 3, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 3, 4, 5, 6, 7  })]
    public void IsSolvedFalseRemoveSomeValues(int[] valuesToRemove)
    {
        ICell cell = new Cell(0, 0);

        foreach (int valueToRemove in valuesToRemove)
        {
            cell.RemovePossibleValue(valueToRemove);
        }

        Assert.IsFalse(cell.IsSolved);
    }

    [TestMethod]
    [DataRow(new int[] { 2, 3, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 3, 4, 5, 6, 7, 8 })]
    public void IsSolvedTrueRemoveAllValuesButOne(int[] valuesToRemove)
    {
        ICell cell = new Cell(0, 0);

        foreach (int valueToRemove in valuesToRemove)
        {
            cell.RemovePossibleValue(valueToRemove);
        }

        Assert.IsTrue(cell.IsSolved);
    }

    [TestMethod]
    [DataRow(new int[] { 3, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 4, 5, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 3, 4, 5, 6, 7 })]
    public void GetValueUnsolved(int[] valuesToRemove)
    {
        ICell cell = new Cell(0, 0);

        foreach (int valueToRemove in valuesToRemove)
        {
            cell.RemovePossibleValue(valueToRemove);
        }

        Assert.Throws<InvalidOperationException>(() => cell.Value);
    }

    [TestMethod]
    [DataRow(new int[] { 2, 3, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 4, 5, 6, 7, 8, 9 })]
    [DataRow(new int[] { 1, 2, 3, 4, 5, 6, 7, 8 })]
    public void GetValueSolved(int[] valuesToRemove)
    {
        ICell cell = new Cell(0, 0);

        foreach (int valueToRemove in valuesToRemove)
        {
            cell.RemovePossibleValue(valueToRemove);
        }

        Assert.DoesNotContain(cell.Value, valuesToRemove);
    }

    // Value get / set
}
