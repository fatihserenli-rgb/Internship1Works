namespace UILayer.Forms
{
    partial class PersonelYonetimiForm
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
            cmbRole = new ComboBox();
            btnAdd = new Button();
            txtPassword = new TextBox();
            txtUserName = new TextBox();
            txtLastName = new TextBox();
            txtFirstName = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dgvUsers = new DataGridView();
            btnEdit = new Button();
            btnDelete = new Button();
            groupBox2 = new GroupBox();
            chkIsActive = new RadioButton();
            btnCancel = new Button();
            cmbSelectedRole = new ComboBox();
            btnUpdate = new Button();
            txtSelectedPassword = new TextBox();
            txtSelectedUserName = new TextBox();
            txtSelectedLastName = new TextBox();
            txtSelectedFirstName = new TextBox();
            label11 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(cmbRole);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(txtPassword);
            groupBox1.Controls.Add(txtUserName);
            groupBox1.Controls.Add(txtLastName);
            groupBox1.Controls.Add(txtFirstName);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(27, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(323, 377);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Yeni Personel Ekle";
            // 
            // cmbRole
            // 
            cmbRole.FormattingEnabled = true;
            cmbRole.Location = new Point(106, 240);
            cmbRole.Name = "cmbRole";
            cmbRole.Size = new Size(201, 28);
            cmbRole.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(107, 294);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(129, 64);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Ekle";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(107, 190);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 27);
            txtPassword.TabIndex = 3;
            // 
            // txtUserName
            // 
            txtUserName.Location = new Point(106, 138);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(201, 27);
            txtUserName.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(106, 85);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(201, 27);
            txtLastName.TabIndex = 3;
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(106, 37);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(201, 27);
            txtFirstName.TabIndex = 3;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(21, 242);
            label5.Name = "label5";
            label5.Size = new Size(79, 20);
            label5.TabIndex = 1;
            label5.Text = "Yetki (Rol):";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(59, 190);
            label4.Name = "label4";
            label4.Size = new Size(42, 20);
            label4.TabIndex = 1;
            label4.Text = "Şifre:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 141);
            label3.Name = "label3";
            label3.Size = new Size(95, 20);
            label3.TabIndex = 1;
            label3.Text = "Kullanıcı Adı:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(38, 84);
            label2.Name = "label2";
            label2.Size = new Size(63, 20);
            label2.TabIndex = 0;
            label2.Text = "Soy Adı:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(59, 37);
            label1.Name = "label1";
            label1.Size = new Size(35, 20);
            label1.TabIndex = 0;
            label1.Text = "Adı:";
            // 
            // dgvUsers
            // 
            dgvUsers.AllowUserToAddRows = false;
            dgvUsers.AllowUserToDeleteRows = false;
            dgvUsers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUsers.Location = new Point(381, 61);
            dgvUsers.MultiSelect = false;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.ReadOnly = true;
            dgvUsers.RowHeadersWidth = 51;
            dgvUsers.Size = new Size(840, 544);
            dgvUsers.TabIndex = 1;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(408, 611);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(221, 113);
            btnEdit.TabIndex = 2;
            btnEdit.Text = "Seçili Personeli Düzenle";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(952, 611);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(209, 113);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Seçili Personeli Sil";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(chkIsActive);
            groupBox2.Controls.Add(btnCancel);
            groupBox2.Controls.Add(cmbSelectedRole);
            groupBox2.Controls.Add(btnUpdate);
            groupBox2.Controls.Add(txtSelectedPassword);
            groupBox2.Controls.Add(txtSelectedUserName);
            groupBox2.Controls.Add(txtSelectedLastName);
            groupBox2.Controls.Add(txtSelectedFirstName);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Location = new Point(27, 395);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(323, 401);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "Personeli Düzenle";
            groupBox2.Visible = false;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Location = new Point(192, 287);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(17, 16);
            chkIsActive.TabIndex = 6;
            chkIsActive.TabStop = true;
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(192, 331);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(115, 64);
            btnCancel.TabIndex = 5;
            btnCancel.Text = "VazGeç";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // cmbSelectedRole
            // 
            cmbSelectedRole.FormattingEnabled = true;
            cmbSelectedRole.Location = new Point(106, 240);
            cmbSelectedRole.Name = "cmbSelectedRole";
            cmbSelectedRole.Size = new Size(201, 28);
            cmbSelectedRole.TabIndex = 4;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(21, 331);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(129, 64);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Güncelle";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtSelectedPassword
            // 
            txtSelectedPassword.Location = new Point(107, 190);
            txtSelectedPassword.Name = "txtSelectedPassword";
            txtSelectedPassword.PasswordChar = '*';
            txtSelectedPassword.Size = new Size(200, 27);
            txtSelectedPassword.TabIndex = 3;
            // 
            // txtSelectedUserName
            // 
            txtSelectedUserName.Location = new Point(106, 138);
            txtSelectedUserName.Name = "txtSelectedUserName";
            txtSelectedUserName.Size = new Size(201, 27);
            txtSelectedUserName.TabIndex = 3;
            // 
            // txtSelectedLastName
            // 
            txtSelectedLastName.Location = new Point(106, 85);
            txtSelectedLastName.Name = "txtSelectedLastName";
            txtSelectedLastName.Size = new Size(201, 27);
            txtSelectedLastName.TabIndex = 3;
            // 
            // txtSelectedFirstName
            // 
            txtSelectedFirstName.Location = new Point(106, 37);
            txtSelectedFirstName.Name = "txtSelectedFirstName";
            txtSelectedFirstName.Size = new Size(201, 27);
            txtSelectedFirstName.TabIndex = 3;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(22, 283);
            label11.Name = "label11";
            label11.Size = new Size(156, 20);
            label11.TabIndex = 1;
            label11.Text = "Aktif Çalışma Durumu:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(21, 242);
            label6.Name = "label6";
            label6.Size = new Size(79, 20);
            label6.TabIndex = 1;
            label6.Text = "Yetki (Rol):";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(59, 190);
            label7.Name = "label7";
            label7.Size = new Size(42, 20);
            label7.TabIndex = 1;
            label7.Text = "Şifre:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(6, 141);
            label8.Name = "label8";
            label8.Size = new Size(95, 20);
            label8.TabIndex = 1;
            label8.Text = "Kullanıcı Adı:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(38, 84);
            label9.Name = "label9";
            label9.Size = new Size(63, 20);
            label9.TabIndex = 0;
            label9.Text = "Soy Adı:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(59, 37);
            label10.Name = "label10";
            label10.Size = new Size(35, 20);
            label10.TabIndex = 0;
            label10.Text = "Adı:";
            // 
            // PersonelYonetimiForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1265, 808);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(dgvUsers);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "PersonelYonetimiForm";
            Text = "PersonelYonetimiForm";
            Load += PersonelYonetimiForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cmbRole;
        private Button btnAdd;
        private TextBox txtPassword;
        private TextBox txtUserName;
        private TextBox txtLastName;
        private TextBox txtFirstName;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvUsers;
        private Button btnEdit;
        private Button btnDelete;
        private GroupBox groupBox2;
        private ComboBox cmbSelectedRole;
        private Button btnUpdate;
        private TextBox txtSelectedPassword;
        private TextBox txtSelectedUserName;
        private TextBox txtSelectedLastName;
        private TextBox txtSelectedFirstName;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Button btnCancel;
        private RadioButton chkIsActive;
        private Label label11;
    }
}