namespace UILayer.forms
{
    partial class MoviesCategoriesForm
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
            btnUpdate = new Button();
            textBox5 = new TextBox();
            label5 = new Label();
            groupBoxDeleteCategory = new GroupBox();
            btnDelete = new Button();
            textBox2 = new TextBox();
            label2 = new Label();
            groupBoxCreateCategory = new GroupBox();
            textBox3 = new TextBox();
            label3 = new Label();
            btnAdd = new Button();
            textBox1 = new TextBox();
            label1 = new Label();
            button1 = new Button();
            label7 = new Label();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            listView2 = new ListView();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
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
            groupBoxUpdateCategory.Controls.Add(btnUpdate);
            groupBoxUpdateCategory.Controls.Add(textBox5);
            groupBoxUpdateCategory.Controls.Add(label5);
            groupBoxUpdateCategory.Font = new Font("Segoe UI", 12F);
            groupBoxUpdateCategory.Location = new Point(12, 424);
            groupBoxUpdateCategory.Name = "groupBoxUpdateCategory";
            groupBoxUpdateCategory.Size = new Size(477, 260);
            groupBoxUpdateCategory.TabIndex = 7;
            groupBoxUpdateCategory.TabStop = false;
            groupBoxUpdateCategory.Text = "Update MoviesCategories";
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
            label6.Size = new Size(120, 28);
            label6.TabIndex = 5;
            label6.Text = "Category ID:";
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
            label4.Size = new Size(107, 28);
            label4.TabIndex = 3;
            label4.Text = "Movied ID:";
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(239, 206);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(176, 48);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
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
            label5.Size = new Size(35, 28);
            label5.TabIndex = 0;
            label5.Text = "ID:";
            // 
            // groupBoxDeleteCategory
            // 
            groupBoxDeleteCategory.Controls.Add(btnDelete);
            groupBoxDeleteCategory.Controls.Add(textBox2);
            groupBoxDeleteCategory.Controls.Add(label2);
            groupBoxDeleteCategory.Font = new Font("Segoe UI", 12F);
            groupBoxDeleteCategory.Location = new Point(12, 242);
            groupBoxDeleteCategory.Name = "groupBoxDeleteCategory";
            groupBoxDeleteCategory.Size = new Size(477, 176);
            groupBoxDeleteCategory.TabIndex = 6;
            groupBoxDeleteCategory.TabStop = false;
            groupBoxDeleteCategory.Text = "Delete MoviesCategories";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(239, 103);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(176, 48);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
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
            label2.Size = new Size(35, 28);
            label2.TabIndex = 0;
            label2.Text = "ID:";
            // 
            // groupBoxCreateCategory
            // 
            groupBoxCreateCategory.Controls.Add(textBox3);
            groupBoxCreateCategory.Controls.Add(label3);
            groupBoxCreateCategory.Controls.Add(btnAdd);
            groupBoxCreateCategory.Controls.Add(textBox1);
            groupBoxCreateCategory.Controls.Add(label1);
            groupBoxCreateCategory.Font = new Font("Segoe UI", 12F);
            groupBoxCreateCategory.Location = new Point(12, 12);
            groupBoxCreateCategory.Name = "groupBoxCreateCategory";
            groupBoxCreateCategory.Size = new Size(477, 208);
            groupBoxCreateCategory.TabIndex = 5;
            groupBoxCreateCategory.TabStop = false;
            groupBoxCreateCategory.Text = "Add MoviesCategories";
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
            label3.Size = new Size(120, 28);
            label3.TabIndex = 3;
            label3.Text = "Category ID:";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(239, 154);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(176, 48);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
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
            label1.Size = new Size(95, 28);
            label1.TabIndex = 0;
            label1.Text = "Movie ID:";
            // 
            // button1
            // 
            button1.Location = new Point(532, 36);
            button1.Name = "button1";
            button1.Size = new Size(297, 47);
            button1.TabIndex = 8;
            button1.Text = "Bring The MoviesCategories";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.ForeColor = Color.Crimson;
            label7.Location = new Point(580, 95);
            label7.Name = "label7";
            label7.Size = new Size(192, 20);
            label7.TabIndex = 9;
            label7.Text = "Double Click List for Details";
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3 });
            listView1.FullRowSelect = true;
            listView1.Location = new Point(495, 137);
            listView1.Name = "listView1";
            listView1.Size = new Size(414, 547);
            listView1.TabIndex = 10;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            listView1.MouseDoubleClick += listView1_MouseDoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "ID";
            columnHeader1.Width = 66;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Movie ID";
            columnHeader2.Width = 91;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Category ID";
            columnHeader3.Width = 102;
            // 
            // listView2
            // 
            listView2.Columns.AddRange(new ColumnHeader[] { columnHeader4, columnHeader5, columnHeader6, columnHeader7, columnHeader8 });
            listView2.Location = new Point(915, 137);
            listView2.Name = "listView2";
            listView2.Size = new Size(572, 547);
            listView2.TabIndex = 11;
            listView2.UseCompatibleStateImageBehavior = false;
            listView2.View = View.Details;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "TheaterId";
            columnHeader4.Width = 66;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "MovieId";
            columnHeader5.Width = 102;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "MovieName";
            columnHeader6.Width = 91;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "CategoryId";
            columnHeader7.Width = 72;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "CategoryName";
            columnHeader8.Width = 94;
            // 
            // MoviesCategoriesForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1499, 720);
            Controls.Add(listView2);
            Controls.Add(listView1);
            Controls.Add(label7);
            Controls.Add(button1);
            Controls.Add(groupBoxUpdateCategory);
            Controls.Add(groupBoxDeleteCategory);
            Controls.Add(groupBoxCreateCategory);
            Name = "MoviesCategoriesForm";
            Text = "MoviesCategoriesForm";
            groupBoxUpdateCategory.ResumeLayout(false);
            groupBoxUpdateCategory.PerformLayout();
            groupBoxDeleteCategory.ResumeLayout(false);
            groupBoxDeleteCategory.PerformLayout();
            groupBoxCreateCategory.ResumeLayout(false);
            groupBoxCreateCategory.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBoxUpdateCategory;
        private TextBox textBox4;
        private Label label4;
        private Button btnUpdate;
        private TextBox textBox5;
        private Label label5;
        private GroupBox groupBoxDeleteCategory;
        private Button btnDelete;
        private TextBox textBox2;
        private Label label2;
        private GroupBox groupBoxCreateCategory;
        private TextBox textBox3;
        private Label label3;
        private Button btnAdd;
        private TextBox textBox1;
        private Label label1;
        private TextBox textBox6;
        private Label label6;
        private Button button1;
        private Label label7;
        private ListView listView1;
        private ListView listView2;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
    }
}