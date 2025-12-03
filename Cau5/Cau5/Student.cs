using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau5
{
    public partial class Student : Form
    {
        public string MaSV { get; set; }
        public string TenSV { get; set; }
        public string Khoa { get; set; }
        public double DiemTB { get; set; }
        public Student()
        {
            InitializeComponent();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            Student f = new Student();
            f.Close();
        }
        private void newBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
               string.IsNullOrWhiteSpace(textBox2.Text) ||
               string.IsNullOrWhiteSpace(comboBox1.Text) ||
               !double.TryParse(textBox3.Text, out double diem))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ và đúng dữ liệu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MaSV = textBox1.Text.Trim();
            TenSV = textBox2.Text.Trim();
            Khoa = comboBox1.Text;
            DiemTB = diem;

            this.DialogResult = DialogResult.OK;
            this.Close();
        }
        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
