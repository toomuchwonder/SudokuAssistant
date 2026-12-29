import { useState } from 'react';
import './App.css';


interface CellPosition {
    column: number;
    row: number;
}

type Board = number[][];

interface SolveResponse {
    solved: boolean;
    solvedBoard: Board;
    message: string;
}

interface VerifyResponse {
    verified: boolean;
    problemCells: CellPosition[];
    message: string;
}

interface SaveResponse {
    saved: boolean;
    message: string;
}

interface LoadResponse {
    loaded: boolean;
    loadedBoard: Board;
    message: string;
}

interface HintResponse {
    hinted: boolean;
    cellPosition: CellPosition;
    message: string;
}

const createEmptyBoard = (): Board =>
    Array.from({ length: 9 }, () => Array<number>(9).fill(0));

type IconName = 'grid' | 'check' | 'hint' | 'solve' | 'load' | 'save' | 'clear' | 'info';

function Icon({ name }: { name: IconName }) {
    const paths: Record<IconName, React.ReactNode> = {
        grid: <><rect x="3" y="3" width="18" height="18" rx="3" /><path d="M9 3v18M15 3v18M3 9h18M3 15h18" /></>,
        check: <><circle cx="12" cy="12" r="9" /><path d="m8 12 2.5 2.5L16 9" /></>,
        hint: <><path d="M9 18h6M10 21h4M8.5 14.5a7 7 0 1 1 7 0c-1 .8-1.5 1.5-1.5 2.5h-4c0-1-.5-1.7-1.5-2.5Z" /></>,
        solve: <><path d="m13 2-9 12h7l-1 8 10-13h-7l0-7Z" /></>,
        load: <><path d="M3 8h7l2 3h9l-2 8H4L3 8Z" /><path d="M4 8V5h6l2 3h6v3" /></>,
        save: <><path d="M4 4h13l3 3v13H4Z" /><path d="M8 4v6h8V4M8 20v-7h8v7" /></>,
        clear: <><path d="m4 14 9-10 7 6-8 10H9l-5-4Z M8 10l8 7M12 20h9" /></>,
        info: <><circle cx="12" cy="12" r="9" /><path d="M12 11v5M12 8h.01" /></>,
    };
    return <svg className="icon" viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="1.7" strokeLinecap="round" strokeLinejoin="round" aria-hidden="true">{paths[name]}</svg>;
}

