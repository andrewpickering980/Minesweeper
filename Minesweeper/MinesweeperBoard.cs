using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Minesweeper
{
    enum TileValues
    {
        OutOfRange = -1,
        BlankCovered, OneCovered, TwoCovered, ThreeCovered,
        FourCovered, FiveCovered, SixCovered, SevenCovered, EightCovered, MineCovered,
        BlankUncovered = 100, OneUncovered, TwoUnCovered, ThreeUnCovered, FourUnCovered,
        FiveUnCovered, SixUnCovered, SevenUnCovered, EightUnCovered, MineUnCovered,
        Flagged = 200
    };

    class MinesweeperBoard
    {
        private static int m_nRowsCount = 9;
        private static int m_nColumnsCount = 9;
        private static int m_nMineCount = 9;

        private bool m_bGeneratedBoard = false;

        private int[,] m_board = new int[m_nRowsCount, m_nColumnsCount];

        private int[,] m_flagged = new int[m_nRowsCount, m_nColumnsCount];

        private int[] m_restrictedcells = new int[9];

        private int[] m_minepositions = new int[9];

        private int m_nFlaggedCount;

        private void ClearBoard()
        {
            for (int nRow = 0; nRow < m_nRowsCount; nRow++)
            {
                for (int nColumn = 0; nColumn < m_nColumnsCount; nColumn++)
                {
                    m_board[nRow, nColumn] = (int)TileValues.BlankCovered;
                }
            }
        }

        private void ClearFlagged()
        {
            for (int nRow = 0; nRow < m_nRowsCount; nRow++)
            {
                for (int nColumn = 0; nColumn < m_nColumnsCount; nColumn++)
                {
                    m_flagged[nRow, nColumn] = (int)TileValues.BlankCovered;
                }
            }

            m_nFlaggedCount = 0;
        }

        private void BuildRestrictedCells(int nMinesweeperRow, int nMinesweeperCol)
        {
            m_restrictedcells[0] = ((nMinesweeperRow - 1) * m_nColumnsCount) + (nMinesweeperCol - 1);
            m_restrictedcells[1] = ((nMinesweeperRow - 1) * m_nColumnsCount) + nMinesweeperCol;
            m_restrictedcells[2] = ((nMinesweeperRow - 1) * m_nColumnsCount) + (nMinesweeperCol + 1);
            m_restrictedcells[3] = (nMinesweeperRow * m_nColumnsCount) + (nMinesweeperCol - 1);
            m_restrictedcells[4] = (nMinesweeperRow * m_nColumnsCount) + nMinesweeperCol;
            m_restrictedcells[5] = (nMinesweeperRow * m_nColumnsCount) + (nMinesweeperCol + 1);
            m_restrictedcells[6] = ((nMinesweeperRow + 1) * m_nColumnsCount) + (nMinesweeperCol - 1);
            m_restrictedcells[7] = ((nMinesweeperRow + 1) * m_nColumnsCount) + nMinesweeperCol;
            m_restrictedcells[8] = ((nMinesweeperRow + 1) * m_nColumnsCount) + (nMinesweeperCol + 1);
        }

        private void GenerateMinePositions()
        {
            int nLoop;
            int nExisting;
            bool bExists = true;

            for (nLoop = 0; nLoop < m_nMineCount; nLoop++)
                m_minepositions[nLoop] = 0;

            Random rnd = new Random();

            for (nLoop = 0; nLoop < m_nMineCount; nLoop++)
            {
                bExists = true;
                while (bExists == true)
                {
                    int nValue = rnd.Next(1, 82);

                    // Make sure number is different to the others
                    bool bFound = false;
                    for (nExisting = 0; nExisting < m_nMineCount && bFound == false; nExisting++)
                    {
                        if (nValue == m_minepositions[nExisting])
                            bFound = true;
                    }

                    if (bFound == false)
                    {
                        for (nExisting = 0; nExisting < m_restrictedcells.Length && bFound == false; nExisting++)
                        {
                            if ((nValue - 1) == m_restrictedcells[nExisting])
                                bFound = true;
                        }
                    }

                    // Unique AND not in a restricted cell
                    if (bFound == false)
                    {
                        m_minepositions[nLoop] = nValue;
                        bExists = false;
                    }
                }
            }
        }

        private void BuildMinesweeperBoard()
        {
            int nLoop;
            int nMinePosition;
            int nRow;
            int nCol;
            int nCellValue;
            int nMineCount;

            // Place the mines into position
            for (nLoop = 0; nLoop < m_minepositions.Length; nLoop++)
            {
                nMinePosition = m_minepositions[nLoop];
                nMinePosition--;

                nRow = GetMinesweeperRow(nMinePosition);
                nCol = GetMinesweeperCol(nMinePosition);

                m_board[nRow, nCol] = (int)TileValues.MineCovered;
            }

            // Calculate the non mine cells
            for (nRow = 0; nRow < m_nRowsCount; nRow++)
            {
                for (nCol = 0; nCol < m_nColumnsCount; nCol++)
                {
                    nCellValue = AccessBoard(nRow, nCol);

                    if (nCellValue != (int)TileValues.MineCovered)
                    {
                        nMineCount = 0;

                        if (AccessBoard(nRow - 1, nCol - 1) == (int)TileValues.MineCovered)
                            nMineCount++;

                        if (AccessBoard(nRow - 1, nCol) == (int)TileValues.MineCovered)
                            nMineCount++;

                        if (AccessBoard(nRow - 1, nCol + 1) == (int)TileValues.MineCovered)
                            nMineCount++;

                        if (AccessBoard(nRow, nCol - 1) == (int)TileValues.MineCovered)
                            nMineCount++;

                        if (AccessBoard(nRow, nCol + 1) == (int)TileValues.MineCovered)
                            nMineCount++;

                        if (AccessBoard(nRow + 1, nCol - 1) == (int)TileValues.MineCovered)
                            nMineCount++;

                        if (AccessBoard(nRow + 1, nCol) == (int)TileValues.MineCovered)
                            nMineCount++;

                        if (AccessBoard(nRow + 1, nCol + 1) == (int)TileValues.MineCovered)
                            nMineCount++;

                        switch (nMineCount)
                        {
                            case 1:
                                m_board[nRow, nCol] = (int)TileValues.OneCovered;
                                break;
                            case 2:
                                m_board[nRow, nCol] = (int)TileValues.TwoCovered;
                                break;
                            case 3:
                                m_board[nRow, nCol] = (int)TileValues.ThreeCovered;
                                break;
                            case 4:
                                m_board[nRow, nCol] = (int)TileValues.FourCovered;
                                break;
                            case 5:
                                m_board[nRow, nCol] = (int)TileValues.FiveCovered;
                                break;
                            case 6:
                                m_board[nRow, nCol] = (int)TileValues.SixCovered;
                                break;
                            case 7:
                                m_board[nRow, nCol] = (int)TileValues.SevenCovered;
                                break;
                            case 8:
                                m_board[nRow, nCol] = (int)TileValues.EightCovered;
                                break;
                        }
                    }
                }
            }
        }

        public void GenerateMinesweeperBoard(int nMinesweeperRow, int nMinesweeperCol)
        {
            // Build up a set of restricted squares from values passed in to function
            BuildRestrictedCells(nMinesweeperRow, nMinesweeperCol);

            // Generate 9 random numbers that do not match the restricted rows and columns
            GenerateMinePositions();

            // Calculate the rest of the board
            BuildMinesweeperBoard();

            m_bGeneratedBoard = true;
        }

        public void ResetBoard()
        {
            m_bGeneratedBoard = false;

            ClearBoard();

            ClearFlagged();
        }

        public void SetFlagged(int nRow, int nCol)
        {
            int nFlaggedValue = AccessFlagged(nRow, nCol);

            if (nFlaggedValue == (int)TileValues.BlankCovered)
            { 
                nFlaggedValue = (int)TileValues.Flagged;
                m_nFlaggedCount++;
            }
            else
            {
                if (nFlaggedValue == (int)TileValues.Flagged)
                {
                    nFlaggedValue = (int)TileValues.BlankCovered;
                    m_nFlaggedCount--;
                }
            }

            m_flagged[nRow, nCol] = nFlaggedValue;
        }

        public int FlaggedCount()
        {
            return m_nFlaggedCount;
        }

        public int MineCount()
        {
            return m_nMineCount;
        }

        public int AccessFlagged(int nRow, int nCol)
        {
            int nReturn;

            if ((nRow >= 0 && nRow < m_nRowsCount) && (nCol >= 0 && nCol < m_nColumnsCount))
                nReturn = m_flagged[nRow, nCol];
            else
                nReturn = (int)TileValues.OutOfRange;

            return nReturn;
        }

        public int AccessBoard(int nRow, int nCol)
        {
            int nReturn;

            if ((nRow >= 0 && nRow < m_nRowsCount) && (nCol >= 0 && nCol < m_nColumnsCount))
                nReturn = m_board[nRow, nCol];
            else
                nReturn = (int)TileValues.OutOfRange;

            return nReturn;
        }

        public void UncoverCell(int nRow, int nCol)
        {
            if ((nRow >= 0 && nRow < m_nRowsCount) && (nCol >= 0 && nCol < m_nColumnsCount))
                m_board[nRow, nCol] += 100;
        }

        public int BoardRowsCount()
        {
            return m_nRowsCount;
        }

        public int BoardColumnsCount()
        {
            return m_nColumnsCount;
        }

        public bool GeneratedBoard()
        {
            return m_bGeneratedBoard;
        }

        public int GetMinesweeperRow(int nMinesweeperCell)
        {
            int nRow;

            nRow = nMinesweeperCell / m_nColumnsCount;

            return nRow;
        }

        public int GetMinesweeperCol(int nMinesweeperCell)
        {
            int nCol;

            nCol = nMinesweeperCell % m_nColumnsCount;

            return nCol;
        }

        public int GetMinesweeperCell(int nRow, int nCol)
        {
            int nCell;

            nCell = (nRow * m_nColumnsCount) + nCol;

            return nCell;
        }

        public void UncoverMinesweeperBoard()
        {
            int nRow;
            int nCol;

            // Switch the covered cells to be uncovered cells
            for (nRow = 0; nRow < m_nRowsCount; nRow++)
            {
                for (nCol = 0; nCol < m_nColumnsCount; nCol++)
                {
                    if (m_board[nRow, nCol] < 100)
                        m_board[nRow, nCol] += 100;
                }
            }
        }

        public bool AllCellsUncovered()
        {
            bool bAllCellsUncovered = true;

            int nRow;
            int nCol;

            // Switch the covered cells to be uncovered cells
            for (nRow = 0; nRow < m_nRowsCount; nRow++)
            {
                for (nCol = 0; nCol < m_nColumnsCount; nCol++)
                {
                    if (m_board[nRow, nCol] < 100 && m_board[nRow, nCol] != (int)TileValues.MineCovered)
                        bAllCellsUncovered = false;
                }
            }

            return bAllCellsUncovered;
        }

        public bool AllMinePositionsCorrect()
        {
            int nRow;
            int nCol;
            int nFlaggedCellValue;
            int nBoardCellValue;

            bool bAllMinePositionsCorrect = true;

            if (m_nFlaggedCount != m_nMineCount)
                bAllMinePositionsCorrect = false;

            for (nRow = 0; nRow < m_nRowsCount; nRow++)
            {
                for (nCol = 0; nCol < m_nColumnsCount; nCol++)
                {
                    nFlaggedCellValue = AccessFlagged(nRow, nCol);

                    if (nFlaggedCellValue == (int)TileValues.Flagged)
                    {
                        nBoardCellValue = AccessBoard(nRow, nCol);

                        if (nBoardCellValue != (int)TileValues.MineCovered)
                            bAllMinePositionsCorrect = false;
                    }
                }
            }

            return bAllMinePositionsCorrect;
        }
    }
}
