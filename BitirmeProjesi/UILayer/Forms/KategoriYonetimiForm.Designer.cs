namespace UILayer.Forms
{
    partial class KategoriYonetimiForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnAdd = new Button();
            label2 = new Label();
            label1 = new Label();
            txtNewDescription = new TextBox();
            txtNewCategoryName = new TextBox();
            btnUpdate = new Button();
            groupBox2 = new GroupBox();
            btnDelete = new Button();
            dgvCategories = new DataGridView();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtNewDescription);
            groupBox1.Controls.Add(txtNewCategoryName);
            groupBox1.Location = new Point(30, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(339, 236);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Yeni Kategori Oluştur";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(50, 150);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(226, 80);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Oluştur";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(35, 102);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Açıklama:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 50);
            label1.Name = "label1";
            label1.Size = new Size(96, 20);
            label1.TabIndex = 1;
            label1.Text = "Kategori Adı:";
            // 
            // txtNewDescription
            // 
            txtNewDescription.Location = new Point(114, 99);
            txtNewDescription.Name = "txtNewDescription";
            txtNewDescription.Size = new Size(207, 27);
            txtNewDescription.TabIndex = 0;
            // 
            // txtNewCategoryName
            // 
            txtNewCategoryName.Location = new Point(114, 50);
            txtNewCategoryName.Name = "txtNewCategoryName";
            txtNewCategoryName.Size = new Size(207, 27);
            txtNewCategoryName.TabIndex = 0;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(16, 452);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(224, 83);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Değişiklikleri Kaydet";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnDelete);
            groupBox2.Controls.Add(dgvCategories);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Location = new Point(407, 31);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(790, 556);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Kategoriler";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(561, 452);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(223, 83);
            btnDelete.TabIndex = 1;
            btnDelete.Text = "Seçili Kategorileri Sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvCategories
            // 
            dgvCategories.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCategories.Location = new Point(16, 26);
            dgvCategories.Name = "dgvCategories";
            dgvCategories.RowHeadersWidth = 51;
            dgvCategories.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCategories.Size = new Size(768, 406);
            dgvCategories.TabIndex = 0;
            // 
            // KategoriYonetimiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1248, 755);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "KategoriYonetimiForm";
            Text = "KategoriYonetimiForm";
            Load += KategoriYonetimiForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label1;
        private TextBox txtNewCategoryName;
        private Button btnUpdate;
        private Button btnAdd;
        private Label label2;
        private TextBox txtNewDescription;
        private GroupBox groupBox2;
        private DataGridView dgvCategories;
        private Button btnDelete;
    }
}