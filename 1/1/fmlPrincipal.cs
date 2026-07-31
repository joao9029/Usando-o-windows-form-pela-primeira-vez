using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1
{
    public partial class fmlPrincipal : Form
    {
        public fmlPrincipal()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            string EMAIL, SENHA;
            fmlPrincipal obj = new fmlPrincipal();


            EMAIL= textBox1.Text;
            SENHA= textBox2.Text;
            

            if(EMAIL == "" && SENHA == "")
            {
                MessageBox.Show("n colocou nada bro");
            }
            if (EMAIL == "Jlsantos@gmail.com" && SENHA == "FeijãoComFarinha")
            {
                frmTeste bj = new frmTeste();
                bj.ShowDialog();
            }
            else
            {
                MessageBox.Show("n lil bro");
            }
        }

        private void button1_MouseEnter(object sender, EventArgs e)
        {
            button1.BackColor = Color.Red; button1.ForeColor = Color.White;
        }

        private void button1_MouseLeave(object sender, EventArgs e)
        {
            button1.BackColor = Color.White; button1.ForeColor = Color.Red;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
           
        }
    }
}
