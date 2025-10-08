namespace BingoStockManagement
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel6 = new Panel();
            panel1 = new Panel();
            btnAllStock = new Button();
            panel2 = new Panel();
            panel4 = new Panel();
            btnStockIn = new Button();
            panel5 = new Panel();
            panel7 = new Panel();
            btnStockOut = new Button();
            panel8 = new Panel();
            panel9 = new Panel();
            btnSearchStock = new Button();
            panel10 = new Panel();
            panel3 = new Panel();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            menu_product = new ToolStripMenuItem();
            menu_uom = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            flowLayoutPanel1.SuspendLayout();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            panel7.SuspendLayout();
            panel9.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(panel6);
            flowLayoutPanel1.Controls.Add(panel1);
            flowLayoutPanel1.Controls.Add(panel2);
            flowLayoutPanel1.Controls.Add(panel4);
            flowLayoutPanel1.Controls.Add(panel5);
            flowLayoutPanel1.Controls.Add(panel7);
            flowLayoutPanel1.Controls.Add(panel8);
            flowLayoutPanel1.Controls.Add(panel9);
            flowLayoutPanel1.Controls.Add(panel10);
            flowLayoutPanel1.Dock = DockStyle.Left;
            flowLayoutPanel1.Location = new Point(0, 37);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(166, 724);
            flowLayoutPanel1.TabIndex = 0;
            // 
            // panel6
            // 
            panel6.Location = new Point(3, 3);
            panel6.Name = "panel6";
            panel6.Size = new Size(183, 98);
            panel6.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnAllStock);
            panel1.Location = new Point(3, 107);
            panel1.Name = "panel1";
            panel1.Size = new Size(183, 62);
            panel1.TabIndex = 1;
            // 
            // btnAllStock
            // 
            btnAllStock.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnAllStock.Location = new Point(-15, -10);
            btnAllStock.Name = "btnAllStock";
            btnAllStock.Size = new Size(195, 81);
            btnAllStock.TabIndex = 0;
            btnAllStock.Text = "ស្ដុកសរុប";
            btnAllStock.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Location = new Point(3, 175);
            panel2.Name = "panel2";
            panel2.Size = new Size(183, 70);
            panel2.TabIndex = 3;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnStockIn);
            panel4.Location = new Point(3, 251);
            panel4.Name = "panel4";
            panel4.Size = new Size(183, 62);
            panel4.TabIndex = 4;
            // 
            // btnStockIn
            // 
            btnStockIn.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStockIn.Location = new Point(-15, -10);
            btnStockIn.Name = "btnStockIn";
            btnStockIn.Size = new Size(195, 81);
            btnStockIn.TabIndex = 1;
            btnStockIn.Text = "ស្ដុកចូល";
            btnStockIn.UseVisualStyleBackColor = true;
            // 
            // panel5
            // 
            panel5.Location = new Point(3, 319);
            panel5.Name = "panel5";
            panel5.Size = new Size(183, 70);
            panel5.TabIndex = 5;
            // 
            // panel7
            // 
            panel7.Controls.Add(btnStockOut);
            panel7.Location = new Point(3, 395);
            panel7.Name = "panel7";
            panel7.Size = new Size(183, 62);
            panel7.TabIndex = 6;
            // 
            // btnStockOut
            // 
            btnStockOut.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnStockOut.Location = new Point(-15, -9);
            btnStockOut.Name = "btnStockOut";
            btnStockOut.Size = new Size(195, 81);
            btnStockOut.TabIndex = 2;
            btnStockOut.Text = "ស្ដុកចេញ";
            btnStockOut.UseVisualStyleBackColor = true;
            // 
            // panel8
            // 
            panel8.Location = new Point(3, 463);
            panel8.Name = "panel8";
            panel8.Size = new Size(183, 70);
            panel8.TabIndex = 7;
            // 
            // panel9
            // 
            panel9.Controls.Add(btnSearchStock);
            panel9.Location = new Point(3, 539);
            panel9.Name = "panel9";
            panel9.Size = new Size(183, 62);
            panel9.TabIndex = 8;
            // 
            // btnSearchStock
            // 
            btnSearchStock.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearchStock.Location = new Point(-15, -9);
            btnSearchStock.Name = "btnSearchStock";
            btnSearchStock.Size = new Size(195, 81);
            btnSearchStock.TabIndex = 3;
            btnSearchStock.Text = "Stock Report";
            btnSearchStock.UseVisualStyleBackColor = true;
            // 
            // panel10
            // 
            panel10.Location = new Point(3, 607);
            panel10.Name = "panel10";
            panel10.Size = new Size(183, 70);
            panel10.TabIndex = 9;
            // 
            // panel3
            // 
            panel3.Dock = DockStyle.Fill;
            panel3.Location = new Point(166, 37);
            panel3.Name = "panel3";
            panel3.Size = new Size(1118, 724);
            panel3.TabIndex = 2;
            // 
            // menuStrip1
            // 
            menuStrip1.Enabled = false;
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1284, 37);
            menuStrip1.TabIndex = 4;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { menu_product, menu_uom, toolStripSeparator1 });
            toolStripMenuItem1.Font = new Font("Khmer OS Siemreap", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(171, 33);
            toolStripMenuItem1.Text = "កែប្រែទិន្នន័យក្នុងប្រព័ន្ធ";
            // 
            // menu_product
            // 
            menu_product.Name = "menu_product";
            menu_product.Size = new Size(151, 34);
            menu_product.Text = "ផលិតផល";
            // 
            // menu_uom
            // 
            menu_uom.Name = "menu_uom";
            menu_uom.Size = new Size(151, 34);
            menu_uom.Text = "ខ្នាត";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(148, 6);
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            ClientSize = new Size(1284, 761);
            Controls.Add(panel3);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "BingoooStockManagement";
            flowLayoutPanel1.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel7.ResumeLayout(false);
            panel9.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private FlowLayoutPanel flowLayoutPanel1;
        private Panel panel1;
        private Button btnAllStock;
        private Panel panel3;
        private Button btnStockIn;
        private Panel panel6;
        private Panel panel2;
        private Panel panel4;
        private Panel panel5;
        private Panel panel7;
        private Panel panel8;
        private Panel panel9;
        private Panel panel10;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem menu_product;
        private Button btnStockOut;
        private Button btnSearchStock;
        private ToolStripMenuItem menu_uom;
        private ToolStripSeparator toolStripSeparator1;
    }
}
