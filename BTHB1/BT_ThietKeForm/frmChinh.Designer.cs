namespace BT_ThietKeForm
{
    partial class frmChinh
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmChinh));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.formChinh = new System.Windows.Forms.ToolStripMenuItem();
            this.frmBai1 = new System.Windows.Forms.ToolStripMenuItem();
            this.frmBai2 = new System.Windows.Forms.ToolStripMenuItem();
            this.frmBai3 = new System.Windows.Forms.ToolStripMenuItem();
            this.frmBai4 = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.formChinh});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 39);
            this.menuStrip1.TabIndex = 9;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // formChinh
            // 
            this.formChinh.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.frmBai1,
            this.frmBai2,
            this.frmBai3,
            this.frmBai4});
            this.formChinh.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.formChinh.Name = "formChinh";
            this.formChinh.Size = new System.Drawing.Size(214, 35);
            this.formChinh.Text = "Kiều Minh Khang";
            this.formChinh.Click += new System.EventHandler(this.formChinh_Click);
            // 
            // frmBai1
            // 
            this.frmBai1.Image = ((System.Drawing.Image)(resources.GetObject("frmBai1.Image")));
            this.frmBai1.Name = "frmBai1";
            this.frmBai1.Size = new System.Drawing.Size(224, 36);
            this.frmBai1.Text = "Bài 1";
            this.frmBai1.Click += new System.EventHandler(this.frmBai1_Click);
            // 
            // frmBai2
            // 
            this.frmBai2.Image = ((System.Drawing.Image)(resources.GetObject("frmBai2.Image")));
            this.frmBai2.Name = "frmBai2";
            this.frmBai2.Size = new System.Drawing.Size(224, 36);
            this.frmBai2.Text = "Bài 2";
            this.frmBai2.Click += new System.EventHandler(this.frmBai2_Click);
            // 
            // frmBai3
            // 
            this.frmBai3.Image = ((System.Drawing.Image)(resources.GetObject("frmBai3.Image")));
            this.frmBai3.Name = "frmBai3";
            this.frmBai3.Size = new System.Drawing.Size(224, 36);
            this.frmBai3.Text = "Bài 3";
            this.frmBai3.Click += new System.EventHandler(this.frmBai3_Click);
            // 
            // frmBai4
            // 
            this.frmBai4.Image = ((System.Drawing.Image)(resources.GetObject("frmBai4.Image")));
            this.frmBai4.Name = "frmBai4";
            this.frmBai4.Size = new System.Drawing.Size(224, 36);
            this.frmBai4.Text = "Bài 4";
            this.frmBai4.Click += new System.EventHandler(this.frmBai4_Click);
            // 
            // frmChinh
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.menuStrip1);
            this.Name = "frmChinh";
            this.Text = "Chương trình chính";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem formChinh;
        private System.Windows.Forms.ToolStripMenuItem frmBai1;
        private System.Windows.Forms.ToolStripMenuItem frmBai2;
        private System.Windows.Forms.ToolStripMenuItem frmBai3;
        private System.Windows.Forms.ToolStripMenuItem frmBai4;
    }
}

