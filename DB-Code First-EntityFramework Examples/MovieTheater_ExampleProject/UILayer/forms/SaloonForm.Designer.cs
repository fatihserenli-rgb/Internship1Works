namespace UILayer.forms
{
    partial class SaloonForm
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
            groupBoxUpdateCategory = new GroupBox();
            textBox6 = new TextBox();
            label6 = new Label();
            textBox4 = new TextBox();
            label4 = new Label();
            btnUpdateSaloon = new Button();
            textBox5 = new TextBox();
            label5 = new Label();
            groupBoxDeleteCategory = new GroupBox();
            btnDeleteSaloon = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            groupBoxCreateCategory = new GroupBox();
            textBox3 = new TextBox();
            label3 = new Label();
            btnAddSaloon = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            btnBringSessions = new Button();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            groupBoxUpdateCategory.SuspendLayout();
            groupBoxDeleteCategory.SuspendLayout();
            groupBoxCreateCategory.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxUpdateCategory
            // 
            groupBoxUpdateCategory.Controls.Add(textBox6);
            groupBoxUpdateCategory.Controls.Add(label6);
            groupBoxUpdateCategory.Controls.Add(textBox4);
            groupBoxUpdateCategory.Controls.Add(label4);
            groupBoxUpdateCategory.Controls.Add(btnUpdateSaloon);
            groupBoxUpdateCategory.Controls.Add(textBox5);
            groupBoxUpdateCategory.Controls.Add(label5);
            groupBoxUpdateCategory.Font = new Font("Segoe UI", 12F);
            groupBoxUpdateCategory.Location = new Point(26, 445);
            groupBoxUpdateCategory.Name = "groupBoxUpdateCategory";
            groupBoxUpdateCategory.Size = new Size(477, 260);
            groupBoxUpdateCategory.TabIndex = 10;
            groupBoxUpdateCategory.TabStop = false;
            groupBoxUpdateCategory.Text = "Update Saloon";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(193, 159);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(263, 34);
            textBox6.TabIndex = 6;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(34, 159);
            label6.Name = "label6";
            label6.Size = new Size(91, 28);
            label6.TabIndex = 5;
            label6.Text = "Capacity:";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(193, 95);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(263, 34);
            textBox4.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 98);
            label4.Name = "label4";
            label4.Size = new Size(134, 28);
            label4.TabIndex = 3;
            label4.Text = "Saloon Name:";
            // 
            // btnUpdateSaloon
            // 
            btnUpdateSaloon.Location = new Point(239, 206);
            btnUpdateSaloon.Name = "btnUpdateSaloon";
            btnUpdateSaloon.Size = new Size(176, 48);
            btnUpdateSaloon.TabIndex = 2;
            btnUpdateSaloon.Text = "Update Saloon";
            btnUpdateSaloon.UseVisualStyleBackColor = true;
            btnUpdateSaloon.Click += btnUpdateSaloon_Click;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(193, 43);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(263, 34);
            textBox5.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(34, 43);
            label5.Name = "label5";
            label5.Size = new Size(101, 28);
            label5.TabIndex = 0;
            label5.Text = "Saloon ID:";
            // 
            // groupBoxDeleteCategory
            // 
            groupBoxDeleteCategory.Controls.Add(btnDeleteSaloon);
            groupBoxDeleteCategory.Controls.Add(textBox2);
            groupBoxDeleteCategory.Controls.Add(label2);
            groupBoxDeleteCategory.Font = new Font("Segoe UI", 12F);
            groupBoxDeleteCategory.Location = new Point(26, 241);
            groupBoxDeleteCategory.Name = "groupBoxDeleteCategory";
            groupBoxDeleteCategory.Size = new Size(477, 176);
            groupBoxDeleteCategory.TabIndex = 9;
            groupBoxDeleteCategory.TabStop = false;
            groupBoxDeleteCategory.Text = "Delete Saloon";
            // 
            // btnDeleteSaloon
            // 
            btnDeleteSaloon.Location = new Point(239, 103);
            btnDeleteSaloon.Name = "btnDeleteSaloon";
            btnDeleteSaloon.Size = new Size(176, 48);
            btnDeleteSaloon.TabIndex = 2;
            btnDeleteSaloon.Text = "Delete Saloon";
            btnDeleteSaloon.UseVisualStyleBackColor = true;
            btnDeleteSaloon.Click += btnDeleteSaloon_Click;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(193, 43);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(263, 34);
            textBox2.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(34, 43);
            label2.Name = "label2";
            label2.Size = new Size(101, 28);
            label2.TabIndex = 0;
            label2.Text = "Saloon ID:";
            // 
            // groupBoxCreateCategory
            // 
            groupBoxCreateCategory.Controls.Add(textBox3);
            groupBoxCreateCategory.Controls.Add(label3);
            groupBoxCreateCategory.Controls.Add(btnAddSaloon);
            groupBoxCreateCategory.Controls.Add(textBox1);
            groupBoxCreateCategory.Controls.Add(label1);
            groupBoxCreateCategory.Font = new Font("Segoe UI", 12F);
            groupBoxCreateCategory.Location = new Point(26, 12);
            groupBoxCreateCategory.Name = "groupBoxCreateCategory";
            groupBoxCreateCategory.Size = new Size(477, 208);
            groupBoxCreateCategory.TabIndex = 8;
            groupBoxCreateCategory.TabStop = false;
            groupBoxCreateCategory.Text = "Add Saloon";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(193, 96);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(263, 34);
            textBox3.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 96);
            label3.Name = "label3";
            label3.Size = new Size(91, 28);
            label3.TabIndex = 3;
            label3.Text = "Capacity:";
            // 
            // btnAddSaloon
            // 
            btnAddSaloon.Location = new Point(239, 154);
            btnAddSaloon.Name = "btnAddSaloon";
            btnAddSaloon.Size = new Size(176, 48);
            btnAddSaloon.TabIndex = 2;
            btnAddSaloon.Text = "Add Saloon";
            btnAddSaloon.UseVisualStyleBackColor = true;
            btnAddSaloon.Click += btnAddSaloon_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(193, 43);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(263, 34);
            textBox1.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 43);
            label1.Name = "label1";
            label1.Size = new Size(134, 28);
            label1.TabIndex = 0;
            label1.Text = "Saloon Name:";
            // 
            // btnBringSessions
            // 
            btnBringSessions.Font = new Font("Segoe UI", 15F);
            btnBringSessions.Location = new Point(545, 42);
            btnBringSessions.Name = "btnBringSessions";
            btnBringSessions.Size = new Size(493, 47);
            btnBringSessions.TabIndex = 11;
            btnBringSessions.Text = "Bring The Saloons";
            btnBringSessions.UseVisualStyleBackColor = true;
            btnBringSessions.Click += btnBringSessions_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listView1.Location = new Point(545, 95);
            listView1.Name = "listView1";
            listView1.Size = new Size(493, 610);
            listView1.TabIndex = 12;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "SaloonID";
            columnHeader1.Width = 117;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "SaloonName";
            columnHeader2.Width = 121;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Capacity";
            columnHeader3.Width = 131;
            // 
            // SaloonForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1086, 748);
            Controls.Add(listView1);
            Controls.Add(btnBringSessions);
            Controls.Add(groupBoxUpdateCategory);
            Controls.Add(groupBoxDeleteCategory);
            Controls.Add(groupBoxCreateCategory);
            Name = "SaloonForm";
            Text = "SaloonForm";
            groupBoxUpdateCategory.ResumeLayout(false);
            groupBoxUpdateCategory.PerformLayout();
            groupBoxDeleteCategory.ResumeLayout(false);
            groupBoxDeleteCategory.PerformLayout();
            groupBoxCreateCategory.ResumeLayout(false);
            groupBoxCreateCategory.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxUpdateCategory;
        private TextBox textBox6;
        private Label label6;
        private TextBox textBox4;
        private Label label4;
        private Button btnUpdateSaloon;
        private TextBox textBox5;
        private Label label5;
        private GroupBox groupBoxDeleteCategory;
        private Button btnDeleteSaloon;
        private TextBox textBox2;
        private Label label2;
        private GroupBox groupBoxCreateCategory;
        private TextBox textBox3;
        private Label label3;
        private Button btnAddSaloon;
        private TextBox textBox1;
        private Label label1;
        private Button btnBringSessions;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
    }
}