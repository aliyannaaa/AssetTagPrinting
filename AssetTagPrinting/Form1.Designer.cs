namespace AssetTagPrinting
{
    partial class Form1
    {
        private System.Windows.Forms.Button btnLoadCsv;
        private System.Windows.Forms.Button btnSavePng;
        private System.Windows.Forms.Button btnPrintAll;
        private System.Windows.Forms.Button btnPrintPreview;
        private System.Windows.Forms.Button btnLoadLogo;
        private System.Windows.Forms.ListBox lstItems;
        // pictureBoxLogo removed; logo is drawn directly onto the preview
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.OpenFileDialog openLogoDialog;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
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
            this.components = new System.ComponentModel.Container();
            this.btnLoadCsv = new System.Windows.Forms.Button();
            this.btnSavePng = new System.Windows.Forms.Button();
            this.btnPrintAll = new System.Windows.Forms.Button();
            this.btnPrintPreview = new System.Windows.Forms.Button();
            this.btnLoadLogo = new System.Windows.Forms.Button();
            this.lstItems = new System.Windows.Forms.ListBox();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.openLogoDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.printDocument1 = new System.Drawing.Printing.PrintDocument();
            SuspendLayout();
            // 
            // btnLoadCsv
            // 
            this.btnLoadCsv.Location = new System.Drawing.Point(12, 12);
            this.btnLoadCsv.Name = "btnLoadCsv";
            this.btnLoadCsv.Size = new System.Drawing.Size(100, 28);
            this.btnLoadCsv.TabIndex = 0;
            this.btnLoadCsv.Text = "Load CSV";
            this.btnLoadCsv.UseVisualStyleBackColor = true;
            this.btnLoadCsv.Click += new System.EventHandler(this.BtnLoadCsv_Click);
            // 
            // btnSavePng
            // 
            this.btnSavePng.Location = new System.Drawing.Point(118, 12);
            this.btnSavePng.Name = "btnSavePng";
            this.btnSavePng.Size = new System.Drawing.Size(100, 28);
            this.btnSavePng.TabIndex = 1;
            this.btnSavePng.Text = "Save PNG";
            this.btnSavePng.UseVisualStyleBackColor = true;
            this.btnSavePng.Click += new System.EventHandler(this.BtnSavePng_Click);
            // 
            // btnPrintAll
            // 
            this.btnPrintAll.Location = new System.Drawing.Point(224, 12);
            this.btnPrintAll.Name = "btnPrintAll";
            this.btnPrintAll.Size = new System.Drawing.Size(100, 28);
            this.btnPrintAll.TabIndex = 2;
            this.btnPrintAll.Text = "Print All";
            this.btnPrintAll.UseVisualStyleBackColor = true;
            this.btnPrintAll.Click += new System.EventHandler(this.BtnPrintAll_Click);
            // 
            // btnPrintPreview
            // 
            this.btnPrintPreview.Location = new System.Drawing.Point(330, 12);
            this.btnPrintPreview.Name = "btnPrintPreview";
            this.btnPrintPreview.Size = new System.Drawing.Size(100, 28);
            this.btnPrintPreview.TabIndex = 4;
            this.btnPrintPreview.Text = "Print Preview";
            this.btnPrintPreview.UseVisualStyleBackColor = true;
            this.btnPrintPreview.Click += new System.EventHandler(this.BtnPrintPreview_Click);
            // 
            // btnLoadLogo
            // 
            this.btnLoadLogo.Location = new System.Drawing.Point(436, 12);
            this.btnLoadLogo.Name = "btnLoadLogo";
            this.btnLoadLogo.Size = new System.Drawing.Size(100, 28);
            this.btnLoadLogo.TabIndex = 5;
            this.btnLoadLogo.Text = "Load Logo";
            this.btnLoadLogo.UseVisualStyleBackColor = true;
            this.btnLoadLogo.Click += new System.EventHandler(this.BtnLoadLogo_Click);
            // 
            // lstItems
            // 
            this.lstItems.FormattingEnabled = true;
            this.lstItems.ItemHeight = 15;
            this.lstItems.Location = new System.Drawing.Point(12, 56);
            this.lstItems.Name = "lstItems";
            this.lstItems.Size = new System.Drawing.Size(312, 379);
            this.lstItems.TabIndex = 3;
            this.lstItems.SelectedIndexChanged += new System.EventHandler(this.LstItems_SelectedIndexChanged);
            // 
            // pictureBoxLogo removed - logo will be rendered inside the tag preview
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "CSV files|*.csv|All files|*.*";
            // 
            // openLogoDialog
            // 
            this.openLogoDialog.Filter = "Image Files|*.png;*.jpg;*.jpeg;*.bmp|All files|*.*";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.Filter = "PNG Image|*.png";
            // 
            // printDocument1
            // 
            this.printDocument1.PrintPage += new System.Drawing.Printing.PrintPageEventHandler(this.PrintDocument1_PrintPage);
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(this.lstItems);
            Controls.Add(this.btnPrintAll);
            Controls.Add(this.btnPrintPreview);
            Controls.Add(this.btnLoadLogo);
            Controls.Add(this.btnSavePng);
            Controls.Add(this.btnLoadCsv);
            Name = "Form1";
            Text = "Asset Tag Printing";
            Load += Form1_Load;
            ResumeLayout(false);
        }

        #endregion
    }
}
