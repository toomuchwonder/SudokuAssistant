using SudokuAssistant.Logic.Interfaces;

namespace SudokuAssistant.Logic.Models
{
    /// <summary>
    /// A cell within a Sudoku game
    /// </summary>
    public class Cell : ICell
    {       
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="columnIndex">The column index of the cell (0 based)</param>
        /// <param name="rowIndex">The row index of the cell (0 based)</param>
        public Cell(int columnIndex, int rowIndex)
        {
            ColumnIndex = columnIndex;
            RowIndex = rowIndex;

            PossibleValues = CreatePossibleValues();
        }

        private static SortedSet<int> CreatePossibleValues()
        {
            SortedSet<int> possibleValues = new SortedSet<int>();

            for (int index = Constants.MinimumValue; index <= Constants.MaximumValue; ++index)
            {
                possibleValues.Add(index);
            }

            return possibleValues;
        }

        /// <inheritdoc/>
        public int ColumnIndex {  get; }
        /// <inheritdoc/>
        public int RowIndex { get; }

        /// <inheritdoc/>
        public SortedSet<int> PossibleValues { get; }

        /// <inheritdoc/>
        public bool IsSolved => (PossibleValues.Count == 1);

        /// <inheritdoc/>
        public int Value
        {
            get => IsSolved 
                ? PossibleValues.FirstOrDefault()
                : throw new InvalidOperationException();
            set
            {
                PossibleValues.Clear();
                PossibleValues.Add(value);
            }
        }

        /// <inheritdoc/>
        public void RemovePossibleValue(int value)
        {
            if (IsSolved)
            {
                throw new InvalidOperationException($"{value} is the only value.");
            }
            if (!PossibleValues.Contains(value))
            {
                throw new InvalidOperationException($"{value} is not present.");
            }
            PossibleValues.Remove(value);
        }
    }
}
 