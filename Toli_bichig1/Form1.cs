using System;
using System.Collections.Generic;
using System.Windows.Forms;
namespace Toli_bichig1
{
    public partial class Form1 : Form
    {
        private class WordItem
        {
            public string Eng { get; set; }
            public string Mon { get; set; }
            public string Rus { get; set; }
            public bool Saved { get; set; }
        }
        private readonly List<WordItem> allWords = new List<WordItem>();
        private bool showingSavedOnly = false;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            allWords.AddRange(new[]
            {
                new WordItem { Eng = "zero", Mon = "тэг", Rus = "ноль", Saved = false },
                new WordItem { Eng = "one", Mon = "нэг", Rus = "один", Saved = false },
                new WordItem { Eng = "two", Mon = "хоёр", Rus = "два", Saved = false },
                new WordItem { Eng = "three", Mon = "гурав", Rus = "три", Saved = false },
                new WordItem { Eng = "four", Mon = "дөрөв", Rus = "четыре", Saved = false },
                new WordItem { Eng = "five", Mon = "тав", Rus = "пять", Saved = false },
                new WordItem { Eng = "six", Mon = "зургаа", Rus = "шесть", Saved = false },
                new WordItem { Eng = "seven", Mon = "долоо", Rus = "семь", Saved = false },
                new WordItem { Eng = "eight", Mon = "найм", Rus = "восемь", Saved = false },
                new WordItem { Eng = "nine", Mon = "ес", Rus = "девять", Saved = false },
                new WordItem { Eng = "ten", Mon = "арав", Rus = "десять", Saved = false }
            });

            RefreshGrid();
        }
        private void RefreshGrid()
        {
            string q = txtSearch.Text.Trim().ToLower();
            dgvWords.Rows.Clear();

            foreach (WordItem item in allWords)
            {
                if (showingSavedOnly && !item.Saved)
                    continue;

                bool match = string.IsNullOrEmpty(q)
                    || (item.Eng != null && item.Eng.ToLower().Contains(q))
                    || (item.Mon != null && item.Mon.ToLower().Contains(q))
                    || (item.Rus != null && item.Rus.ToLower().Contains(q));

                if (match)
                {
                    int rowIndex = dgvWords.Rows.Add(item.Eng, item.Mon, item.Rus);
                    dgvWords.Rows[rowIndex].Tag = item;
                }
            }
            if (dgvWords.Rows.Count > 0)
            {
                dgvWords.Rows[0].Selected = true;
                FillTextBoxesFromSelectedRow();
            }
            else
            {
                ClearInputs();
            }
        }

        private void FillTextBoxesFromSelectedRow()
        {
            if (dgvWords.SelectedRows.Count == 0) return;

            DataGridViewRow row = dgvWords.SelectedRows[0];
            txtEng.Text = row.Cells["colEng"].Value != null ? row.Cells["colEng"].Value.ToString() : "";
            txtMon.Text = row.Cells["colMon"].Value != null ? row.Cells["colMon"].Value.ToString() : "";
            txtRus.Text = row.Cells["colRus"].Value != null ? row.Cells["colRus"].Value.ToString() : "";
        }
        private void ClearInputs()
        {
            txtEng.Clear();
            txtMon.Clear();
            txtRus.Clear();
            txtEng.Focus();
        }
         private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            RefreshGrid();
        }
        private void dgvWords_SelectionChanged(object sender, EventArgs e)
        {
            FillTextBoxesFromSelectedRow();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string eng = txtEng.Text.Trim();
            string mon = txtMon.Text.Trim();
            string rus = txtRus.Text.Trim();

            if (string.IsNullOrEmpty(eng) || string.IsNullOrEmpty(mon) || string.IsNullOrEmpty(rus))
            {
                MessageBox.Show("Англи, Монгол, Орос үгсийг бүрэн оруулна уу.", "Анхаар", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            allWords.Add(new WordItem { Eng = eng, Mon = mon, Rus = rus, Saved = false });
            RefreshGrid();
            ClearInputs();
        }
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvWords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Засах үгээ хүснэгтээс сонгоно уу.", "Анхаар", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            WordItem item = dgvWords.SelectedRows[0].Tag as WordItem;
            if (item != null)
            {
                item.Eng = txtEng.Text.Trim();
                item.Mon = txtMon.Text.Trim();
                item.Rus = txtRus.Text.Trim();
                RefreshGrid();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvWords.SelectedRows.Count == 0)
            {
                MessageBox.Show("Устгах үгээ хүснэгтээс сонгоно уу.", "Анхаар", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult ans = MessageBox.Show("Сонгосон үгийг устгах уу?", "Баталгаажуулах", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (ans == DialogResult.Yes)
            {
                WordItem item = dgvWords.SelectedRows[0].Tag as WordItem;
                if (item != null)
                {
                    allWords.Remove(item);
                    RefreshGrid();
                    ClearInputs();
                }
            }
        }
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInputs();
        }

        private void btnSaveWord_Click(object sender, EventArgs e)
        {
            if (dgvWords.SelectedRows.Count == 0) return;

            WordItem item = dgvWords.SelectedRows[0].Tag as WordItem;
            if (item != null)
            {
                item.Saved = !item.Saved;
                MessageBox.Show(item.Saved ? "Үг санасан үгсэд нэмэгдлээ." : "Санасан үгсээс хасагдлаа.", "Мэдээлэл");
                RefreshGrid();
            }
        }
           private void btnSavedList_Click(object sender, EventArgs e)
        {
            showingSavedOnly = !showingSavedOnly;
            btnSavedList.Text = showingSavedOnly ? "Бүх үгс" : "Санасан үгс";
            RefreshGrid();
        }
        private void btnAbout_Click(object sender, EventArgs e)
        {
            string medeelel =
         "Толь бичиг\n" +
         "Хувилбар: 1.0.0.0\n\n" +
         "Англи – Монгол – Орос толь бичиг.\n\n" +
         "Оюутны код: M.IT24D030\n" +
         "Оюутан: Б.Дэлгэрмаа\n" +
         "Copyright © 2026";

            MessageBox.Show(
        medeelel,
        "Програмын тухай",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information
        );
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();


        }
    }
}
