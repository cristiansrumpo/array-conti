using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace array_conti
{
    public partial class Form1 : Form
    {
        string[] nomi = { "Rossi Mario", "Bianchi Luigi", "Belli Giulia", "Dotti Fabio", "Merli Gianna", "Zeri Giulio", "Botti Maria" };
        string[] numeroconti = { "11264", "99780", "00342", "03419", "34562", "09887", "02341" };
        int[] saldo = { 11534, -2345, 3451, 127, 45673, -13, 3452 };
        public Form1()
        {
            InitializeComponent();
            for(int i = 0; i < 7; i++)
            {
                lst_n1.Items.Add(nomi[i]);
                lst_n2.Items.Add(numeroconti[i]);
                lst_n3.Items.Add(saldo[i]);
            }
        }
        private void btn_n1_Click(object sender, EventArgs e)
        {
            lst_n4.Items.Clear();

            for (int i = 0; i < saldo.Length; i++)
            {
                if (saldo[i] < 0)
                {
                    lst_n4.Items.Add(nomi[i]);
                }
            }
        }

        private void btn_n2_Click(object sender, EventArgs e)
        {
            lst_n5.Items.Clear();

            int max = saldo[0];
            int posMax = 0;

            for (int i = 1; i < saldo.Length; i++)
            {
                if (saldo[i] > max)
                {
                    max = saldo[i];
                    posMax = i;
                }
            }

            lst_n5.Items.Add(nomi[posMax]);
        }

        private void btn_n3_Click(object sender, EventArgs e)
        {
            lst_n6.Items.Clear();

            double somma = 0;

            for (int i = 0; i < saldo.Length; i++)
            {
                somma += saldo[i];
            }

            double media = somma / saldo.Length;

            lst_n6.Items.Add(media.ToString("F2"));
        }

        private void btn_n4_Click(object sender, EventArgs e)
        {
            lst_n7.Items.Clear();

            for (int i = 0; i < saldo.Length - 1; i++)
            {
                for (int j = i + 1; j < saldo.Length; j++)
                {
                    if (saldo[i] > saldo[j])
                    {
                        int tempSaldo = saldo[i];
                        saldo[i] = saldo[j];
                        saldo[j] = tempSaldo;


                        string tempNome = nomi[i];
                        nomi[i] = nomi[j];
                        nomi[j] = tempNome;
                    }
                }
            }


            for (int i = 0; i < nomi.Length; i++)
            {
                lst_n7.Items.Add(nomi[i]);
            }
        }

        private void btn_n5_Click(object sender, EventArgs e)
        {
            string codiceInserito = txt_n1.Text.Trim();
            bool trovato = false;

            for (int i = 0; i < numeroconti.Length; i++)
            {
                if (numeroconti[i] == codiceInserito)
                {
                    txt_n2.Text = "Nome: " + nomi[i] + " - Saldo: " + saldo[i] + " €";
                    trovato = true;
                    break;
                }
            }

            if (!trovato)
            {
                txt_n2.Text = "Conto non trovato";
            }
        }

        private void btn_n6_Click(object sender, EventArgs e)
        {
            string nomeCercato = txt_n3.Text.Trim();
            bool trovato = false;

            for (int i = 0; i < nomi.Length; i++)
            {
                if (nomi[i].Equals(nomeCercato, StringComparison.OrdinalIgnoreCase))
                {
                    txt_n4.Text = "Conto: " + numeroconti[i] + " - Saldo: " + saldo[i] + " €";
                    trovato = true;
                    break;
                }
            }

            if (!trovato)
            {
                txt_n2.Text = "Cliente non trovato";
            }
        }

        private void btn_n7_Click(object sender, EventArgs e)
        {
            int indice = lst_n1.SelectedIndex;

            if (indice == -1)
            {
                MessageBox.Show("Seleziona prima un cliente dalla lista 'Nomi e Cognomi' da sostituire!");
                return;
            }

            if (string.IsNullOrWhiteSpace(txt_n5.Text) ||
                string.IsNullOrWhiteSpace(txt_n6.Text) ||
                !int.TryParse(txt_n7.Text, out int nuovoSaldo))
            {
                MessageBox.Show("Inserisci correttamente nome, numero e un saldo numerico valido.");
                return;
            }

            nomi[indice] = txt_n5.Text;
            numeroconti[indice] = txt_n6.Text;
            saldo[indice] = nuovoSaldo;

            AggiornaListBox();

            txt_n5.Clear();
            txt_n6.Clear();
            txt_n7.Clear();
        }
        private void AggiornaListBox()
        {
            lst_n1.Items.Clear();
            lst_n2.Items.Clear();
            lst_n3.Items.Clear();

            for (int i = 0; i < nomi.Length; i++)
            {
                lst_n1.Items.Add(nomi[i]);
                lst_n2.Items.Add(numeroconti[i]);
                lst_n3.Items.Add(saldo[i]);
            }
        }
    }
}
