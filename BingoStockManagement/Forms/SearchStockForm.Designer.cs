namespace BingoStockManagement
{
    partial class SearchStockForm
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
            label1 = new Label();
            dtStartDate = new DateTimePicker();
            dtEndDate = new DateTimePicker();
            label3 = new Label();
            label2 = new Label();
            label4 = new Label();
            btnSearch = new Button();
            btnExport = new Button();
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
            dgvProductStockSummary.Location = new Point(66, 185);
            dgvProductStockSummary.MultiSelect = false;
            dgvProductStockSummary.Name = "dgvProductStockSummary";
            dgvProductStockSummary.ReadOnly = true;
            dgvProductStockSummary.RowHeadersVisible = false;
            dgvProductStockSummary.Size = new Size(976, 493);
            dgvProductStockSummary.TabIndex = 9;
            dgvProductStockSummary.VirtualMode = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Khmer OS Siemreap", 21.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(66, 23);
            label1.Name = "label1";
            label1.Size = new Size(195, 52);
            label1.TabIndex = 10;
            label1.Text = "Stock Report";
            // 
            // dtStartDate
            // 
            dtStartDate.CustomFormat = "dd-MM-yyyy";
            dtStartDate.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtStartDate.Format = DateTimePickerFormat.Custom;
            dtStartDate.Location = new Point(259, 122);
            dtStartDate.Margin = new Padding(15, 3, 3, 3);
            dtStartDate.Name = "dtStartDate";
            dtStartDate.Size = new Size(223, 35);
            dtStartDate.TabIndex = 28;
            // 
            // dtEndDate
            // 
            dtEndDate.CustomFormat = "dd-MM-yyyy";
            dtEndDate.Font = new Font("Times New Roman", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dtEndDate.Format = DateTimePickerFormat.Custom;
            dtEndDate.Location = new Point(617, 122);
            dtEndDate.Margin = new Padding(15, 3, 3, 3);
            dtEndDate.Name = "dtEndDate";
            dtEndDate.Size = new Size(223, 35);
            dtEndDate.TabIndex = 29;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Khmer OS Siemreap", 14.25F);
            label3.Location = new Point(307, 85);
            label3.Name = "label3";
            label3.Size = new Size(98, 34);
            label3.TabIndex = 30;
            label3.Text = "ថ្ងៃចាប់ផ្ដើម";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Khmer OS Siemreap", 14.25F);
            label2.Location = new Point(678, 85);
            label2.Name = "label2";
            label2.Size = new Size(79, 34);
            label2.TabIndex = 31;
            label2.Text = "ថ្ងៃបញ្ចប់";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(529, 122);
            label4.Name = "label4";
            label4.Size = new Size(38, 38);
            label4.TabIndex = 32;
            label4.Text = "---";
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(192, 255, 255);
            btnSearch.Font = new Font("Khmer OS Siemreap", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.Location = new Point(886, 112);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(130, 55);
            btnSearch.TabIndex = 33;
            btnSearch.Text = "ស្វែងរក";
            btnSearch.UseVisualStyleBackColor = false;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(192, 255, 192);
            btnExport.Font = new Font("Khmer OS Siemreap", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnExport.Location = new Point(886, 28);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(182, 47);
            btnExport.TabIndex = 34;
            btnExport.Text = "ទាញយកជា PDF";
            btnExport.UseVisualStyleBackColor = false;
            // 
            // SearchStockForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1118, 731);
            Controls.Add(btnExport);
            Controls.Add(btnSearch);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label3);
            Controls.Add(dtEndDate);
            Controls.Add(dtStartDate);
            Controls.Add(dgvProductStockSummary);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SearchStockForm";
            Text = "AllStockForm";
            ((System.ComponentModel.ISupportInitialize)dgvProductStockSummary).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvProductStockSummary;
        private Label label1;
        private DateTimePicker dtStartDate;
        private DateTimePicker dtEndDate;
        private Label label3;
        private Label label2;
        private Label label4;
        private Button btnSearch;
        private Button btnExport;
    }
}