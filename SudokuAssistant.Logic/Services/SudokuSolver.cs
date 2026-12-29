using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    public class SudokuSolver : SudokuAnalyser, ISudokuSolver
    {
        /// <inheritdoc>/
        public bool SolvePuzzle(ISudokuPuzzle puzzle)
        {
            bool makingProgress = false;

            do
            {
                makingProgress = (SolveCell(puzzle) != null) 
                              || (ProgressGroup(puzzle).cellGroup != null);

                if (makingProgress)
                {
                    if (puzzle.IsSolved)
                    {
                        return true;
                    }
                }
            }
            while (makingProgress);

            return false;
        }

        /// <inheritdoc>/
        public (bool hinted, ICellPosition? cellPosition) Hint(ISudokuPuzzle puzzle)
        {
            var cellResult = SolveCell(puzzle);

            if (cellResult != null)
            {
                return (true, new CellPosition() { Column = cellResult.ColumnIndex, Row = cellResult.RowIndex });
            }

            var groupResult = ProgressGroup(puzzle);

            if (groupResult.cell != null)
            {
                return (true, new CellPosition() { Column = groupResult.cell.ColumnIndex, Row = groupResult.cell.RowIndex });
            }

            return (false, null);
        }

        /// <summary>
        /// Solves a single cell if one can be solved.
        /// </summary>
        /// <param name="puzzle">The puzzle to attempt to solve a cell in.</param>
        /// <returns>The cell that could be solved if one could, otherwise null</returns>
        public ICell? SolveCell(ISudokuPuzzle puzzle)
        {
            ICell? progressedCell = null;
            
            do
            {
                progressedCell = ProgressCell(puzzle);

                if (progressedCell?.IsSolved ?? false)
                {
                    System.Console.WriteLine($"({progressedCell.ColumnIndex}, {progressedCell.RowIndex}) - Solved Cell - {progressedCell.Value}");

                    return progressedCell;
                }
            }
            while (progressedCell != null);

            return null;
        }

        private ICell? ProgressCell(ISudokuPuzzle puzzle)
        {
            for (int columnIndex = 0; columnIndex < 9; ++columnIndex)
            {
                for (int rowIndex = 0; rowIndex < 9; ++rowIndex)
                {
                    ICell currentCell = puzzle.Cells[columnIndex, rowIndex];

                    if (!currentCell.IsSolved)
                    {
                        IList<ICellGroup> cellGroupsContainingThisCell = GetCellGroupsForCell(currentCell);
                        HashSet<Cell> otherCellGroupsInGroups = GetOtherCellGroupsInGroups(cellGroupsContainingThisCell, currentCell, puzzle);

                        foreach (Cell otherCell in otherCellGroupsInGroups)
                        {
                            if (otherCell.IsSolved)
                            {
                                if (currentCell.PossibleValues.Contains(otherCell.Value))
                                {
                                    currentCell.RemovePossibleValue(otherCell.Value);

                                    System.Console.WriteLine($"({columnIndex}, {rowIndex}) - Removed possible : {otherCell.Value}");

                                    return currentCell;
                                }
                            }
                        }
                    }
                }
            }

            return null;
        }

        private (ICell? cell, ICellGroup? cellGroup) ProgressGroup(ISudokuPuzzle puzzle)
        {
            foreach (ICellGroup cellGroup in CellGroups)
            {
                IList<ICell> cellsInGroup = GetCellsForGroup(cellGroup, puzzle);

                var missingNumbers = Constants.AllNumbers.Where(i => !cellsInGroup.Any(c => c.IsSolved && (c.Value == i)));

                foreach (int missingNumber in missingNumbers)
                {
                    // If it can only go in one place, set it there
                    IEnumerable<ICell> cellsThatCanHoldMissingValue = cellsInGroup.Where(c => c.PossibleValues.Contains(missingNumber));

                    if (cellsThatCanHoldMissingValue.Take(2).Count() == 1)
                    {
                        ICell cell = cellsThatCanHoldMissingValue.First();

                        cell.Value = missingNumber;

                        System.Console.WriteLine($"({cell.ColumnIndex}, {cell.RowIndex}) - Solved: Set to : {missingNumber}");

                        return (cell, cellGroup);
                    }
                }
            }

            return (null, null);
        }

        private IList<ICellGroup> GetCellGroupsForCell(ICell cell)
        {
            List<ICellGroup> cellGroupsForCell = [];

            foreach (ICellGroup cellGroup in CellGroups)
            {
                if (cellGroup.ContainsCell(cell))
                {
                    cellGroupsForCell.Add(cellGroup);
                }
            }

            return cellGroupsForCell;
        }

        private HashSet<Cell> GetOtherCellGroupsInGroups(IList<ICellGroup> cellGroupsContainingThisCell, ICell currentCell, ISudokuPuzzle puzzle)
        {
            HashSet<Cell> otherCells = [];

            foreach (ICellGroup cellGroup in cellGroupsContainingThisCell)
            {
                ICell[] cellsInThisSet = cellGroup.GetIncludedCells(puzzle.Cells);

                foreach (Cell cellInSet in cellsInThisSet)
                {
                    if ((cellInSet != currentCell) && !otherCells.Contains(cellInSet))
                    {
                        otherCells.Add(cellInSet);
                    }
                }
            }

            return otherCells;
        }

        private IList<ICell> GetCellsForGroup(ICellGroup cellGroup, ISudokuPuzzle puzzle)
        {
            List<ICell> cellsForCellGroup = [];

            foreach (ICell cell in puzzle.Cells)
            {
                if (cellGroup.ContainsCell(cell))
                {
                    cellsForCellGroup.Add(cell);
                }
            }

            return cellsForCellGroup;
        }
    }
}
