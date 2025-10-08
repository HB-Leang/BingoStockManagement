namespace BingoStockManagement.Forms
{
    partial class StockOutEditlFlyout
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(StockOutEditlFlyout));
            txtLabelTag = new TextBox();
            label4 = new Label();
            label2 = new Label();
            txtName = new TextBox();
            txtCode = new TextBox();
            label1 = new Label();
            dgvStockOut = new DataGridView();
            chkIsSpoiled = new CheckBox();
            ((System.ComponentModel.ISupportInitialize)dgvStockOut).BeginInit();
            SuspendLayout();
            // 
            // txtLabelTag
            // 
            txtLabelTag.BorderStyle = BorderStyle.FixedSingle;
            txtLabelTag.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLabelTag.Location = new Point(525, 91);
            txtLabelTag.Name = "txtLabelTag";
            txtLabelTag.ReadOnly = true;
            txtLabelTag.Size = new Size(94, 42);
            txtLabelTag.TabIndex = 35;
            txtLabelTag.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(174, 93);
            label4.Name = "label4";
            label4.Size = new Size(63, 38);
            label4.TabIndex = 33;
            label4.Text = "Code";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Khmer OS Siemreap", 14.25F);
            label2.Location = new Point(182, 32);
            label2.Name = "label2";
            label2.Size = new Size(53, 34);
            label2.TabIndex = 32;
            label2.Text = "ឥវ៉ាន់";
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtName.Location = new Point(241, 30);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(378, 42);
            txtName.TabIndex = 36;
            txtName.TabStop = false;
            // 
            // txtCode
            // 
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            txtCode.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtCode.Location = new Point(243, 91);
            txtCode.Name = "txtCode";
            txtCode.ReadOnly = true;
            txtCode.Size = new Size(151, 42);
            txtCode.TabIndex = 37;
            txtCode.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(459, 93);
            label1.Name = "label1";
            label1.Size = new Size(52, 38);
            label1.TabIndex = 38;
            label1.Text = "ខ្នាត";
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
            dataGridViewCellStyle1.Font = new Font("Khmer OS Siemreap", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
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
            dgvStockOut.Location = new Point(43, 154);
            dgvStockOut.MultiSelect = false;
            dgvStockOut.Name = "dgvStockOut";
            dgvStockOut.RowHeadersVisible = false;
            dgvStockOut.Size = new Size(749, 342);
            dgvStockOut.TabIndex = 39;
            dgvStockOut.TabStop = false;
            dgvStockOut.VirtualMode = true;
            // 
            // chkIsSpoiled
            // 
            chkIsSpoiled.AutoSize = true;
            chkIsSpoiled.Font = new Font("Khmer OS Siemreap", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            chkIsSpoiled.Location = new Point(642, 95);
            chkIsSpoiled.Name = "chkIsSpoiled";
            chkIsSpoiled.Size = new Size(143, 38);
            chkIsSpoiled.TabIndex = 40;
            chkIsSpoiled.TabStop = false;
            chkIsSpoiled.Text = "បង្ហាញស្ដុកខូច";
            chkIsSpoiled.UseVisualStyleBackColor = true;
            // 
            // StockOutEditlFlyout
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(845, 522);
            Controls.Add(chkIsSpoiled);
            Controls.Add(dgvStockOut);
            Controls.Add(label1);
            Controls.Add(txtCode);
            Controls.Add(txtName);
            Controls.Add(txtLabelTag);
            Controls.Add(label4);
            Controls.Add(label2);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StockOutEditlFlyout";
            StartPosition = FormStartPosition.CenterParent;
            Text = "StockInEditFlyout";
            ((System.ComponentModel.ISupportInitialize)dgvStockOut).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtLabelTag;
        private Label label4;
        private Label label2;
        private TextBox txtName;
        private TextBox txtCode;
        private Label label1;
        private DataGridView dgvStockOut;
        private CheckBox chkIsSpoiled;
    }
}