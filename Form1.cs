using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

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
    }
}
