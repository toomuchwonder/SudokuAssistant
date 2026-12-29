using SudokuAssistant.Logic.Interfaces;
using SudokuAssistant.Logic.Models;

namespace SudokuAssistant.Logic.Services
{
    /// <summary>
    /// Verifies that a puzzle is consistent, i.e. no cells conflict due to having two identical numbers in the same group.
    /// </summary>
    public class SudokuVerifier : SudokuAnalyser, ISudokuVerifier
    {
        /// <inheritdoc>/
        public (bool verfied, IEnumerable<ICellPosition> problemCells) VerifyPuzzle(ISudokuPuzzle puzzle)
        {
            IList<ICellPosition> problemCells = [];

            foreach (ICellGroup cellGroup in CellGroups)
            {
                var cellsInGroup = cellGroup.GetIncludedCells(puzzle.Cells);

                ISet<int> numbersInGroup = new SortedSet<int>();
                ISet<int> duplicatedNumbers = new SortedSet<int>();
                foreach (ICell cell in cellsInGroup)
                {
                    if (cell.IsSolved)
                    {
                        if (numbersInGroup.Contains(cell.Value))
                        {
                            duplicatedNumbers.Add(cell.Value);
                        }
                        else 
                        {
                            numbersInGroup.Add(cell.Value);
                        }
                    }
                }
                foreach (ICell cell in cellsInGroup)
                {
                    if (cell.IsSolved)
                    {
                        if (duplicatedNumbers.Contains(cell.Value))
                        {
                            if (!problemCells.Any(c => c.Row == cell.RowIndex && c.Column == cell.ColumnIndex))
                            {
                                problemCells.Add(new CellPosition() { Column = cell.ColumnIndex, Row = cell.RowIndex }) ;
                            }
                        }
                    }
                }
            }

            return (!problemCells.Any(), problemCells);
        }
    }
}
