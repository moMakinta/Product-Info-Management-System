namespace CRUDInCSharp
{
    partial class Form1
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
            label1 = new Label();
            label2 = new Label();
            txtProdID = new TextBox();
            txtDesign = new TextBox();
            label3 = new Label();
            txtColour = new TextBox();
            label4 = new Label();
            btnInsert = new Button();
            dgvProducts = new DataGridView();
            btnUpdate = new Button();
            txtItemName = new TextBox();
            label5 = new Label();
            label6 = new Label();
            dtpInsertDate = new DateTimePicker();
            btnDelete = new Button();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(228, 9);
            label1.Name = "label1";
            label1.Size = new Size(183, 37);
            label1.TabIndex = 0;
            label1.Text = "Products List";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(71, 153);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 1;
            label2.Text = "Item Name: ";
            // 
            // txtProdID
            // 
            txtProdID.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtProdID.Location = new Point(244, 88);
            txtProdID.Name = "txtProdID";
            txtProdID.Size = new Size(305, 27);
            txtProdID.TabIndex = 2;
            // 
            // txtDesign
            // 
            txtDesign.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtDesign.Location = new Point(244, 211);
            txtDesign.Name = "txtDesign";
            txtDesign.Size = new Size(305, 27);
            txtDesign.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(71, 211);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 3;
            label3.Text = "Design: ";
            // 
            // txtColour
            // 
            txtColour.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtColour.Location = new Point(244, 272);
            txtColour.Name = "txtColour";
            txtColour.Size = new Size(305, 27);
            txtColour.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(71, 272);
            label4.Name = "label4";
            label4.Size = new Size(60, 20);
            label4.TabIndex = 5;
            label4.Text = "Colour: ";
            // 
            // btnInsert
            // 
            btnInsert.BackColor = SystemColors.ActiveCaptionText;
            btnInsert.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnInsert.ForeColor = SystemColors.ButtonFace;
            btnInsert.Location = new Point(265, 400);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(102, 35);
            btnInsert.TabIndex = 7;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = false;
            btnInsert.Click += btnInsert_Click;
            // 
            // dgvProducts
            // 
            dgvProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvProducts.Location = new Point(71, 475);
            dgvProducts.Name = "dgvProducts";
            dgvProducts.Size = new Size(478, 150);
            dgvProducts.TabIndex = 8;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = SystemColors.ActiveCaptionText;
            btnUpdate.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnUpdate.ForeColor = SystemColors.ButtonFace;
            btnUpdate.Location = new Point(410, 400);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(102, 35);
            btnUpdate.TabIndex = 9;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtItemName
            // 
            txtItemName.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtItemName.Location = new Point(244, 153);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(305, 27);
            txtItemName.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(71, 88);
            label5.Name = "label5";
            label5.Size = new Size(82, 20);
            label5.TabIndex = 10;
            label5.Text = "Product ID:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.Location = new Point(71, 338);
            label6.Name = "label6";
            label6.Size = new Size(128, 20);
            label6.TabIndex = 12;
            label6.Text = "Date of Purchase: ";
            // 
            // dtpInsertDate
            // 
            dtpInsertDate.Format = DateTimePickerFormat.Short;
            dtpInsertDate.Location = new Point(244, 335);
            dtpInsertDate.Name = "dtpInsertDate";
            dtpInsertDate.Size = new Size(305, 23);
            dtpInsertDate.TabIndex = 13;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = SystemColors.ActiveCaptionText;
            btnDelete.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnDelete.ForeColor = SystemColors.ButtonFace;
            btnDelete.Location = new Point(124, 400);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(102, 35);
            btnDelete.TabIndex = 14;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = SystemColors.ActiveCaptionText;
            btnSearch.Font = new Font("Segoe UI", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnSearch.ForeColor = SystemColors.ButtonFace;
            btnSearch.Location = new Point(564, 85);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(64, 33);
            btnSearch.TabIndex = 15;
            btnSearch.Text = "Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(676, 666);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(dtpInsertDate);
            Controls.Add(label6);
            Controls.Add(txtItemName);
            Controls.Add(label5);
            Controls.Add(btnUpdate);
            Controls.Add(dgvProducts);
            Controls.Add(btnInsert);
            Controls.Add(txtColour);
            Controls.Add(label4);
            Controls.Add(txtDesign);
            Controls.Add(label3);
            Controls.Add(txtProdID);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtProdID;
        private TextBox txtDesign;
        private Label label3;
        private TextBox txtColour;
        private Label label4;
        private Button btnInsert;
        private DataGridView dgvProducts;
        private Button btnUpdate;
        private TextBox txtItemName;
        private Label label5;
        private Label label6;
        private DateTimePicker dtpInsertDate;
        private Button btnDelete;
        private Button btnSearch;
    }
}
