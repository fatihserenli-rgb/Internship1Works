namespace UILayer.forms
{
    partial class MovieForm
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
            btnAllMovies = new Button();
            btnMyTopFive = new Button();
            btnSerialMovies = new Button();
            btnWatchBeforeDie = new Button();
            groupBox2 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            label5 = new Label();
            cmbSelectCategory = new ComboBox();
            label6 = new Label();
            txtSearch = new TextBox();
            radioButton1 = new RadioButton();
            radioButton2 = new RadioButton();
            listView1 = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnAllMovies);
            groupBox1.Controls.Add(btnMyTopFive);
            groupBox1.Controls.Add(btnSerialMovies);
            groupBox1.Controls.Add(btnWatchBeforeDie);
            groupBox1.Font = new Font("Segoe UI", 15F);
            groupBox1.Location = new Point(51, 115);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(399, 339);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Advices";
            // 
            // btnAllMovies
            // 
            btnAllMovies.Location = new Point(23, 267);
            btnAllMovies.Name = "btnAllMovies";
            btnAllMovies.Size = new Size(361, 51);
            btnAllMovies.TabIndex = 3;
            btnAllMovies.Text = "All Movies";
            btnAllMovies.UseVisualStyleBackColor = true;
            btnAllMovies.Click += btnAllMovies_Click;
            // 
            // btnMyTopFive
            // 
            btnMyTopFive.Location = new Point(23, 188);
            btnMyTopFive.Name = "btnMyTopFive";
            btnMyTopFive.Size = new Size(361, 50);
            btnMyTopFive.TabIndex = 2;
            btnMyTopFive.Text = "My Top Five";
            btnMyTopFive.UseVisualStyleBackColor = true;
            btnMyTopFive.Click += btnMyTopFive_Click;
            // 
            // btnSerialMovies
            // 
            btnSerialMovies.Location = new Point(23, 113);
            btnSerialMovies.Name = "btnSerialMovies";
            btnSerialMovies.Size = new Size(361, 51);
            btnSerialMovies.TabIndex = 1;
            btnSerialMovies.Text = "Serial Movies";
            btnSerialMovies.UseVisualStyleBackColor = true;
            btnSerialMovies.Click += btnSerialMovies_Click;
            // 
            // btnWatchBeforeDie
            // 
            btnWatchBeforeDie.Location = new Point(23, 42);
            btnWatchBeforeDie.Name = "btnWatchBeforeDie";
            btnWatchBeforeDie.Size = new Size(361, 51);
            btnWatchBeforeDie.TabIndex = 0;
            btnWatchBeforeDie.Text = "Watch Before Die";
            btnWatchBeforeDie.UseVisualStyleBackColor = true;
            btnWatchBeforeDie.Click += btnWatchBeforeDie_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(51, 495);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(399, 205);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // label4
            // 
            label4.Font = new Font("Segoe UI", 20F);
            label4.Location = new Point(221, 95);
            label4.Name = "label4";
            label4.Size = new Size(106, 90);
            label4.TabIndex = 3;
            label4.Text = "0";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Font = new Font("Segoe UI", 20F);
            label3.Location = new Point(61, 82);
            label3.Name = "label3";
            label3.Size = new Size(93, 103);
            label3.TabIndex = 2;
            label3.Text = "0";
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F);
            label2.Location = new Point(209, 50);
            label2.Name = "label2";
            label2.Size = new Size(139, 28);
            label2.TabIndex = 1;
            label2.Text = "Total Category";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F);
            label1.Location = new Point(50, 50);
            label1.Name = "label1";
            label1.Size = new Size(122, 28);
            label1.TabIndex = 0;
            label1.Text = "Total Movies";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 12F);
            label5.Location = new Point(51, 48);
            label5.Name = "label5";
            label5.Size = new Size(92, 28);
            label5.TabIndex = 2;
            label5.Text = "Category";
            // 
            // cmbSelectCategory
            // 
            cmbSelectCategory.Font = new Font("Segoe UI", 12F);
            cmbSelectCategory.FormattingEnabled = true;
            cmbSelectCategory.Location = new Point(149, 48);
            cmbSelectCategory.Name = "cmbSelectCategory";
            cmbSelectCategory.Size = new Size(286, 36);
            cmbSelectCategory.TabIndex = 3;
            cmbSelectCategory.SelectedIndexChanged += cmbSelectCategory_SelectedIndexChanged;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F);
            label6.Location = new Point(537, 44);
            label6.Name = "label6";
            label6.Size = new Size(70, 28);
            label6.TabIndex = 4;
            label6.Text = "Search";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(613, 49);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(498, 27);
            txtSearch.TabIndex = 5;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(1117, 52);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(177, 24);
            radioButton1.TabIndex = 6;
            radioButton1.TabStop = true;
            radioButton1.Text = "Asc Order by Duration";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(1300, 53);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(186, 24);
            radioButton2.TabIndex = 7;
            radioButton2.TabStop = true;
            radioButton2.Text = "Desc Order by Duration";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // listView1
            // 
            listView1.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4 });
            listView1.Location = new Point(490, 115);
            listView1.Name = "listView1";
            listView1.Size = new Size(1026, 575);
            listView1.TabIndex = 8;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "MovieID";
            columnHeader1.Width = 151;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "MovieName";
            columnHeader2.Width = 207;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Description";
            columnHeader3.Width = 425;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Duration";
            columnHeader4.Width = 118;
            // 
            // MovieForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1528, 712);
            Controls.Add(listView1);
            Controls.Add(radioButton2);
            Controls.Add(radioButton1);
            Controls.Add(txtSearch);
            Controls.Add(label6);
            Controls.Add(cmbSelectCategory);
            Controls.Add(label5);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "MovieForm";
            Text = "MovieForm";
            Load += MovieForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnAllMovies;
        private Button btnMyTopFive;
        private Button btnSerialMovies;
        private Button btnWatchBeforeDie;
        private GroupBox groupBox2;
        private Label label2;
        private Label label1;
        private Label label4;
        private Label label3;
        private Label label5;
        private ComboBox cmbSelectCategory;
        private Label label6;
        private TextBox txtSearch;
        private RadioButton radioButton1;
        private RadioButton radioButton2;
        private ListView listView1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
    }
}