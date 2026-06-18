using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Minesweeper
{
    public partial class Form1 : Form
    {
        MinesweeperBoard m_GameBoard = new MinesweeperBoard();

        public Form1()
        {
            InitializeComponent();

            m_GameBoard.ResetBoard();

            HideWinLoseMessage();
        }

        private void MinesweeperCell_Click(object sender, EventArgs e)
        {
            MouseEventArgs me = (MouseEventArgs)e;

            int nRow;
            int nCol;

            PictureBox picturebox = (PictureBox)sender;

            String sName = picturebox.AccessibleName;

            int nCell = Convert.ToInt16(sName);

            nRow = GetMinesweeperRow(nCell);
            nCol = GetMinesweeperCol(nCell);

            if (me.Button == System.Windows.Forms.MouseButtons.Left)
            {
                if (m_GameBoard.GeneratedBoard() == false)
                    m_GameBoard.GenerateMinesweeperBoard(nRow, nCol);

                UncoverCell(nRow, nCol);

                bool bWin = CheckForWin();

                if (bWin == true)
                {
                    ShowWinMessage();
                }
            }

            if (me.Button == System.Windows.Forms.MouseButtons.Right)
            {
                if (m_GameBoard.GeneratedBoard() == true)
                {
                    if (m_GameBoard.AccessBoard(nRow, nCol) < (int)TileValues.BlankUncovered)
                    {
                        m_GameBoard.SetFlagged(nRow, nCol);

                        ShowFlag(nRow, nCol);

                        ShowMineTotal();

                        bool bWin = CheckForWin();

                        if (bWin == true)
                        {
                            ShowWinMessage();
                        }
                    }
                }
            }
        }

        private int GetMinesweeperRow(int nMinesweeperCell)
        {
            int nRow;

            nRow = m_GameBoard.GetMinesweeperRow(nMinesweeperCell);

            return nRow;
        }

        private int GetMinesweeperCol(int nMinesweeperCell)
        {
            int nCol;

            nCol = m_GameBoard.GetMinesweeperCol(nMinesweeperCell);

            return nCol;
        }

        private void NewGame_Click(object sender, EventArgs e)
        {
            m_GameBoard.ResetBoard();

            HideWinLoseMessage();

            ShowBoard();

            ShowMineTotal();
        }

        private void ShowBoard_Click(object sender, EventArgs e)
        {
            m_GameBoard.UncoverMinesweeperBoard();

            ShowBoard();
        }

        private void ShowBoard()
        {
            int nRow;
            int nCol;

            for (nRow = 0; nRow < m_GameBoard.BoardRowsCount(); nRow++)
            {
                for (nCol = 0; nCol < m_GameBoard.BoardColumnsCount(); nCol++)
                {
                    ShowCell(nRow, nCol);
                }
            }
        }

        private void UncoverCell(int nRow, int nCol)
        {
            if (nRow < 0 || nRow >= m_GameBoard.BoardRowsCount())
                return;

            if (nCol < 0 || nCol >= m_GameBoard.BoardColumnsCount())
                return;
            
            m_GameBoard.UncoverCell(nRow, nCol);
            ShowCell(nRow, nCol);

            if (m_GameBoard.AccessBoard(nRow, nCol) == (int)TileValues.MineUnCovered)
                ShowLoseMessage();

            if (m_GameBoard.AccessBoard(nRow, nCol) == (int)TileValues.BlankUncovered)
            {
                UncoverCell(nRow-1, nCol);
                UncoverCell(nRow+1, nCol);
                UncoverCell(nRow, nCol-1);
                UncoverCell(nRow, nCol+1);
            }
        }

        private void ShowCell(int nRow, int nCol)
        {
            int nCell;
            int nCellValue;

            nCellValue = m_GameBoard.AccessBoard(nRow, nCol);

            nCell = m_GameBoard.GetMinesweeperCell(nRow, nCol);
            nCell++;

            Control[] matches;
            matches = this.Controls.Find("pictureBox" + nCell.ToString(), true);

            PictureBox picturebox = (PictureBox)matches[0];

            switch (nCellValue)
            {
                case (int)TileValues.BlankCovered:
                    picturebox.BackgroundImage = imageList1.Images[0];
                    break;
                case (int)TileValues.BlankUncovered:
                    picturebox.BackgroundImage = imageList1.Images[1];
                    break;
                case (int)TileValues.OneUncovered:
                    picturebox.BackgroundImage = imageList1.Images[2];
                    break;
                case (int)TileValues.TwoUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[3];
                    break;
                case (int)TileValues.ThreeUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[4];
                    break;
                case (int)TileValues.FourUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[5];
                    break;
                case (int)TileValues.FiveUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[6];
                    break;
                case (int)TileValues.SixUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[7];
                    break;
                case (int)TileValues.SevenUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[8];
                    break;
                case (int)TileValues.EightUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[9];
                    break;
                case (int)TileValues.MineUnCovered:
                    picturebox.BackgroundImage = imageList1.Images[10];
                    break;
            }
        }

        private void ShowFlag(int nRow, int nCol)
        {
            int nCell;
            int nCellValue;

            nCellValue = m_GameBoard.AccessFlagged(nRow, nCol);

            nCell = m_GameBoard.GetMinesweeperCell(nRow, nCol);
            nCell++;

            Control[] matches;
            matches = this.Controls.Find("pictureBox" + nCell.ToString(), true);

            PictureBox picturebox = (PictureBox)matches[0];

            switch (nCellValue)
            {
                case (int)TileValues.BlankCovered:
                    picturebox.BackgroundImage = imageList1.Images[0];
                    break;
                case (int)TileValues.Flagged:
                    picturebox.BackgroundImage = imageList1.Images[11];
                    break;
            }
        }

        private void ShowMineTotal()
        {
            Control[] matches;
            matches = this.Controls.Find("label1", true);

            Label labelminecount = (Label)matches[0];

            int nMineRemaining = m_GameBoard.MineCount() - m_GameBoard.FlaggedCount();

            String sFlaggedCount = nMineRemaining.ToString();

            labelminecount.Text = sFlaggedCount;
        }

        private bool CheckForWin()
        {
            bool bWin = false;

            bool bAllCellsUncovered = m_GameBoard.AllCellsUncovered();

            if (bAllCellsUncovered == true)
                bWin = m_GameBoard.AllMinePositionsCorrect();

            return bWin;
        }

        private void ShowWinMessage()
        {
            Control[] matches;
            matches = this.Controls.Find("label2", true);

            Label winlosemessage = (Label)matches[0];

            winlosemessage.Text = "You Win";

            winlosemessage.Visible = true;
        }

        private void ShowLoseMessage()
        {
            Control[] matches;
            matches = this.Controls.Find("label2", true);

            Label winlosemessage = (Label)matches[0];

            winlosemessage.Text = "You Lose";

            winlosemessage.Visible = true;
        }

        private void HideWinLoseMessage()
        {
            Control[] matches;
            matches = this.Controls.Find("label2", true);

            Label winlosemessage = (Label)matches[0];

            winlosemessage.Visible = false;
        }
    }
}
