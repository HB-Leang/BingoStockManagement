namespace BingoStockManagement.Forms
{
    partial class ProductForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ProductForm));
            picBoxProduct = new PictureBox();
            dgvProducts = new DataGridView();
            btnClear = new Button();
            btnUpdate = new Button();
            btnInsert = new Button();
            txtName = new TextBox();
            label1 = new Label();
            cboUOM = new ComboBox();
            label2 = new Label();
            chkStoppedUse = new CheckBox();
            numUDLowStock = new NumericUpDown();
            label4 = new Label();
            ((System.ComponentModel.ISupportInitialize)picBoxProduct).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUDLowStock).BeginInit();
            SuspendLayout();
            // 
            // picBoxProduct
            // 
            picBoxProduct.BorderStyle = BorderStyle.FixedSingle;
            picBoxProduct.Location = new Point(748, 27);
            picBoxProduct.Name = "picBoxProduct";
            picBoxProduct.Size = new Size(143, 164);
            picBoxProduct.SizeMode = PictureBoxSizeMode.StretchImage;
            picBoxProduct.TabIndex = 0;
            picBoxProduct.TabStop = false;
            // 
            // dgvProducts
            // 
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AllowUserToResizeColumns = false;
            dgvProducts.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Khmer OS Siemreap", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvProducts.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Khmer OS Siemreap", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvProducts.DefaultCellStyle = dataGridViewCellStyle2;
            dgvProducts.Location = new Point(131, 210);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.Size = new Size(717, 286);
            dgvProducts.TabIndex = 1;
            dgvProducts.VirtualMode = true;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(128, 255, 255);
            btnClear.Font = new Font("Segoe UI", 14.25F);
            btnClear.Location = new Point(568, 111);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 44);
            btnClear.TabIndex = 12;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(255, 255, 192);
            btnUpdate.Font = new Font("Segoe UI", 14.25F);
            btnUpdate.Location = new Point(626, 52);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(104, 44);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.FromArgb(192, 255, 192);
            btnInsert.Font = new Font("Segoe UI", 14.25F);
            btnInsert.Location = new Point(504, 52);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(104, 44);
            btnInsert.TabIndex = 9;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Khmer OS Siemreap", 14.25F);
            txtName.Location = new Point(197, 27);
            txtName.Name = "txtName";
            txtName.Size = new Size(278, 42);
            txtName.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Khmer OS Siemreap", 14.25F);
            label1.Location = new Point(88, 29);
            label1.Name = "label1";
            label1.Size = new Size(99, 34);
            label1.TabIndex = 7;
            label1.Text = "ឈ្មោះឥវ៉ាន់";
            // 
            // cboUOM
            // 
            cboUOM.DropDownStyle = ComboBoxStyle.DropDownList;
            cboUOM.Font = new Font("Khmer OS Siemreap", 14.25F);
            cboUOM.FormattingEnabled = true;
            cboUOM.Location = new Point(197, 83);
            cboUOM.Name = "cboUOM";
            cboUOM.Size = new Size(153, 42);
            cboUOM.TabIndex = 13;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Khmer OS Siemreap", 14.25F);
            label2.Location = new Point(140, 89);
            label2.Name = "label2";
            label2.Size = new Size(47, 34);
            label2.TabIndex = 14;
            label2.Text = "ខ្នាត";
            // 
            // chkStoppedUse
            // 
            chkStoppedUse.AutoSize = true;
            chkStoppedUse.Font = new Font("Khmer OS Siemreap", 14.25F);
            chkStoppedUse.Location = new Point(361, 153);
            chkStoppedUse.Name = "chkStoppedUse";
            chkStoppedUse.Size = new Size(141, 38);
            chkStoppedUse.TabIndex = 15;
            chkStoppedUse.Text = "ឈប់ប្រើប្រាស់";
            chkStoppedUse.UseVisualStyleBackColor = true;
            // 
            // numUDLowStock
            // 
            numUDLowStock.DecimalPlaces = 2;
            numUDLowStock.Font = new Font("Khmer OS Siemreap", 14.25F);
            numUDLowStock.Location = new Point(198, 151);
            numUDLowStock.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            numUDLowStock.Name = "numUDLowStock";
            numUDLowStock.Size = new Size(152, 42);
            numUDLowStock.TabIndex = 18;
            numUDLowStock.ThousandsSeparator = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Khmer OS Siemreap", 14.25F);
            label4.Location = new Point(63, 154);
            label4.Name = "label4";
            label4.Size = new Size(124, 34);
            label4.TabIndex = 19;
            label4.Text = "កម្រិតស្ដុកទាប";
            // 
            // ProductForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(984, 520);
            Controls.Add(label4);
            Controls.Add(numUDLowStock);
            Controls.Add(chkStoppedUse);
            Controls.Add(label2);
            Controls.Add(cboUOM);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(txtName);
            Controls.Add(label1);
            Controls.Add(dgvProducts);
            Controls.Add(picBoxProduct);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ProductForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ProductForm";
            ((System.ComponentModel.ISupportInitialize)picBoxProduct).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUDLowStock).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picBoxProduct;
        private DataGridView dgvProducts;
        private Button btnClear;
        private Button btnUpdate;
        private Button btnInsert;
        private TextBox txtName;
        private Label label1;
        private ComboBox cboUOM;
        private Label label2;
        private CheckBox chkStoppedUse;
        private NumericUpDown numUDLowStock;
        private Label label4;
    }
}