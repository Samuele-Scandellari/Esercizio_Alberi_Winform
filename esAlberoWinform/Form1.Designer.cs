namespace esAlberoWinform
{
    partial class Form1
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
            txtPath = new TextBox();
            btnLeggi = new Button();
            trvAlbero = new TreeView();
            lblPath = new Label();
            SuspendLayout();
            // 
            // txtPath
            // 
            txtPath.Location = new Point(104, 31);
            txtPath.Name = "txtPath";
            txtPath.Size = new Size(666, 27);
            txtPath.TabIndex = 0;
            // 
            // btnLeggi
            // 
            btnLeggi.Location = new Point(74, 92);
            btnLeggi.Name = "btnLeggi";
            btnLeggi.Size = new Size(210, 47);
            btnLeggi.TabIndex = 1;
            btnLeggi.Text = "Leggi";
            btnLeggi.UseVisualStyleBackColor = true;
            btnLeggi.Click += btnLeggi_Click;
            // 
            // trvAlbero
            // 
            trvAlbero.Location = new Point(438, 81);
            trvAlbero.Name = "trvAlbero";
            trvAlbero.Size = new Size(332, 330);
            trvAlbero.TabIndex = 2;
            // 
            // lblPath
            // 
            lblPath.AutoSize = true;
            lblPath.Location = new Point(8, 34);
            lblPath.Name = "lblPath";
            lblPath.Size = new Size(90, 20);
            lblPath.TabIndex = 3;
            lblPath.Text = "Percorso file";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(lblPath);
            Controls.Add(trvAlbero);
            Controls.Add(btnLeggi);
            Controls.Add(txtPath);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtPath;
        private Button btnLeggi;
        private TreeView trvAlbero;
        private Label lblPath;
    }
}
