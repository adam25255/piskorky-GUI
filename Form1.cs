using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace XvO
{
    public partial class Form1 : Form
    {
        //trieda hraca
        public enum Player
        {
            X, O
        }
        Player currentPlayer;
        //list buttonov, random na ai hraca, pocitadlla
        List<Button> buttons;
        Random rand = new Random();
        int playerWins = 0;
        int computerWins = 0;
        public Form1()
        {
            Thread th;
            InitializeComponent();

            ResetGame();
        }
        //kliknutie ludskeho hraca na tlacidlo v hracom poli
        private void playerClick(object sender, EventArgs e)
        {
            var button = (Button)sender;
            currentPlayer = Player.X;
            button.Text = currentPlayer.ToString();
            button.Enabled = false;
            button.BackColor = System.Drawing.Color.Cyan;
            buttons.Remove(button);
            Check();
            AImoves.Start();
        }
        //pohyb ai hraca
        private void AImove(object sender, EventArgs e)
        {

            if (buttons.Count > 0)
            {
                int index = rand.Next(buttons.Count);
                buttons[index].Enabled = false;

                currentPlayer = Player.O;
                buttons[index].Text = currentPlayer.ToString();
                buttons[index].BackColor = System.Drawing.Color.Blue;
                buttons.RemoveAt(index);
                Check();
                AImoves.Stop();
            }
        }
        //restart hry
        private void restartGame(object sender, EventArgs e)
        {

            ResetGame();
        }
        //nacitanie tlacidiel do listu
        private void loadbuttons()
        {

            buttons = new List<Button> { button1, button2, button3, button4, button5, button6, button7, button9, button8 };
        }

        //restart hry, reaktivacia a reset tlacidiel
        private void ResetGame()
        {

            loadbuttons();
            for (int i = 0; i <= 8; i++)
            {

                buttons[i].Text = "-";
                buttons[i].BackColor = default(Color);
                buttons[i].Enabled = true;
            }


        }
        //ulozenie vysledkov hry
        private void FileSave()
        {
            string cesta = Path.Combine(Application.StartupPath, "results.txt");

            try
            {
                using (StreamWriter sw = new StreamWriter(cesta, false)) // false = prepíše súbor
                {
                    sw.WriteLine(playerWins);
                    sw.WriteLine(computerWins);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Chyba pri ukladaní: " + ex.Message);
            }
        }


        Thread saveThread;
        //samostatne vlakno na ulozenie vysledku hry do suboru
        private void SaveWithThread()
        {
            saveThread = new Thread(FileSave);
            saveThread.IsBackground = true; 
            saveThread.Start();
        }


        //kontrola vyhry, prehry, remizy, ukladanie vysledkov po ukonceni
        private void Check()
        {

            if (button1.Text == "X" && button2.Text == "X" && button3.Text == "X"
               || button4.Text == "X" && button5.Text == "X" && button6.Text == "X"
               || button7.Text == "X" && button9.Text == "X" && button8.Text == "X"
               || button1.Text == "X" && button4.Text == "X" && button7.Text == "X"
               || button2.Text == "X" && button5.Text == "X" && button8.Text == "X"
               || button3.Text == "X" && button6.Text == "X" && button9.Text == "X"
               || button1.Text == "X" && button5.Text == "X" && button9.Text == "X"
               || button3.Text == "X" && button5.Text == "X" && button7.Text == "X")
            {
                AImoves.Stop();

                playerWins++;
                MessageBox.Show("Vyhral hrac");
                ResetGame();
                label1.Text = "Hrac " + playerWins;
                SaveWithThread();

            }

            else if (button1.Text == "O" && button2.Text == "O" && button3.Text == "O"
            || button4.Text == "O" && button5.Text == "O" && button6.Text == "O"
            || button7.Text == "O" && button9.Text == "O" && button8.Text == "O"
            || button1.Text == "O" && button4.Text == "O" && button7.Text == "O"
            || button2.Text == "O" && button5.Text == "O" && button8.Text == "O"
            || button3.Text == "O" && button6.Text == "O" && button9.Text == "O"
            || button1.Text == "O" && button5.Text == "O" && button9.Text == "O"
            || button3.Text == "O" && button5.Text == "O" && button7.Text == "O")
            {

                AImoves.Stop();

                computerWins++;
                MessageBox.Show("Oponent vyhral");
                ResetGame();
                label2.Text = "Oponent " + computerWins;
                SaveWithThread();
            }
            else if (buttons.Count == 0)
            {
                MessageBox.Show("Remiza");
                ResetGame();
            }

        }
        //ukoncenie aplikacie tlacidlom
        private void quit(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}