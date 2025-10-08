namespace BingoStockManagement
{
    partial class AllStockForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvProductStockSummary = new DataGridView();
            txtLowStockCount = new Label();
            chkLowStockProduct = new CheckBox();
            label2 = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvProductStockSummary).BeginInit();
            SuspendLayout();
            // 
            // dgvProductStockSummary
            // 
            dgvProductStockSummary.AllowUserToAddRows = false;
            dgvProductStockSummary.AllowUserToDeleteRows = false;
            dgvProductStockSummary.AllowUserToResizeColumns = false;
            dgvProductStockSummary.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Khmer OS Siemreap", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvProductStockSummary.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProductStockSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Khmer OS Siemreap", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProductStockSummary.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProductStockSummary.Location = new Point(68, 157);
            dgvProductStockSummary.MultiSelect = false;
            dgvProductStockSummary.Name = "dgvProductStockSummary";
            dgvProductStockSummary.ReadOnly = true;
            dgvProductStockSummary.RowHeadersVisible = false;
            dgvProductStockSummary.Size = new Size(976, 524);
            dgvProductStockSummary.TabIndex = 5;
            dgvProductStockSummary.VirtualMode = true;
            // 
            // txtLowStockCount
            // 
            txtLowStockCount.AutoSize = true;
            txtLowStockCount.Font = new Font("Khmer OS Siemreap", 14.25F);
            txtLowStockCount.ForeColor = Color.Gray;
            txtLowStockCount.Location = new Point(190, 102);
            txtLowStockCount.Name = "txtLowStockCount";
            txtLowStockCount.Size = new Size(26, 34);
            txtLowStockCount.TabIndex = 10;
            txtLowStockCount.Text = "0";
            // 
            // chkLowStockProduct
            // 
            chkLowStockProduct.AutoSize = true;
            chkLowStockProduct.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkLowStockProduct.Location = new Point(831, 102);
            chkLowStockProduct.Name = "chkLowStockProduct";
            chkLowStockProduct.Size = new Size(213, 38);
            chkLowStockProduct.TabIndex = 11;
            chkLowStockProduct.Text = "បង្ហាញឥវ៉ាន់ជិតអស់ស្ដុក";
            chkLowStockProduct.UseVisualStyleBackColor = true;
            chkLowStockProduct.CheckedChanged += chkLowStockProduct_CheckedChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Khmer OS Siemreap", 14.25F);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(68, 102);
            label2.Name = "label2";
            label2.Size = new Size(116, 34);
            label2.TabIndex = 9;
            label2.Text = "ជិតអស់ស្ដុក :";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Khmer OS Siemreap", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(68, 26);
            label1.Name = "label1";
            label1.Size = new Size(225, 52);
            label1.TabIndex = 8;
            label1.Text = "ទិន្នន័យស្ដុកសរុប";
            // 
            // AllStockForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            AutoSize = true;
            BackColor = Color.White;
            ClientSize = new Size(1118, 731);
            Controls.Add(dgvProductStockSummary);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(txtLowStockCount);
            Controls.Add(chkLowStockProduct);
            FormBorderStyle = FormBorderStyle.None;
            Name = "AllStockForm";
            Text = "AllStockForm";
            ((System.ComponentModel.ISupportInitialize)dgvProductStockSummary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvProductStockSummary;
        private CheckBox chkLowStockProduct;
        private Label label1;
        private Label txtLowStockCount;
        private Label label2;
    }
}