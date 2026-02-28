namespace IPB2.WindowFormApp
{
    partial class FormStudent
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
            lblName = new Label();
            txtName = new TextBox();
            txtMobileNo = new TextBox();
            lblMobileNo = new Label();
            txtFatherName = new TextBox();
            lblFatherName = new Label();
            lblAddress = new Label();
            btnSave = new Button();
            btnCancel = new Button();
            txtAddress = new RichTextBox();
            txtDOB = new DateTimePicker();
            lblDOB = new Label();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(36, 26);
            lblName.Name = "lblName";
            lblName.Size = new Size(49, 20);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // txtName
            // 
            txtName.Location = new Point(36, 53);
            txtName.Name = "txtName";
            txtName.Size = new Size(263, 27);
            txtName.TabIndex = 1;
            // 
            // txtMobileNo
            // 
            txtMobileNo.Location = new Point(37, 134);
            txtMobileNo.Name = "txtMobileNo";
            txtMobileNo.Size = new Size(263, 27);
            txtMobileNo.TabIndex = 3;
            txtMobileNo.KeyPress += MobileNoKeyPress;
            // 
            // lblMobileNo
            // 
            lblMobileNo.AutoSize = true;
            lblMobileNo.Location = new Point(37, 107);
            lblMobileNo.Name = "lblMobileNo";
            lblMobileNo.Size = new Size(76, 20);
            lblMobileNo.TabIndex = 2;
            lblMobileNo.Text = "MobileNo";
            // 
            // txtFatherName
            // 
            txtFatherName.Location = new Point(413, 53);
            txtFatherName.Name = "txtFatherName";
            txtFatherName.Size = new Size(263, 27);
            txtFatherName.TabIndex = 5;
            // 
            // lblFatherName
            // 
            lblFatherName.AutoSize = true;
            lblFatherName.Location = new Point(413, 26);
            lblFatherName.Name = "lblFatherName";
            lblFatherName.Size = new Size(93, 20);
            lblFatherName.TabIndex = 4;
            lblFatherName.Text = "Father Name";
            // 
            // lblAddress
            // 
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(37, 196);
            lblAddress.Name = "lblAddress";
            lblAddress.Size = new Size(62, 20);
            lblAddress.TabIndex = 6;
            lblAddress.Text = "Address";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(41, 326);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(93, 38);
            btnSave.TabIndex = 8;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(150, 326);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(93, 38);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(38, 228);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(262, 71);
            txtAddress.TabIndex = 10;
            txtAddress.Text = "";
            // 
            // txtDOB
            // 
            txtDOB.Location = new Point(413, 134);
            txtDOB.Name = "txtDOB";
            txtDOB.Size = new Size(250, 27);
            txtDOB.TabIndex = 11;
            // 
            // lblDOB
            // 
            lblDOB.AutoSize = true;
            lblDOB.Location = new Point(413, 107);
            lblDOB.Name = "lblDOB";
            lblDOB.Size = new Size(96, 20);
            lblDOB.TabIndex = 12;
            lblDOB.Text = "Date Of Birth";
            lblDOB.Click += label1_Click;
            // 
            // FormStudent
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 443);
            Controls.Add(lblDOB);
            Controls.Add(txtDOB);
            Controls.Add(txtAddress);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(lblAddress);
            Controls.Add(txtFatherName);
            Controls.Add(lblFatherName);
            Controls.Add(txtMobileNo);
            Controls.Add(lblMobileNo);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Name = "FormStudent";
            Text = "Student Form Registration";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private TextBox txtName;
        private TextBox txtMobileNo;
        private Label lblMobileNo;
        private TextBox txtFatherName;
        private Label lblFatherName;
        private Label lblAddress;
        private Button btnSave;
        private Button btnCancel;
        private RichTextBox txtAddress;
        private DateTimePicker txtDOB;
        private Label lblDOB;
    }
}
