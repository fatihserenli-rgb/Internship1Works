namespace UILayer.Forms
{
    partial class TedarikciYonetimForm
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
            label3 = new Label();
            btnAdd = new Button();
            mskPhone = new MaskedTextBox();
            txtContactName = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtCompanyName = new TextBox();
            dgvSuppliers = new DataGridView();
            btnEdit = new Button();
            btnDelete = new Button();
            groupBox2 = new GroupBox();
            label4 = new Label();
            btnCancel = new Button();
            btnUpdate = new Button();
            SelectedmskPhone = new MaskedTextBox();
            txtSelectedContactName = new TextBox();
            label5 = new Label();
            label6 = new Label();
            txtSelectedCompanyName = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(mskPhone);
            groupBox1.Controls.Add(txtContactName);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtCompanyName);
            groupBox1.Location = new Point(28, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(397, 297);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Yeni Tedarikçi Tanımla";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(11, 152);
            label3.Name = "label3";
            label3.Size = new Size(128, 20);
            label3.TabIndex = 6;
            label3.Text = "Telefon Numarası:";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(165, 214);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(133, 57);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // mskPhone
            // 
            mskPhone.Location = new Point(145, 145);
            mskPhone.Mask = "(999) 000-0000";
            mskPhone.Name = "mskPhone";
            mskPhone.Size = new Size(235, 27);
            mskPhone.TabIndex = 4;
            // 
            // txtContactName
            // 
            txtContactName.Location = new Point(145, 93);
            txtContactName.Name = "txtContactName";
            txtContactName.Size = new Size(235, 27);
            txtContactName.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(61, 96);
            label2.Name = "label2";
            label2.Size = new Size(78, 20);
            label2.TabIndex = 1;
            label2.Text = "Yetkili Kişi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(61, 43);
            label1.Name = "label1";
            label1.Size = new Size(76, 20);
            label1.TabIndex = 1;
            label1.Text = "Firma Adı:";
            // 
            // txtCompanyName
            // 
            txtCompanyName.Location = new Point(143, 36);
            txtCompanyName.Name = "txtCompanyName";
            txtCompanyName.Size = new Size(235, 27);
            txtCompanyName.TabIndex = 0;
            // 
            // dgvSuppliers
            // 
            dgvSuppliers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvSuppliers.Location = new Point(482, 55);
            dgvSuppliers.MultiSelect = false;
            dgvSuppliers.Name = "dgvSuppliers";
            dgvSuppliers.ReadOnly = true;
            dgvSuppliers.RowHeadersWidth = 51;
            dgvSuppliers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSuppliers.Size = new Size(997, 555);
            dgvSuppliers.TabIndex = 1;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(482, 618);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(255, 99);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Seçili Tedarikçiyi Düzenle";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(1229, 618);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(250, 103);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Seçili Tedarikçiyi Sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(btnCancel);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(SelectedmskPhone);
            groupBox2.Controls.Add(txtSelectedContactName);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(txtSelectedCompanyName);
            groupBox2.Location = new Point(28, 349);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(397, 297);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Tedarikçiyi Güncelle";
            groupBox2.Visible = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(11, 152);
            label4.Name = "label4";
            label4.Size = new Size(128, 20);
            label4.TabIndex = 6;
            label4.Text = "Telefon Numarası:";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(22, 201);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(156, 77);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "Vazgeç";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(224, 201);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(156, 77);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // SelectedmskPhone
            // 
            SelectedmskPhone.Location = new Point(145, 145);
            SelectedmskPhone.Mask = "(999) 000-0000";
            SelectedmskPhone.Name = "SelectedmskPhone";
            SelectedmskPhone.Size = new Size(235, 27);
            SelectedmskPhone.TabIndex = 4;
            // 
            // txtSelectedContactName
            // 
            txtSelectedContactName.Location = new Point(145, 93);
            txtSelectedContactName.Name = "txtSelectedContactName";
            txtSelectedContactName.Size = new Size(235, 27);
            txtSelectedContactName.TabIndex = 2;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(61, 96);
            label5.Name = "label5";
            label5.Size = new Size(78, 20);
            label5.TabIndex = 1;
            label5.Text = "Yetkili Kişi:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(61, 43);
            label6.Name = "label6";
            label6.Size = new Size(76, 20);
            label6.TabIndex = 1;
            label6.Text = "Firma Adı:";
            // 
            // txtSelectedCompanyName
            // 
            txtSelectedCompanyName.Location = new Point(143, 36);
            txtSelectedCompanyName.Name = "txtSelectedCompanyName";
            txtSelectedCompanyName.Size = new Size(235, 27);
            txtSelectedCompanyName.TabIndex = 0;
            // 
            // TedarikciYonetimForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1498, 792);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(dgvSuppliers);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "TedarikciYonetimForm";
            Text = "TedarikciYonetimForm";
            Load += TedarikciYonetimForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSuppliers).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private TextBox txtCompanyName;
        private TextBox txtContactName;
        private Label label2;
        private Label label1;
        private MaskedTextBox mskPhone;
        private Label label3;
        private Button btnAdd;
        private DataGridView dgvSuppliers;
        private Button btnEdit;
        private Button btnDelete;
        private GroupBox groupBox2;
        private Label label4;
        private Button btnCancel;
        private Button btnUpdate;
        private MaskedTextBox SelectedmskPhone;
        private TextBox txtSelectedContactName;
        private Label label5;
        private Label label6;
        private TextBox txtSelectedCompanyName;
    }
}