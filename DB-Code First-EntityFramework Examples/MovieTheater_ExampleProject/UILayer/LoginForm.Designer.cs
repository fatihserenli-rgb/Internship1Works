namespace UILayer
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            menuStrip1 = new MenuStrip();
            MoviestoolStripMenuItem = new ToolStripMenuItem();
            MoviesDirection = new ToolStripMenuItem();
            CategoriestoolStripMenuItem = new ToolStripMenuItem();
            MoviesCategoriestoolStripMenuItem = new ToolStripMenuItem();
            SessionstoolStripMenuItem = new ToolStripMenuItem();
            WeekstoolStripMenuItem = new ToolStripMenuItem();
            SaloonstoolStripMenuItem = new ToolStripMenuItem();
            TheaterstoolStripMenuItem = new ToolStripMenuItem();
            saveFileDialog1 = new SaveFileDialog();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { MoviestoolStripMenuItem, CategoriestoolStripMenuItem, MoviesCategoriestoolStripMenuItem, SessionstoolStripMenuItem, WeekstoolStripMenuItem, SaloonstoolStripMenuItem, TheaterstoolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1235, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // MoviestoolStripMenuItem
            // 
            MoviestoolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { MoviesDirection });
            MoviestoolStripMenuItem.Name = "MoviestoolStripMenuItem";
            MoviestoolStripMenuItem.Size = new Size(70, 24);
            MoviestoolStripMenuItem.Text = "Movies";
            MoviestoolStripMenuItem.Click += moviesToolStripMenuItem_Click;
            // 
            // MoviesDirection
            // 
            MoviesDirection.Name = "MoviesDirection";
            MoviesDirection.Size = new Size(224, 26);
            MoviesDirection.Text = "MoviesDirection";
            MoviesDirection.Click += toolStripMenuItem1_Click;
            // 
            // CategoriestoolStripMenuItem
            // 
            CategoriestoolStripMenuItem.Name = "CategoriestoolStripMenuItem";
            CategoriestoolStripMenuItem.Size = new Size(94, 24);
            CategoriestoolStripMenuItem.Text = "Categories";
            CategoriestoolStripMenuItem.Click += categoryToolStripMenuItem_Click;
            // 
            // MoviesCategoriestoolStripMenuItem
            // 
            MoviesCategoriestoolStripMenuItem.Name = "MoviesCategoriestoolStripMenuItem";
            MoviesCategoriestoolStripMenuItem.Size = new Size(141, 24);
            MoviesCategoriestoolStripMenuItem.Text = "MoviesCategories";
            MoviesCategoriestoolStripMenuItem.Click += moviesCategoriesToolStripMenuItem_Click;
            // 
            // SessionstoolStripMenuItem
            // 
            SessionstoolStripMenuItem.Name = "SessionstoolStripMenuItem";
            SessionstoolStripMenuItem.Size = new Size(78, 24);
            SessionstoolStripMenuItem.Text = "Sessions";
            SessionstoolStripMenuItem.Click += sessionsToolStripMenuItem_Click;
            // 
            // WeekstoolStripMenuItem
            // 
            WeekstoolStripMenuItem.Name = "WeekstoolStripMenuItem";
            WeekstoolStripMenuItem.Size = new Size(65, 24);
            WeekstoolStripMenuItem.Text = "Weeks";
            WeekstoolStripMenuItem.Click += weeksToolStripMenuItem_Click;
            // 
            // SaloonstoolStripMenuItem
            // 
            SaloonstoolStripMenuItem.Name = "SaloonstoolStripMenuItem";
            SaloonstoolStripMenuItem.Size = new Size(75, 24);
            SaloonstoolStripMenuItem.Text = "Saloons";
            SaloonstoolStripMenuItem.Click += saloonsToolStripMenuItem_Click;
            // 
            // TheaterstoolStripMenuItem
            // 
            TheaterstoolStripMenuItem.Name = "TheaterstoolStripMenuItem";
            TheaterstoolStripMenuItem.Size = new Size(79, 24);
            TheaterstoolStripMenuItem.Text = "Theaters";
            TheaterstoolStripMenuItem.Click += theathersToolStripMenuItem_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1235, 721);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "LoginForm";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem MoviestoolStripMenuItem;
        private ToolStripMenuItem CategoriestoolStripMenuItem;
        private ToolStripMenuItem MoviesCategoriestoolStripMenuItem;
        private ToolStripMenuItem SessionstoolStripMenuItem;
        private ToolStripMenuItem WeekstoolStripMenuItem;
        private ToolStripMenuItem SaloonstoolStripMenuItem;
        private ToolStripMenuItem TheaterstoolStripMenuItem;
        private SaveFileDialog saveFileDialog1;
        private ToolStripMenuItem MoviesDirection;
    }
}
