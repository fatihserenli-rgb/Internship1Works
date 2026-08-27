namespace UILayer.forms
{
    partial class CategoryForm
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
            groupBoxCreateCategory = new GroupBox();
            btnAddCategory = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            groupBoxDeleteCategory = new GroupBox();
            textBox3 = new TextBox();
            label3 = new Label();
            btnDeleteCategory = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            groupBoxUpdateCategory = new GroupBox();
            textBox4 = new TextBox();
            label4 = new Label();
            btnUpdateCategory = new Button();
            textBox5 = new TextBox();
            label5 = new Label();
            btnBringCategories = new Button();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            groupBoxCreateCategory.SuspendLayout();
            groupBoxDeleteCategory.SuspendLayout();
            groupBoxUpdateCategory.SuspendLayout();
            SuspendLayout();
            // 
            // groupBoxCreateCategory
            // 
            groupBoxCreateCategory.Controls.Add(btnAddCategory);
            groupBoxCreateCategory.Controls.Add(textBox1);
            groupBoxCreateCategory.Controls.Add(label1);
            groupBoxCreateCategory.Font = new Font("Segoe UI", 12F);
            groupBoxCreateCategory.Location = new Point(12, 12);
            groupBoxCreateCategory.Name = "groupBoxCreateCategory";
            groupBoxCreateCategory.Size = new Size(477, 182);
            groupBoxCreateCategory.TabIndex = 0;
            groupBoxCreateCategory.TabStop = false;
            groupBoxCreateCategory.Text = "Create Category";
            // 
            // btnAddCategory
            // 
            btnAddCategory.Location = new Point(239, 128);
            btnAddCategory.Name = "btnAddCategory";
            btnAddCategory.Size = new Size(176, 48);
            btnAddCategory.TabIndex = 2;
            btnAddCategory.Text = "Add Category";
            btnAddCategory.UseVisualStyleBackColor = true;
            btnAddCategory.Click += btnAddCategory_Click;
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
            label1.Size = new Size(153, 28);
            label1.TabIndex = 0;
            label1.Text = "Category Name:";
            // 
            // groupBoxDeleteCategory
            // 
            groupBoxDeleteCategory.Controls.Add(textBox3);
            groupBoxDeleteCategory.Controls.Add(label3);
            groupBoxDeleteCategory.Controls.Add(btnDeleteCategory);
            groupBoxDeleteCategory.Controls.Add(textBox2);
            groupBoxDeleteCategory.Controls.Add(label2);
            groupBoxDeleteCategory.Font = new Font("Segoe UI", 12F);
            groupBoxDeleteCategory.Location = new Point(12, 200);
            groupBoxDeleteCategory.Name = "groupBoxDeleteCategory";
            groupBoxDeleteCategory.Size = new Size(477, 230);
            groupBoxDeleteCategory.TabIndex = 3;
            groupBoxDeleteCategory.TabStop = false;
            groupBoxDeleteCategory.Text = "Delete Category";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(193, 108);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(263, 34);
            textBox3.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(34, 114);
            label3.Name = "label3";
            label3.Size = new Size(153, 28);
            label3.TabIndex = 3;
            label3.Text = "Category Name:";
            // 
            // btnDeleteCategory
            // 
            btnDeleteCategory.Location = new Point(239, 182);
            btnDeleteCategory.Name = "btnDeleteCategory";
            btnDeleteCategory.Size = new Size(176, 48);
            btnDeleteCategory.TabIndex = 2;
            btnDeleteCategory.Text = "Delete Category";
            btnDeleteCategory.UseVisualStyleBackColor = true;
            btnDeleteCategory.Click += btnDeleteCategory_Click;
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
            label2.Size = new Size(120, 28);
            label2.TabIndex = 0;
            label2.Text = "Category ID:";
            // 
            // groupBoxUpdateCategory
            // 
            groupBoxUpdateCategory.Controls.Add(textBox4);
            groupBoxUpdateCategory.Controls.Add(label4);
            groupBoxUpdateCategory.Controls.Add(btnUpdateCategory);
            groupBoxUpdateCategory.Controls.Add(textBox5);
            groupBoxUpdateCategory.Controls.Add(label5);
            groupBoxUpdateCategory.Font = new Font("Segoe UI", 12F);
            groupBoxUpdateCategory.Location = new Point(12, 454);
            groupBoxUpdateCategory.Name = "groupBoxUpdateCategory";
            groupBoxUpdateCategory.Size = new Size(477, 230);
            groupBoxUpdateCategory.TabIndex = 4;
            groupBoxUpdateCategory.TabStop = false;
            groupBoxUpdateCategory.Text = "Update Category";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(193, 123);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(263, 34);
            textBox4.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(34, 123);
            label4.Name = "label4";
            label4.Size = new Size(153, 28);
            label4.TabIndex = 3;
            label4.Text = "Category Name:";
            // 
            // btnUpdateCategory
            // 
            btnUpdateCategory.Location = new Point(239, 182);
            btnUpdateCategory.Name = "btnUpdateCategory";
            btnUpdateCategory.Size = new Size(176, 48);
            btnUpdateCategory.TabIndex = 2;
            btnUpdateCategory.Text = "Update Category";
            btnUpdateCategory.UseVisualStyleBackColor = true;
            btnUpdateCategory.Click += btnUpdateCategory_Click;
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
            label5.Size = new Size(120, 28);
            label5.TabIndex = 0;
            label5.Text = "Category ID:";
            // 
            // btnBringCategories
            // 
            btnBringCategories.Font = new Font("Segoe UI", 15F);
            btnBringCategories.Location = new Point(521, 28);
            btnBringCategories.Name = "btnBringCategories";
            btnBringCategories.Size = new Size(746, 49);
            btnBringCategories.TabIndex = 5;
            btnBringCategories.Text = "Bring The Categories";
            btnBringCategories.UseVisualStyleBackColor = true;
            btnBringCategories.Click += btnBringCategories_Click;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2 });
            listView1.Location = new Point(521, 83);
            listView1.Name = "listView1";
            listView1.Size = new Size(746, 601);
            listView1.TabIndex = 6;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "CategoryID";
            columnHeader1.Width = 235;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "CategoryName";
            columnHeader2.Width = 306;
            // 
            // CategoryForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1276, 696);
            Controls.Add(listView1);
            Controls.Add(btnBringCategories);
            Controls.Add(groupBoxUpdateCategory);
            Controls.Add(groupBoxDeleteCategory);
            Controls.Add(groupBoxCreateCategory);
            Name = "CategoryForm";
            Text = "CategoryForm";
            groupBoxCreateCategory.ResumeLayout(false);
            groupBoxCreateCategory.PerformLayout();
            groupBoxDeleteCategory.ResumeLayout(false);
            groupBoxDeleteCategory.PerformLayout();
            groupBoxUpdateCategory.ResumeLayout(false);
            groupBoxUpdateCategory.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBoxCreateCategory;
        private Label label1;
        private Button btnAddCategory;
        private TextBox textBox1;
        private GroupBox groupBoxDeleteCategory;
        private TextBox textBox3;
        private Label label3;
        private Button btnDeleteCategory;
        private TextBox textBox2;
        private Label label2;
        private GroupBox groupBoxUpdateCategory;
        private TextBox textBox4;
        private Label label4;
        private Button btnUpdateCategory;
        private TextBox textBox5;
        private Label label5;
        private Button btnBringCategories;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
    }
}