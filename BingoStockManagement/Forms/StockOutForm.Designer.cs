namespace BingoStockManagement
{
    partial class StockOutForm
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            dgvStockOut = new DataGridView();
            label1 = new Label();
            btnClear = new Button();
            btnInsert = new Button();
            picBoxProduct = new PictureBox();
            label4 = new Label();
            label2 = new Label();
            cboProduct = new ComboBox();
            label3 = new Label();
            dtStockIn = new DateTimePicker();
            label5 = new Label();
            txtSearch = new TextBox();
            txtLabelTag = new TextBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            mnuQuickEdit = new ToolStripMenuItem();
            txtQty = new TextBox();
            chkIsSpoiled = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dgvStockOut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picBoxProduct).BeginInit();
            contextMenuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvStockOut
            // 
            dgvStockOut.AllowUserToAddRows = false;
            dgvStockOut.AllowUserToDeleteRows = false;
            dgvStockOut.AllowUserToResizeColumns = false;
            dgvStockOut.AllowUserToResizeRows = false;
            dgvStockOut.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCells;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Khmer OS Siemreap", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvStockOut.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvStockOut.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Khmer OS Siemreap", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.Padding = new Padding(0, 3, 0, 3);
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvStockOut.DefaultCellStyle = dataGridViewCellStyle2;
            dgvStockOut.Location = new Point(203, 280);
            dgvStockOut.MultiSelect = false;
            dgvStockOut.Name = "dgvStockOut";
            dgvStockOut.ReadOnly = true;
            dgvStockOut.RowHeadersVisible = false;
            dgvStockOut.Size = new Size(846, 421);
            dgvStockOut.TabIndex = 3;
            dgvStockOut.TabStop = false;
            dgvStockOut.VirtualMode = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Khmer OS Siemreap", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(38, 39);
            label1.Name = "label1";
            label1.Size = new Size(133, 52);
            label1.TabIndex = 9;
            label1.Text = "ស្ដុកចេញ";
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(128, 255, 255);
            btnClear.Font = new Font("Segoe UI", 14.25F);
            btnClear.Location = new Point(629, 34);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(113, 52);
            btnClear.TabIndex = 16;
            btnClear.TabStop = false;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.FromArgb(192, 255, 192);
            btnInsert.Font = new Font("Segoe UI", 14.25F);
            btnInsert.Location = new Point(629, 128);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(113, 52);
            btnInsert.TabIndex = 14;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // picBoxProduct
            // 
            picBoxProduct.BorderStyle = BorderStyle.FixedSingle;
            picBoxProduct.Location = new Point(781, 34);
            picBoxProduct.Name = "picBoxProduct";
            picBoxProduct.Size = new Size(189, 217);
            picBoxProduct.SizeMode = PictureBoxSizeMode.StretchImage;
            picBoxProduct.TabIndex = 13;
            picBoxProduct.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Khmer OS Siemreap", 14.25F);
            label4.Location = new Point(207, 212);
            label4.Name = "label4";
            label4.Size = new Size(124, 34);
            label4.TabIndex = 25;
            label4.Text = "ចំនួនស្ដុកចេញ";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Khmer OS Siemreap", 14.25F);
            label2.Location = new Point(278, 131);
            label2.Name = "label2";
            label2.Size = new Size(53, 34);
            label2.TabIndex = 23;
            label2.Text = "ឥវ៉ាន់";
            // 
            // cboProduct
            // 
            cboProduct.AutoCompleteMode = AutoCompleteMode.Append;
            cboProduct.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cboProduct.FormattingEnabled = true;
            cboProduct.Location = new Point(338, 128);
            cboProduct.MaxDropDownItems = 5;
            cboProduct.Name = "cboProduct";
            cboProduct.Size = new Size(223, 42);
            cboProduct.TabIndex = 28;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Khmer OS Siemreap", 14.25F);
            label3.Location = new Point(227, 57);
            label3.Name = "label3";
            label3.Size = new Size(104, 34);
            label3.TabIndex = 20;
            label3.Text = "កាលបរិច្ឆេទ";
            // 
            // dtStockIn
            // 
            dtStockIn.CustomFormat = "dd-MM-yyyy";
            dtStockIn.Font = new Font("Times New Roman", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtStockIn.Format = DateTimePickerFormat.Custom;
            dtStockIn.Location = new Point(338, 57);
            dtStockIn.Margin = new Padding(15, 3, 3, 3);
            dtStockIn.Name = "dtStockIn";
            dtStockIn.Size = new Size(223, 32);
            dtStockIn.TabIndex = 27;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Khmer OS Siemreap", 14.25F);
            label5.Location = new Point(51, 306);
            label5.Name = "label5";
            label5.Size = new Size(110, 34);
            label5.TabIndex = 29;
            label5.Text = "ស្វែងរកឥវ៉ាន់";
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.FixedSingle;
            txtSearch.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSearch.Location = new Point(55, 343);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Code";
            txtSearch.Size = new Size(104, 42);
            txtSearch.TabIndex = 30;
            txtSearch.TabStop = false;
            // 
            // txtLabelTag
            // 
            txtLabelTag.BorderStyle = BorderStyle.FixedSingle;
            txtLabelTag.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLabelTag.Location = new Point(467, 209);
            txtLabelTag.Name = "txtLabelTag";
            txtLabelTag.ReadOnly = true;
            txtLabelTag.Size = new Size(94, 42);
            txtLabelTag.TabIndex = 31;
            txtLabelTag.TabStop = false;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { mnuQuickEdit });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(126, 26);
            contextMenuStrip1.Text = "Edit Stock In";
            // 
            // mnuQuickEdit
            // 
            mnuQuickEdit.Name = "mnuQuickEdit";
            mnuQuickEdit.Size = new Size(125, 22);
            mnuQuickEdit.Text = "QuickEdit";
            // 
            // txtQty
            // 
            txtQty.BorderStyle = BorderStyle.FixedSingle;
            txtQty.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtQty.Location = new Point(338, 209);
            txtQty.Name = "txtQty";
            txtQty.Size = new Size(123, 42);
            txtQty.TabIndex = 29;
            // 
            // chkIsSpoiled
            // 
            chkIsSpoiled.AutoSize = true;
            chkIsSpoiled.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkIsSpoiled.Location = new Point(567, 211);
            chkIsSpoiled.Name = "chkIsSpoiled";
            chkIsSpoiled.Size = new Size(92, 38);
            chkIsSpoiled.TabIndex = 32;
            chkIsSpoiled.TabStop = false;
            chkIsSpoiled.Text = "ស្ដុកខូច";
            chkIsSpoiled.UseVisualStyleBackColor = true;
            // 
            // StockOutForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1118, 731);
            Controls.Add(chkIsSpoiled);
            Controls.Add(txtQty);
            Controls.Add(txtLabelTag);
            Controls.Add(txtSearch);
            Controls.Add(label5);
            Controls.Add(dtStockIn);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(cboProduct);
            Controls.Add(label3);
            Controls.Add(btnClear);
            Controls.Add(btnInsert);
            Controls.Add(picBoxProduct);
            Controls.Add(label1);
            Controls.Add(dgvStockOut);
            FormBorderStyle = FormBorderStyle.None;
            Name = "StockOutForm";
            Text = "AllStockForm";
            ((System.ComponentModel.ISupportInitialize)dgvStockOut).EndInit();
            ((System.ComponentModel.ISupportInitialize)picBoxProduct).EndInit();
            contextMenuStrip1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private DataGridView dgvStockOut;
        private Label label1;
        private Button btnClear;
        private Button btnInsert;
        private PictureBox picBoxProduct;
        private Label label4;
        private Label label2;
        private ComboBox cboProduct;
        private Label label3;
        private DateTimePicker dtStockIn;
        private Label label5;
        private TextBox txtSearch;
        private TextBox txtLabelTag;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem mnuQuickEdit;
        private TextBox txtQty;
        private CheckBox chkIsSpoiled;
    }
}