function App() {
    const [board, setBoard] = useState<Board>(createEmptyBoard);
    const [problemCells, setProblemCells] = useState<CellPosition[]>([]);
    const [hintCell, setHintCell] = useState<CellPosition>();
    const [message, setMessage] = useState('');
    const [isSolving, setIsSolving] = useState(false);
    const [isChecking, setIsChecking] = useState(false);
    const [isSaving, setIsSaving] = useState(false);
    const [isLoading, setIsLoading] = useState(false);
    const [isHinting, setIsHinting] = useState(false);
    const isBusy = isSolving || isChecking || isSaving || isLoading || isHinting;

    function updateCell(rowIndex: number, columnIndex: number, input: string) {
        if (input !== '' && !/^[1-9]$/.test(input)) {
            return;
        }

        setBoard(currentBoard =>
            currentBoard.map((row, currentRowIndex) =>
                currentRowIndex === rowIndex
                    ? row.map((value, currentColumnIndex) =>
                        currentColumnIndex === columnIndex
                            ? input === '' ? 0 : Number(input)
                            : value)
                    : row)
        );
        setMessage('');
        setProblemCells([]);
        setHintCell(undefined);
    }

    async function solve() {
        setIsSolving(true);
        setMessage('');

        try {
            const response = await fetch('/api/Sudoku/solve', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ board }),
            });

            const result = await response.json() as SolveResponse;

            if (!response.ok) {
                throw new Error(result.message || 'The solve request failed.');
            }

            if (result.solved && result.solvedBoard?.length === 9) {
                setBoard(result.solvedBoard);
                setProblemCells([]);
                setHintCell(undefined);
                setMessage(result.message || 'Puzzle solved.');
            } else {
                setMessage(result.message || 'No solution was found.');
            }
        } catch (error) {
            setMessage(error instanceof Error ? error.message : 'Could not solve the puzzle.');
        } finally {
            setIsSolving(false);
        }
    }

    async function check() {
        setIsChecking(true);
        setMessage('');

        try {
            const response = await fetch('/api/Sudoku/check', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ board }),
            });

            const result = await response.json() as VerifyResponse;

            if (!response.ok) {
                throw new Error(result.message || 'The check request failed.');
            }

            if (result.verified) {
                setMessage(result.message || 'Puzzle verify.');
                setProblemCells(result.problemCells);
            } else {
                setMessage(result.message || 'Couldn\'t verify puzzle.');
                setProblemCells(result.problemCells);
            }
        } catch (error) {
            setMessage(error instanceof Error ? error.message : 'Could not check the puzzle.');
        } finally {
            setIsChecking(false);
        }
    }

    async function hint() {
        setIsHinting(true);
        setMessage('');

        try {
            const response = await fetch('/api/Sudoku/hint', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ board }),
            });

            const result = await response.json() as HintResponse;

            if (!response.ok) {
                throw new Error(result.message || 'The hint request failed.');
            }

            if (result.hinted) {
                setMessage(result.message || 'Puzzle hint.');
                setHintCell(result.cellPosition);

                setTimeout(() => {
                    setHintCell(undefined);
                }, 5000);
            } else {
                setMessage(result.message || 'Couldn\'t verify puzzle.');
            }
        } catch (error) {
            setMessage(error instanceof Error ? error.message : 'Could not hint the puzzle.');
        } finally {
            setIsHinting(false);
        }
    }

    async function loadRandom() {
        setIsLoading(true);
        setMessage('');

        try {
            const response = await fetch('/api/Sudoku/loadRandom', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ board }),
            });

            const result = await response.json() as LoadResponse;

            if (!response.ok) {
                throw new Error(result.message || 'The load request failed.');
            }

            if (result.loaded && result.loadedBoard?.length === 9) {
                setBoard(result.loadedBoard);
                setProblemCells([]);
                setHintCell(undefined);
                setMessage(result.message || 'Puzzle loaded.');
            } else {
                setMessage(result.message || 'No puzzle] was found.');
            }
        } catch (error) {
            setMessage(error instanceof Error ? error.message : 'Could not load the puzzle.');
        } finally {
            setIsLoading(false);
        }
    }

    async function save() {
        setIsSaving(true);
        setMessage('');

        try {
            const response = await fetch('/api/Sudoku/save', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ board }),
            });

            const result = await response.json() as SaveResponse;

            if (!response.ok) {
                throw new Error(result.message || 'The save request failed.');
            }

            if (result.saved) {
                setMessage(result.message || 'Puzzle saved.');
            } else {
                setMessage(result.message || 'Puzzle couldn\'t be saved.');
            }
        } catch (error) {
            setMessage(error instanceof Error ? error.message : 'Could not save the puzzle.');
        } finally {
            setIsSaving(false);
        }
    }

    async function clear() {
        setBoard(createEmptyBoard);
        setProblemCells([]);
        setHintCell(undefined);
        setMessage('Cleared');
    }

    function isProblemCell(columnIndex: number , rowIndex: number ) {
        return problemCells.some(cell => (cell.row === rowIndex) && (cell.column === columnIndex))
    }

    function isHintCell(columnIndex: number , rowIndex: number ) {
        return (hintCell != undefined) && (hintCell.row === rowIndex) && (hintCell.column === columnIndex)
    }

    return (
        <div className="app-shell">
          <header className="topbar">
            <div className="topbar-inner">
              <div className="brand"><span className="brand-mark"><Icon name="grid" /></span><span>Sudoku<span className="brand-light"> Assistant</span></span></div>
              <span className="header-label">Puzzle workspace</span>
            </div>
          </header>
          <main className="sudoku-app">
            <div className="page-heading">
              <div className="eyebrow"><span className="eyebrow-line" /> WORKSPACE</div>
              <h1>Sudoku Solver</h1>
              <p>Enter your puzzle, explore hints, and find the solution.</p>
            </div>
            <div className="workspace">
              <section className="board-panel" aria-labelledby="board-heading">
                <div className="panel-heading">
                  <div><div className="section-kicker">01 / PUZZLE</div><h2 id="board-heading">Sudoku board</h2></div>
                  <span className="board-size">9 × 9</span>
                </div>
                <div className="sudoku-board" aria-label="Sudoku board" role="group">
                {board.map((row, rowIndex) =>
                    row.map((value, columnIndex) => (
                        <input
                            key={`${rowIndex}-${columnIndex}`}
                            className={`sudoku-cell${
                                isProblemCell(columnIndex, rowIndex)
                                    ? ' problem-cell'
                                    :  isHintCell(columnIndex, rowIndex) 
                                        ? ' hint-cell' 
                                        : ''
                            }`}
                            data-box-right={columnIndex === 2 || columnIndex === 5}
                            data-box-bottom={rowIndex === 2 || rowIndex === 5}
                            data-shaded={(Math.floor(rowIndex / 3) + Math.floor(columnIndex / 3)) % 2 === 0}
                            type="text"
                            inputMode="numeric"
                            pattern="[1-9]"
                            maxLength={1}
                            aria-label={`Row ${rowIndex + 1}, column ${columnIndex + 1}`}
                            value={value === 0 ? '' : value}
                            onChange={event => updateCell(rowIndex, columnIndex, event.target.value)}
                        />
                    ))
                )}
                </div>
                <div className="board-caption"><Icon name="info" /><span>Select a cell and enter a number from 1 to 9.</span></div>
              </section>
              <aside className="controls-panel" aria-labelledby="tools-heading">
                <div className="section-kicker">02 / CONTROLS</div>
                <h2 id="tools-heading">Puzzle tools</h2>
                <p className="panel-description">Work through the board at your own pace.</p>
                <div className="sudoku-actions">
                <button className="primary-action" type="button" onClick={solve} disabled={isBusy}>
                    <Icon name="solve" />{isSolving ? 'Solving…' : 'Solve puzzle'}
                </button>
                <button type="button" onClick={check} disabled={isBusy}>
                    <Icon name="check" />
                    {isChecking ? 'Checking…' : 'Check'}
                </button>
                <button type="button" onClick={hint} disabled={isBusy}>
                    <Icon name="hint" />
                    {isHinting ? 'Hinting…' : 'Hint'}
                </button>
                </div>
                <div className="tool-divider" />
                <div className="utility-label">BOARD OPTIONS</div>
                <div className="utility-actions">
                <button type="button" onClick={loadRandom} disabled={isBusy}>
                    <Icon name="load" />
                    {isLoading ? 'Loading…' : 'Load Random'}
                </button>
                <button type="button" onClick={save} disabled={isBusy}>
                    <Icon name="save" />
                    {isSaving ? 'Saving…' : 'Save'}
                </button>
                <button type="button" onClick={clear} disabled={isBusy}>
                    <Icon name="clear" />
                    Clear
                </button>
                </div>
                <div className="status-box"><Icon name="info" /><p aria-live="polite" role="status">{message || 'Your workspace is ready.'}</p></div>
              </aside>
            </div>
          </main>
        </div>
    );
}

export default App;
