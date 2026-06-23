namespace HostelManagementSystem
{
    partial class Form2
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
            this.button1 = new System.Windows.Forms.Button();
            this.dgvStudentList = new System.Windows.Forms.DataGridView();
            this.txtSearchBox = new System.Windows.Forms.Label();
            this.txtRoomNoBox = new System.Windows.Forms.TextBox();
            this.txtPhoneBox = new System.Windows.Forms.TextBox();
            this.cmbDepartmentBox = new System.Windows.Forms.ComboBox();
            this.txtIdBox = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtNameBox = new System.Windows.Forms.TextBox();
            this.mskStudentIdBox = new System.Windows.Forms.TextBox();
            this.StudentListBox = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.txtSrchBox = new System.Windows.Forms.TextBox();
            this.UpdateBtn = new System.Windows.Forms.Button();
            this.DeleteBtn = new System.Windows.Forms.Button();
            this.ShowAllBtn = new System.Windows.Forms.Button();
            this.SreachBtn = new System.Windows.Forms.Button();
            this.BackBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentList)).BeginInit();
            this.groupBox2.SuspendLayout();
            this.StudentListBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(138, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(450, 57);
            this.button1.TabIndex = 0;
            this.button1.Text = "STUDENT MANAGEMENT";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // dgvStudentList
            // 
            this.dgvStudentList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStudentList.Location = new System.Drawing.Point(10, 26);
            this.dgvStudentList.Name = "dgvStudentList";
            this.dgvStudentList.Size = new System.Drawing.Size(738, 183);
            this.dgvStudentList.TabIndex = 20;
            this.dgvStudentList.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvStudentList_CellClick);
            // 
            // txtSearchBox
            // 
            this.txtSearchBox.AutoSize = true;
            this.txtSearchBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchBox.Location = new System.Drawing.Point(12, 66);
            this.txtSearchBox.Name = "txtSearchBox";
            this.txtSearchBox.Size = new System.Drawing.Size(0, 17);
            this.txtSearchBox.TabIndex = 25;
            // 
            // txtRoomNoBox
            // 
            this.txtRoomNoBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtRoomNoBox.Location = new System.Drawing.Point(606, 38);
            this.txtRoomNoBox.Margin = new System.Windows.Forms.Padding(2);
            this.txtRoomNoBox.Name = "txtRoomNoBox";
            this.txtRoomNoBox.Size = new System.Drawing.Size(134, 25);
            this.txtRoomNoBox.TabIndex = 29;
            this.txtRoomNoBox.Text = "        RoomNo";
            this.txtRoomNoBox.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // txtPhoneBox
            // 
            this.txtPhoneBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPhoneBox.Location = new System.Drawing.Point(476, 38);
            this.txtPhoneBox.Margin = new System.Windows.Forms.Padding(2);
            this.txtPhoneBox.Name = "txtPhoneBox";
            this.txtPhoneBox.Size = new System.Drawing.Size(126, 25);
            this.txtPhoneBox.TabIndex = 27;
            this.txtPhoneBox.Text = "        Phone";
            // 
            // cmbDepartmentBox
            // 
            this.cmbDepartmentBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbDepartmentBox.FormattingEnabled = true;
            this.cmbDepartmentBox.Location = new System.Drawing.Point(329, 38);
            this.cmbDepartmentBox.Margin = new System.Windows.Forms.Padding(2);
            this.cmbDepartmentBox.Name = "cmbDepartmentBox";
            this.cmbDepartmentBox.Size = new System.Drawing.Size(143, 25);
            this.cmbDepartmentBox.TabIndex = 28;
            this.cmbDepartmentBox.Text = "        Department ";
            // 
            // txtIdBox
            // 
            this.txtIdBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtIdBox.Location = new System.Drawing.Point(93, 38);
            this.txtIdBox.Margin = new System.Windows.Forms.Padding(2);
            this.txtIdBox.Name = "txtIdBox";
            this.txtIdBox.Size = new System.Drawing.Size(123, 25);
            this.txtIdBox.TabIndex = 26;
            this.txtIdBox.Text = "     StudentID      ";
            // 
            // groupBox2
            // 
            this.groupBox2.BackColor = System.Drawing.Color.Transparent;
            this.groupBox2.Controls.Add(this.txtNameBox);
            this.groupBox2.Controls.Add(this.mskStudentIdBox);
            this.groupBox2.Controls.Add(this.txtPhoneBox);
            this.groupBox2.Controls.Add(this.txtRoomNoBox);
            this.groupBox2.Controls.Add(this.txtIdBox);
            this.groupBox2.Controls.Add(this.cmbDepartmentBox);
            this.groupBox2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(15, 317);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(745, 77);
            this.groupBox2.TabIndex = 30;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Student Details";
            // 
            // txtNameBox
            // 
            this.txtNameBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtNameBox.Location = new System.Drawing.Point(220, 38);
            this.txtNameBox.Margin = new System.Windows.Forms.Padding(2);
            this.txtNameBox.Name = "txtNameBox";
            this.txtNameBox.Size = new System.Drawing.Size(105, 25);
            this.txtNameBox.TabIndex = 31;
            this.txtNameBox.Text = "     Name ";
            // 
            // mskStudentIdBox
            // 
            this.mskStudentIdBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mskStudentIdBox.Location = new System.Drawing.Point(0, 38);
            this.mskStudentIdBox.Margin = new System.Windows.Forms.Padding(2);
            this.mskStudentIdBox.Name = "mskStudentIdBox";
            this.mskStudentIdBox.Size = new System.Drawing.Size(89, 25);
            this.mskStudentIdBox.TabIndex = 30;
            this.mskStudentIdBox.Text = "       ID";
            // 
            // StudentListBox
            // 
            this.StudentListBox.BackColor = System.Drawing.Color.Transparent;
            this.StudentListBox.Controls.Add(this.dgvStudentList);
            this.StudentListBox.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.StudentListBox.Location = new System.Drawing.Point(12, 102);
            this.StudentListBox.Name = "StudentListBox";
            this.StudentListBox.Size = new System.Drawing.Size(766, 215);
            this.StudentListBox.TabIndex = 31;
            this.StudentListBox.TabStop = false;
            this.StudentListBox.Text = " Student List";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(371, 76);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(56, 17);
            this.label1.TabIndex = 32;
            this.label1.Text = "Search :";
            // 
            // txtSrchBox
            // 
            this.txtSrchBox.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSrchBox.Location = new System.Drawing.Point(434, 76);
            this.txtSrchBox.Name = "txtSrchBox";
            this.txtSrchBox.Size = new System.Drawing.Size(245, 25);
            this.txtSrchBox.TabIndex = 33;
            // 
            // UpdateBtn
            // 
            this.UpdateBtn.BackColor = System.Drawing.Color.Green;
            this.UpdateBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.UpdateBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.UpdateBtn.Location = new System.Drawing.Point(58, 411);
            this.UpdateBtn.Name = "UpdateBtn";
            this.UpdateBtn.Size = new System.Drawing.Size(94, 35);
            this.UpdateBtn.TabIndex = 35;
            this.UpdateBtn.Text = "UPDATE";
            this.UpdateBtn.UseVisualStyleBackColor = false;
            this.UpdateBtn.Click += new System.EventHandler(this.UpdateBtn_Click_1);
            // 
            // DeleteBtn
            // 
            this.DeleteBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.DeleteBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DeleteBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.DeleteBtn.Location = new System.Drawing.Point(171, 411);
            this.DeleteBtn.Name = "DeleteBtn";
            this.DeleteBtn.Size = new System.Drawing.Size(95, 35);
            this.DeleteBtn.TabIndex = 36;
            this.DeleteBtn.Text = "DELETE";
            this.DeleteBtn.UseVisualStyleBackColor = false;
            this.DeleteBtn.Click += new System.EventHandler(this.DeleteBtn_Click_1);
            // 
            // ShowAllBtn
            // 
            this.ShowAllBtn.BackColor = System.Drawing.SystemColors.ControlDarkDark;
            this.ShowAllBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ShowAllBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.ShowAllBtn.Location = new System.Drawing.Point(272, 411);
            this.ShowAllBtn.Name = "ShowAllBtn";
            this.ShowAllBtn.Size = new System.Drawing.Size(106, 35);
            this.ShowAllBtn.TabIndex = 37;
            this.ShowAllBtn.Text = "SHOW ALL";
            this.ShowAllBtn.UseVisualStyleBackColor = false;
            this.ShowAllBtn.Click += new System.EventHandler(this.ShowAllBtn_Click_1);
            // 
            // SreachBtn
            // 
            this.SreachBtn.BackColor = System.Drawing.Color.Blue;
            this.SreachBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.SreachBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.SreachBtn.Location = new System.Drawing.Point(399, 411);
            this.SreachBtn.Name = "SreachBtn";
            this.SreachBtn.Size = new System.Drawing.Size(122, 35);
            this.SreachBtn.TabIndex = 38;
            this.SreachBtn.Text = "SEARCH";
            this.SreachBtn.UseVisualStyleBackColor = false;
            this.SreachBtn.Click += new System.EventHandler(this.SreachBtn_Click);
            // 
            // BackBtn
            // 
            this.BackBtn.BackColor = System.Drawing.Color.Black;
            this.BackBtn.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BackBtn.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.BackBtn.Location = new System.Drawing.Point(539, 411);
            this.BackBtn.Name = "BackBtn";
            this.BackBtn.Size = new System.Drawing.Size(122, 35);
            this.BackBtn.TabIndex = 39;
            this.BackBtn.Text = "BACK";
            this.BackBtn.UseVisualStyleBackColor = false;
            this.BackBtn.Click += new System.EventHandler(this.BackBtn_Click_1);
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(824, 458);
            this.Controls.Add(this.BackBtn);
            this.Controls.Add(this.SreachBtn);
            this.Controls.Add(this.ShowAllBtn);
            this.Controls.Add(this.DeleteBtn);
            this.Controls.Add(this.UpdateBtn);
            this.Controls.Add(this.txtSrchBox);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.txtSearchBox);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.StudentListBox);
            this.Name = "Form2";
            this.Text = " ";
            this.Load += new System.EventHandler(this.Form2_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStudentList)).EndInit();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.StudentListBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dgvStudentList;
        private System.Windows.Forms.Label txtSearchBox;
        private System.Windows.Forms.TextBox txtRoomNoBox;
        private System.Windows.Forms.TextBox txtPhoneBox;
        private System.Windows.Forms.ComboBox cmbDepartmentBox;
        private System.Windows.Forms.TextBox txtIdBox;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox StudentListBox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSrchBox;
        private System.Windows.Forms.TextBox mskStudentIdBox;
        private System.Windows.Forms.TextBox txtNameBox;
        private System.Windows.Forms.Button UpdateBtn;
        private System.Windows.Forms.Button DeleteBtn;
        private System.Windows.Forms.Button ShowAllBtn;
        private System.Windows.Forms.Button SreachBtn;
        private System.Windows.Forms.Button BackBtn;
    }
}