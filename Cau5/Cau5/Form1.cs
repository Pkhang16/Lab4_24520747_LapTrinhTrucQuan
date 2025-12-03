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
    public partial class Form1 : Form
    {

        DataTable dt = new DataTable();
        public Form1()
        {
            InitializeComponent();
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            using (Student f = new Student())
            {
                if (f.ShowDialog() == DialogResult.OK)
                {
                    int stt = dt.Rows.Count + 1;
                    dt.Rows.Add(stt, f.MaSV, f.TenSV, f.Khoa, f.DiemTB);
                }
            }
        }

        private void closeBtn_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dt.Columns.Add("STT", typeof(int));
            dt.Columns.Add("Mã Số SV");
            dt.Columns.Add("Tên Sinh Viên");
            dt.Columns.Add("Khoa");
            dt.Columns.Add("Điểm TB", typeof(double));

            dataGridView1.DataSource = dt;
        }

        private void toolStripTextBox1_TextChanged(object sender, EventArgs e)
        {
            string keyword = toolStripTextBox1.Text.Trim();


            if (string.IsNullOrEmpty(keyword))
            {
                dt.DefaultView.RowFilter = "";
            }
            else
            {
                string filter = string.Format("[Tên Sinh Viên] LIKE '%{0}%'", keyword);
                dt.DefaultView.RowFilter = filter;
            }
        }
    }
}   

