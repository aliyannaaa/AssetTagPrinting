using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace AssetTagPrinting
{
    public partial class Form1 : Form
    {
        private readonly List<string> _items = new List<string>();
        private int _printIndex = 0;
        private Image _logoImage;
        private bool _previewSingle = false;

        public Form1()
        {
            InitializeComponent();

            // Improve rendering and ensure the sample tag is drawn
            this.DoubleBuffered = true;
            this.Paint += PrintSample;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // Paint handler shows a sample tag or selected item
        private void PrintSample(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;
            string id = lstItems.SelectedItem as string ?? "BCC-RAM-00004";
            // desired tag size on the form preview
            int tagW = 320;
            int tagH = 180;

            // Determine left boundary for preview area so it doesn't overlap the left controls (like lstItems)
            int leftMargin = 10;
            int rightAreaLeft = leftMargin;
            if (lstItems != null && lstItems.Visible)
            {
                // place the preview to the right of the listbox with a small gap
                rightAreaLeft = lstItems.Right + 12;
            }

            // compute available width to the right of left controls
            int availableWidth = Math.Max(0, this.ClientSize.Width - rightAreaLeft - 10);

            // center tag inside the right area but bias slightly to the right so it remains visible
            int x;
            if (availableWidth <= tagW)
            {
                // Not enough space: clamp to rightAreaLeft
                x = rightAreaLeft;
            }
            else
            {
                // center inside right area
                int centered = rightAreaLeft + (availableWidth - tagW) / 2;
                // apply a small right bias (20% toward the right of the right area)
                int biasOffset = (int)((availableWidth - tagW) * 0.2f);
                x = Math.Min(centered + biasOffset, rightAreaLeft + Math.Max(0, availableWidth - tagW));
            }

            // vertically center within client area
            int y = Math.Max(10, (this.ClientSize.Height - tagH) / 2);

            Rectangle tagRect = new Rectangle(x, y, tagW, tagH);
            RenderTag(e.Graphics, id, tagRect);
        }

        // Reusable renderer for a single tag
        private void RenderTag(Graphics g, string idText, Rectangle bounds)
        {
            g.SmoothingMode = SmoothingMode.HighQuality;

            // Background
            using (Brush bg = new SolidBrush(Color.FromArgb(40, 40, 40)))
            {
                g.FillRectangle(bg, bounds);
            }

            // Outer border
            using (Pen border = new Pen(Color.FromArgb(220, 220, 220), 2))
            {
                g.DrawRectangle(border, bounds);
            }

            // Inner dashed box
            Rectangle inner = new Rectangle(bounds.Left + 6, bounds.Top + 6, bounds.Width - 12, bounds.Height - 12);
            using (Pen dash = new Pen(Color.FromArgb(180, 180, 180)))
            {
                dash.DashPattern = new float[] { 4f, 2f };
                g.DrawRectangle(dash, inner);
            }

            // Logo and QR placeholders: render as same square size, stacked vertically and centered
            // Compute maximum square size that fits two squares plus spacing and ID text
            int maxSquareByWidth = inner.Width - 40; // leave horizontal padding
            int availableHeightForSquares = inner.Height - 32 - 8; // leave room for ID text and some padding
            // We need space for two squares and the gap between them (~8px)
            int maxSquareByHeight = (availableHeightForSquares - 8) / 2;
            int squareSize = Math.Min(Math.Min(maxSquareByWidth, maxSquareByHeight), 120);
            squareSize = Math.Max(squareSize, 24);

            // center horizontally
            int sqX = inner.Left + (inner.Width - squareSize) / 2;
            int logoY = inner.Top + 8;
            Rectangle logoRect = new Rectangle(sqX, logoY, squareSize, squareSize);
            using (Pen p = new Pen(Color.FromArgb(200, 200, 200)))
            {
                g.DrawRectangle(p, logoRect);
            }
            if (_logoImage != null)
            {
                // draw scaled preserving aspect ratio inside the logoRect
                Size imgSize = _logoImage.Size;
                float scale = Math.Min((float)logoRect.Width / imgSize.Width, (float)logoRect.Height / imgSize.Height);
                int w = (int)(imgSize.Width * scale);
                int h = (int)(imgSize.Height * scale);
                int ix = logoRect.Left + (logoRect.Width - w) / 2;
                int iy = logoRect.Top + (logoRect.Height - h) / 2;
                g.DrawImage(_logoImage, new Rectangle(ix, iy, w, h));
            }
            else
            {
                using (Font logoFont = new Font("Arial", 8, FontStyle.Regular))
                using (Brush light = new SolidBrush(Color.FromArgb(230, 230, 230)))
                {
                    // center placeholder text inside the logo rect
                    StringFormat logoSf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString("[Your Logo]", logoFont, light, logoRect, logoSf);
                }
            }

            // QR / Barcode placeholder: same size as logo and placed below with gap
            int qrGap = 8;
            Rectangle qrRect = new Rectangle(sqX, logoRect.Bottom + qrGap, squareSize, squareSize);
            using (Brush qrBg = new SolidBrush(Color.FromArgb(20, 20, 20)))
            {
                g.FillRectangle(qrBg, qrRect);
            }
            using (Pen qrBorder = new Pen(Color.FromArgb(200, 200, 200)))
            {
                g.DrawRectangle(qrBorder, qrRect);
            }
            using (Font qrFont = new Font("Arial", 8, FontStyle.Regular))
            using (Brush light = new SolidBrush(Color.FromArgb(200, 200, 200)))
            {
                StringFormat sf = new StringFormat
                {
                    Alignment = StringAlignment.Center,
                    LineAlignment = StringAlignment.Center
                };
                g.DrawString("[Barcode/QR]", qrFont, light, qrRect, sf);
            }

            // ID text at the bottom inside inner box
            using (Font idFont = new Font("Arial", 12, FontStyle.Bold))
            using (Brush idBrush = new SolidBrush(Color.FromArgb(230, 230, 230)))
            {
                string idDisplay = $"**ID: {idText}**";
                PointF idPos = new PointF(inner.Left + 6, inner.Bottom - 28);
                g.DrawString(idDisplay, idFont, idBrush, idPos);
            }
        }

        // Load CSV and populate the list
        private void BtnLoadCsv_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                var lines = File.ReadAllLines(openFileDialog1.FileName).Where(l => !string.IsNullOrWhiteSpace(l)).ToArray();
                _items.Clear();
                lstItems.Items.Clear();

                if (lines.Length == 0)
                    return;

                // simple heuristic: if first line contains letters like "id" or "asset", treat as header
                int start = 0;
                var first = lines[0].ToLowerInvariant();
                if (first.Contains("id") || first.Contains("asset") || first.Contains("name"))
                    start = 1;

                for (int i = start; i < lines.Length; i++)
                {
                    var parts = lines[i].Split(',');
                    var token = parts.Select(p => p.Trim()).FirstOrDefault(p => !string.IsNullOrEmpty(p));
                    if (!string.IsNullOrEmpty(token))
                    {
                        _items.Add(token);
                        lstItems.Items.Add(token);
                    }
                }
                // select first item if any
                if (lstItems.Items.Count > 0)
                    lstItems.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load CSV: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Save selected tag as PNG
        private void BtnSavePng_Click(object sender, EventArgs e)
        {
            if (lstItems.SelectedItem == null)
            {
                MessageBox.Show("Select an item from the list first.", "No selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string id = lstItems.SelectedItem as string;
            if (saveFileDialog1.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (var bmp = new Bitmap(600, 360))
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.White);
                    RenderTag(g, id, new Rectangle(20, 20, 560, 320));
                    bmp.Save(saveFileDialog1.FileName);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to save PNG: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Load logo image
        private void BtnLoadLogo_Click(object sender, EventArgs e)
        {
            if (openLogoDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                using (var img = Image.FromFile(openLogoDialog.FileName))
                {
                    // create a copy to avoid locking the file
                    _logoImage = new Bitmap(img);
                }
                Invalidate();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Failed to load logo: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Print all items using PrintDocument
        private void BtnPrintAll_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("No items to print. Load a CSV first.", "No items", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            // start printing from the selected index if any
            _printIndex = lstItems.SelectedIndex >= 0 ? lstItems.SelectedIndex : 0;
            try
            {
                printDocument1.Print();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Printing failed: {ex.Message}", "Print Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // PrintDocument PrintPage handler
        private void PrintDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (_printIndex >= _items.Count)
            {
                e.HasMorePages = false;
                return;
            }

            string id = _items[_printIndex];

            // render tag on the printer graphics; scale to available area if needed
            Rectangle area = new Rectangle(50, 50, 400, 220);
            RenderTag(e.Graphics, id, area);

            _printIndex++;
            // if previewing a single page, stop after this
            if (_previewSingle)
            {
                e.HasMorePages = false;
                _previewSingle = false;
            }
            else
            {
                e.HasMorePages = _printIndex < _items.Count;
            }
        }

        // Print preview for selected item (or the first item)
        private void BtnPrintPreview_Click(object sender, EventArgs e)
        {
            if (_items.Count == 0)
            {
                MessageBox.Show("No items to preview. Load a CSV first.", "No items", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // preview selected item if any
            int idx = lstItems.SelectedIndex >= 0 ? lstItems.SelectedIndex : 0;
            _printIndex = idx;
            _previewSingle = true;

            using (var dlg = new PrintPreviewDialog())
            {
                dlg.Document = printDocument1;
                dlg.Width = 800;
                dlg.Height = 600;
                dlg.ShowDialog(this);
            }

            // reset index after preview
            _printIndex = 0;
            _previewSingle = false;
        }

        // When user selects an item in the list, update preview
        private void LstItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            Invalidate();
        }
    }
}
