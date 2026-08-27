namespace UILayer.Forms
{
    partial class YeniSorunBildirForm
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
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            label3 = new Label();
            chkIsAppIssue = new RadioButton();
            btnSubmitTicket = new Button();
            label2 = new Label();
            label1 = new Label();
            txtDescription = new TextBox();
            txtTitle = new TextBox();
            notifyIcon1 = new NotifyIcon(components);
            dgvMyTickets = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyTickets).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(chkIsAppIssue);
            groupBox1.Controls.Add(btnSubmitTicket);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(txtDescription);
            groupBox1.Controls.Add(txtTitle);
            groupBox1.Location = new Point(33, 103);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(345, 398);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Sorun Bildir";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 276);
            label3.Name = "label3";
            label3.Size = new Size(192, 20);
            label3.TabIndex = 4;
            label3.Text = "Sorun Yazılım Kaynaklı mı ?:";
            // 
            // chkIsAppIssue
            // 
            chkIsAppIssue.AutoSize = true;
            chkIsAppIssue.Location = new Point(208, 280);
            chkIsAppIssue.Name = "chkIsAppIssue";
            chkIsAppIssue.Size = new Size(17, 16);
            chkIsAppIssue.TabIndex = 3;
            chkIsAppIssue.TabStop = true;
            chkIsAppIssue.UseVisualStyleBackColor = true;
            // 
            // btnSubmitTicket
            // 
            btnSubmitTicket.Location = new Point(197, 325);
            btnSubmitTicket.Name = "btnSubmitTicket";
            btnSubmitTicket.Size = new Size(117, 58);
            btnSubmitTicket.TabIndex = 2;
            btnSubmitTicket.Text = "Gönder";
            btnSubmitTicket.UseVisualStyleBackColor = true;
            btnSubmitTicket.Click += btnSubmitTicket_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 95);
            label2.Name = "label2";
            label2.Size = new Size(73, 20);
            label2.TabIndex = 1;
            label2.Text = "Açıklama:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 41);
            label1.Name = "label1";
            label1.Size = new Size(94, 20);
            label1.TabIndex = 1;
            label1.Text = "Konu Başlığı:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(101, 95);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(237, 162);
            txtDescription.TabIndex = 0;
            // 
            // txtTitle
            // 
            txtTitle.Location = new Point(105, 41);
            txtTitle.Name = "txtTitle";
            txtTitle.Size = new Size(209, 27);
            txtTitle.TabIndex = 0;
            // 
            // notifyIcon1
            // 
            notifyIcon1.Text = "notifyIcon1";
            notifyIcon1.Visible = true;
            // 
            // dgvMyTickets
            // 
            dgvMyTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvMyTickets.Location = new Point(435, 45);
            dgvMyTickets.Name = "dgvMyTickets";
            dgvMyTickets.ReadOnly = true;
            dgvMyTickets.RowHeadersWidth = 51;
            dgvMyTickets.Size = new Size(689, 570);
            dgvMyTickets.TabIndex = 0;
            // 
            // YeniSorunBildirForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1172, 695);
            Controls.Add(dgvMyTickets);
            Controls.Add(groupBox1);
            Name = "YeniSorunBildirForm";
            Text = "YeniSorunBildirForm";
            Load += YeniSorunBildirForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvMyTickets).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private TextBox txtDescription;
        private TextBox txtTitle;
        private NotifyIcon notifyIcon1;
        private Label label3;
        private RadioButton chkIsAppIssue;
        private Button btnSubmitTicket;
        private DataGridView dgvMyTickets;
    }
}