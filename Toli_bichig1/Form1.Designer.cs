namespace Toli_bichig1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            label1 = new Label();
            txtSearch = new TextBox();
            btnSaveWord = new Button();
            btnSavedList = new Button();
            dgvWords = new DataGridView();
            colEng = new DataGridViewTextBoxColumn();
            colMon = new DataGridViewTextBoxColumn();
            colRus = new DataGridViewTextBoxColumn();
            label2 = new Label();
            txtEng = new TextBox();
            label3 = new Label();
            txtRus = new TextBox();
            label4 = new Label();
            txtMon = new TextBox();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnAbout = new Button();
            btnExit = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvWords).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 21);
            label1.Name = "label1";
            label1.Size = new Size(45, 20);
            label1.TabIndex = 0;
            label1.Text = "Хайх:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(63, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(515, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSaveWord
            // 
            btnSaveWord.Location = new Point(588, 17);
            btnSaveWord.Name = "btnSaveWord";
            btnSaveWord.Size = new Size(94, 29);
            btnSaveWord.TabIndex = 2;
            btnSaveWord.Text = "★ Санах";
            btnSaveWord.UseVisualStyleBackColor = true;
            btnSaveWord.Click += btnSaveWord_Click;
            // 
            // btnSavedList
            // 
            btnSavedList.Location = new Point(690, 17);
            btnSavedList.Name = "btnSavedList";
            btnSavedList.Size = new Size(98, 29);
            btnSavedList.TabIndex = 3;
            btnSavedList.Text = "Санасан үгс";
            btnSavedList.UseVisualStyleBackColor = true;
            btnSavedList.Click += btnSavedList_Click;
            // 
            // dgvWords
            // 
            dgvWords.AllowUserToAddRows = false;
            dgvWords.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvWords.Columns.AddRange(new DataGridViewColumn[] { colEng, colMon, colRus });
            dgvWords.Location = new Point(12, 58);
            dgvWords.MultiSelect = false;
            dgvWords.Name = "dgvWords";
            dgvWords.ReadOnly = true;
            dgvWords.RowHeadersWidth = 40;
            dgvWords.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvWords.Size = new Size(776, 216);
            dgvWords.TabIndex = 4;
            dgvWords.SelectionChanged += dgvWords_SelectionChanged;
            // 
            // colEng
            // 
            colEng.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colEng.HeaderText = "Англи";
            colEng.MinimumWidth = 6;
            colEng.Name = "colEng";
            colEng.ReadOnly = true;
            // 
            // colMon
            // 
            colMon.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colMon.HeaderText = "Монгол";
            colMon.MinimumWidth = 6;
            colMon.Name = "colMon";
            colMon.ReadOnly = true;
            // 
            // colRus
            // 
            colRus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            colRus.HeaderText = "Орос";
            colRus.MinimumWidth = 6;
            colRus.Name = "colRus";
            colRus.ReadOnly = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 330);
            label2.Name = "label2";
            label2.Size = new Size(54, 20);
            label2.TabIndex = 5;
            label2.Text = "Англи:";
            // 
            // txtEng
            // 
            txtEng.Location = new Point(72, 327);
            txtEng.Name = "txtEng";
            txtEng.Size = new Size(180, 27);
            txtEng.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(272, 330);
            label3.Name = "label3";
            label3.Size = new Size(48, 20);
            label3.TabIndex = 7;
            label3.Text = "Орос:";
            // 
            // txtRus
            // 
            txtRus.Location = new Point(326, 327);
            txtRus.Name = "txtRus";
            txtRus.Size = new Size(180, 27);
            txtRus.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(526, 330);
            label4.Name = "label4";
            label4.Size = new Size(66, 20);
            label4.TabIndex = 9;
            label4.Text = "Монгол:";
            // 
            // txtMon
            // 
            txtMon.Location = new Point(598, 327);
            txtMon.Name = "txtMon";
            txtMon.Size = new Size(190, 27);
            txtMon.TabIndex = 10;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(12, 376);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 30);
            btnAdd.TabIndex = 11;
            btnAdd.Text = "Нэмэх";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(116, 376);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 30);
            btnEdit.TabIndex = 12;
            btnEdit.Text = "Засах";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(220, 376);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 30);
            btnDelete.TabIndex = 13;
            btnDelete.Text = "Устгах";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(324, 376);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(94, 30);
            btnClear.TabIndex = 14;
            btnClear.Text = "Цэвэрлэх";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnAbout
            // 
            btnAbout.Location = new Point(590, 376);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new Size(94, 30);
            btnAbout.TabIndex = 15;
            btnAbout.Text = "Тухай";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(694, 376);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(94, 30);
            btnExit.TabIndex = 16;
            btnExit.Text = "Гарах";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 425);
            Controls.Add(btnExit);
            Controls.Add(btnAbout);
            Controls.Add(btnClear);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(txtMon);
            Controls.Add(label4);
            Controls.Add(txtRus);
            Controls.Add(label3);
            Controls.Add(txtEng);
            Controls.Add(label2);
            Controls.Add(dgvWords);
            Controls.Add(btnSavedList);
            Controls.Add(btnSaveWord);
            Controls.Add(txtSearch);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Толь бичиг";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvWords).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtSearch;
        private Button btnSaveWord;
        private Button btnSavedList;
        private DataGridView dgvWords;
        private DataGridViewTextBoxColumn colEng;
        private DataGridViewTextBoxColumn colMon;
        private DataGridViewTextBoxColumn colRus;
        private Label label2;
        private TextBox txtEng;
        private Label label3;
        private TextBox txtRus;
        private Label label4;
        private TextBox txtMon;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDelete;
        private Button btnClear;
        private Button btnAbout;
        private Button btnExit;
    }
}