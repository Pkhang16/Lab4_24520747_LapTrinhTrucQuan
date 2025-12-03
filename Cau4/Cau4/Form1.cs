using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cau4
{
    public partial class Form1 : Form
    {
        private string currentFilePath = "";
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            foreach (FontFamily font in System.Drawing.FontFamily.Families)
            {
                cbFont.Items.Add(font.Name);
            }

            int[] sizes = { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (int s in sizes)
                cbSize.Items.Add(s);

            cbFont.Text = "Tahoma";
            cbSize.Text = "14";

            richTextBox1.Font = new Font("Tahoma", 14);
        }

        private void dinDangBtn_Click(object sender,EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
            }
        }

        private void newBtn_Click(object sender, EventArgs e)
        {
            richTextBox1.Clear();
            cbFont.Text = "Tahoma";
            cbSize.Text = "14";
            richTextBox1.Font = new Font("Tahoma", 14);
            currentFilePath = "";
        }
        private void openBtn_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Rich Text Format (*.rtf)|*.rtf|Text Files (*.txt)|*.txt"; ;

            if(ofd.ShowDialog() == DialogResult.OK)
            {
                currentFilePath = ofd.FileName;

                if (currentFilePath.EndsWith(".rtf"))
                    richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.RichText);
                else
                    richTextBox1.LoadFile(currentFilePath, RichTextBoxStreamType.PlainText);
            }
        }

        private void saveBtn_Click(object sender, EventArgs e)
        {
            if (currentFilePath == "")
            {
                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "Rich Text Format (*.rtf)|*.rtf";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    currentFilePath = sfd.FileName;
                    richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                    MessageBox.Show("Đã lưu văn bản!");
                }
            }
            else
            {
                richTextBox1.SaveFile(currentFilePath, RichTextBoxStreamType.RichText);
                MessageBox.Show("Đã lưu văn bản vào:\n" + currentFilePath);
            }
        }

        private void exitBtn_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void menuFont_Click(object sender, EventArgs e)
        {
            FontDialog fd = new FontDialog();
            if (fd.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fd.Font;
            }
        }
        private void cbFont_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.SelectionFont = new Font(cbFont.Text, float.Parse(cbSize.Text));
            }
            catch { }
        }

        private void cbSize_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                richTextBox1.SelectionFont = new Font(cbFont.Text, float.Parse(cbSize.Text));
            }
            catch { }
        }

        private void ToggleStyle(FontStyle style)
        {
            Font currentFont = richTextBox1.SelectionFont;
            if (currentFont == null) return;

            FontStyle newStyle;

            if (currentFont.Style.HasFlag(style))
                newStyle = currentFont.Style & ~style;  
            else
                newStyle = currentFont.Style | style; 

            richTextBox1.SelectionFont = new Font(currentFont, newStyle);
        }
        private void boldBtn_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Bold);
        }

        private void italicBtn_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Italic);
        }

        private void underlineBtn_Click(object sender, EventArgs e)
        {
            ToggleStyle(FontStyle.Underline);
        }
    }
}
