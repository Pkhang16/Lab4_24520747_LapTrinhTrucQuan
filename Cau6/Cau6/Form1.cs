using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau6
{
    public partial class Form1 : Form
    {
        public class ProgressReport
        {
            public int PercentComplete { get; set; }
            public string FileName { get; set; }
        }
        public Form1()
        {
            InitializeComponent();
        }
        private void findBtn_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Chọn thư mục nguồn";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    textBox1.Text = fbd.SelectedPath;
                }
            }
        }

        private void findDichBtn_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog fbd = new FolderBrowserDialog())
            {
                fbd.Description = "Chọn thư mục đích";
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    textBox2.Text = fbd.SelectedPath;
                }
            }
        }
        private void CopyFiles(string[] files, string destDir, IProgress<ProgressReport> progress)
        {
            int count = 0;
            foreach (string file in files)
            {
                string fileName = Path.GetFileName(file);
                string destFile = Path.Combine(destDir, fileName);

                File.Copy(file, destFile, true);

                count++;

                System.Threading.Thread.Sleep(100);

                if (progress != null)
                {
                    progress.Report(new ProgressReport
                    {
                        PercentComplete = count,
                        FileName = fileName
                    });
                }
            }
        }
        private async void copyBtn_Click(object sender, EventArgs e)
        {
            string sourceDir = textBox1.Text;
            string destDir = textBox2.Text;

            if (string.IsNullOrWhiteSpace(sourceDir) || string.IsNullOrWhiteSpace(destDir))
            {
                MessageBox.Show("Vui lòng chọn đầy đủ đường dẫn nguồn và đích!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Directory.Exists(sourceDir))
            {
                MessageBox.Show("Thư mục nguồn không tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Directory.Exists(destDir))
            {
                Directory.CreateDirectory(destDir);
            }

            string[] files = Directory.GetFiles(sourceDir);
            int totalFiles = files.Length;

            if (totalFiles == 0)
            {
                MessageBox.Show("Thư mục nguồn trống!", "Thông báo");
                return;
            }

            progressBar1.Minimum = 0;
            progressBar1.Maximum = totalFiles;
            progressBar1.Value = 0;

            Button btn = sender as Button;
            if (btn != null) btn.Enabled = false;


            var progress = new Progress<ProgressReport>(report =>
            {
                progressBar1.Value = report.PercentComplete;

                toolStripStatusLabel1.Text = $"Đang sao chép: {report.FileName}";


                toolTip1.SetToolTip(progressBar1, report.FileName);
            });

   
            await Task.Run(() => CopyFiles(files, destDir, progress));


            MessageBox.Show("Sao chép hoàn tất!");

            if (btn != null) btn.Enabled = true; 


            toolStripStatusLabel1.Text = "Sẵn sàng";
            toolTip1.SetToolTip(progressBar1, "");
        }

    }
}
