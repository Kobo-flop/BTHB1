using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BT_ThietKeForm
{
    public partial class frmBai3 : Form
    {
        List<string>list=new List<string>();
        public frmBai3()
        {
            InitializeComponent();
        }

        private void tbTuMoi_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbNghiaTuMoi_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void tbNghiaCuaTu_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnThemTuMoi_Click(object sender, EventArgs e)
        {
            var tu = txtTuMoi.Text;
            var nghia = txtNghiaTuMoi.Text;
            listBox1.Items.Add(tu);
            list.Add(nghia);

            txtTuMoi.Focus();
            txtTuMoi.Text = "";
            txtNghiaTuMoi.Text = "";

            listBox1.SelectedIndex = listBox1.Items.Count -1;
            tbNghiaCuaTu.Text = nghia;
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var stt = listBox1.SelectedIndex;
            tbNghiaCuaTu.Text = list[stt];
        }
    }
}
