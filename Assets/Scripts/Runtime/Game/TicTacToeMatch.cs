using UnityEngine;

namespace XOTicTacToe.Game
{
    public enum CellState
    {
        Empty,
        PlayerOne,
        PlayerTwo
    }

    public enum MatchResult
    {
        InProgress,
        PlayerOneWin,
        PlayerTwoWin,
        Draw
    }

    public sealed class TicTacToeMatch
    {
        private readonly CellState[] board = new CellState[9];
        private readonly int[] winningLine = new int[3];

        public CellState CurrentPlayer { get; private set; } = CellState.PlayerOne;
        public MatchResult Result { get; private set; } = MatchResult.InProgress;
        public float DurationSeconds { get; private set; }
        public int PlayerOneMoves { get; private set; }
        public int PlayerTwoMoves { get; private set; }
        public int TotalMoves => PlayerOneMoves + PlayerTwoMoves;

        public CellState GetCell(int index) => board[index];
        public int GetWinningCellIndex(int index) => winningLine[index];

        public void Tick(float deltaTime)
        {
            if (Result == MatchResult.InProgress)
            {
                DurationSeconds += deltaTime;
            }
        }

        public bool TryPlaceMark(int index)
        {
            if (Result != MatchResult.InProgress || index < 0 || index >= board.Length || board[index] != CellState.Empty)
            {
                return false;
            }

            board[index] = CurrentPlayer;
            if (CurrentPlayer == CellState.PlayerOne)
            {
                PlayerOneMoves++;
            }
            else
            {
                PlayerTwoMoves++;
            }

            if (TryResolveWin(CurrentPlayer))
            {
                Result = CurrentPlayer == CellState.PlayerOne ? MatchResult.PlayerOneWin : MatchResult.PlayerTwoWin;
                return true;
            }

            if (TotalMoves >= board.Length)
            {
                Result = MatchResult.Draw;
                return true;
            }

            CurrentPlayer = CurrentPlayer == CellState.PlayerOne ? CellState.PlayerTwo : CellState.PlayerOne;
            return true;
        }

        public void Restart()
        {
            Array.Clear(board, 0, board.Length);
            Array.Clear(winningLine, 0, winningLine.Length);
            CurrentPlayer = CellState.PlayerOne;
            Result = MatchResult.InProgress;
            DurationSeconds = 0f;
            PlayerOneMoves = 0;
            PlayerTwoMoves = 0;
        }

        private bool TryResolveWin(CellState player)
        {
            int[,] lines =
            {
                { 0, 1, 2 }, { 3, 4, 5 }, { 6, 7, 8 },
                { 0, 3, 6 }, { 1, 4, 7 }, { 2, 5, 8 },
                { 0, 4, 8 }, { 2, 4, 6 }
            };

            for (int i = 0; i < lines.GetLength(0); i++)
            {
                int a = lines[i, 0];
                int b = lines[i, 1];
                int c = lines[i, 2];
                if (board[a] == player && board[b] == player && board[c] == player)
                {
                    winningLine[0] = a;
                    winningLine[1] = b;
                    winningLine[2] = c;
                    return true;
                }
            }

            return false;
        }
    }
}
