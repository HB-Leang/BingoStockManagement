namespace BingoStockManagement.Forms
{
    partial class UnitOfMeasureForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(UnitOfMeasureForm));
            lstUom = new ListBox();
            label1 = new Label();
            txt_name = new TextBox();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnClear = new Button();
            SuspendLayout();
            // 
            // lstUom
            // 
            lstUom.Font = new Font("Khmer OS Siemreap", 14.25F);
            lstUom.FormattingEnabled = true;
            lstUom.ItemHeight = 34;
            lstUom.Location = new Point(45, 30);
            lstUom.Name = "lstUom";
            lstUom.Size = new Size(141, 276);
            lstUom.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Khmer OS Siemreap", 14.25F);
            label1.Location = new Point(224, 44);
            label1.Name = "label1";
            label1.Size = new Size(93, 34);
            label1.TabIndex = 1;
            label1.Text = "ឈ្មោះខ្នាត";
            // 
            // txt_name
            // 
            txt_name.Font = new Font("Khmer OS Siemreap", 14.25F);
            txt_name.Location = new Point(323, 41);
            txt_name.Name = "txt_name";
            txt_name.Size = new Size(162, 42);
            txt_name.TabIndex = 2;
            // 
            // btnInsert
            // 
            btnInsert.BackColor = Color.FromArgb(192, 255, 192);
            btnInsert.Font = new Font("Segoe UI", 14.25F);
            btnInsert.Location = new Point(247, 115);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(104, 44);
            btnInsert.TabIndex = 3;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(255, 255, 192);
            btnUpdate.Font = new Font("Segoe UI", 14.25F);
            btnUpdate.Location = new Point(381, 115);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(104, 44);
            btnUpdate.TabIndex = 4;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(128, 255, 255);
            btnClear.Font = new Font("Segoe UI", 14.25F);
            btnClear.Location = new Point(313, 193);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(104, 44);
            btnClear.TabIndex = 6;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = false;
            // 
            // UnitOfMeasureForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 361);
            Controls.Add(btnClear);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(txt_name);
            Controls.Add(label1);
            Controls.Add(lstUom);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "UnitOfMeasureForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "UnitOfMeasureForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox lstUom;
        private Label label1;
        private TextBox txt_name;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnClear;
    }
}