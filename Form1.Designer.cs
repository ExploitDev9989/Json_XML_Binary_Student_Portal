namespace WinFormsApp1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            txtId = new TextBox();
            txtName = new TextBox();
            txtAge = new TextBox();
            txtGPA = new TextBox();
            btnCreate = new Button();
            btnJSONSer = new Button();
            btnDSer = new Button();
            btnXMLSer = new Button();
            btnXMLDSer = new Button();
            groupBox1 = new GroupBox();
            groupBox2 = new GroupBox();
            btnBiDeSer = new Button();
            btnBiSer = new Button();
            dgvStudents = new DataGridView();
            groupBox3 = new GroupBox();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(30, 26);
            label1.Name = "label1";
            label1.Size = new Size(62, 15);
            label1.TabIndex = 0;
            label1.Text = "Student ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(30, 61);
            label2.Name = "label2";
            label2.Size = new Size(83, 15);
            label2.TabIndex = 1;
            label2.Text = "Student Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(30, 98);
            label3.Name = "label3";
            label3.Size = new Size(72, 15);
            label3.TabIndex = 2;
            label3.Text = "Student Age";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.ForeColor = SystemColors.ButtonFace;
            label4.Location = new Point(29, 138);
            label4.Name = "label4";
            label4.Size = new Size(73, 15);
            label4.TabIndex = 3;
            label4.Text = "Student GPA";
            // 
            // txtId
            // 
            txtId.Location = new Point(176, 23);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 23);
            txtId.TabIndex = 4;
            // 
            // txtName
            // 
            txtName.Location = new Point(176, 58);
            txtName.Name = "txtName";
            txtName.Size = new Size(100, 23);
            txtName.TabIndex = 5;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(176, 98);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(100, 23);
            txtAge.TabIndex = 6;
            // 
            // txtGPA
            // 
            txtGPA.Location = new Point(176, 138);
            txtGPA.Name = "txtGPA";
            txtGPA.Size = new Size(100, 23);
            txtGPA.TabIndex = 7;
            // 
            // btnCreate
            // 
            btnCreate.ForeColor = SystemColors.ActiveCaptionText;
            btnCreate.Location = new Point(83, 184);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(119, 23);
            btnCreate.TabIndex = 8;
            btnCreate.Text = "Create Student";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnJSONSer
            // 
            btnJSONSer.Location = new Point(6, 22);
            btnJSONSer.Name = "btnJSONSer";
            btnJSONSer.Size = new Size(119, 23);
            btnJSONSer.TabIndex = 9;
            btnJSONSer.Text = "JSON Serialize";
            btnJSONSer.UseVisualStyleBackColor = true;
            btnJSONSer.Click += btnJSONSer_Click;
            // 
            // btnDSer
            // 
            btnDSer.Location = new Point(131, 22);
            btnDSer.Name = "btnDSer";
            btnDSer.Size = new Size(119, 23);
            btnDSer.TabIndex = 10;
            btnDSer.Text = "JSON DeSerialize";
            btnDSer.UseVisualStyleBackColor = true;
            btnDSer.Click += btnDSer_Click;
            // 
            // btnXMLSer
            // 
            btnXMLSer.Location = new Point(6, 51);
            btnXMLSer.Name = "btnXMLSer";
            btnXMLSer.Size = new Size(119, 23);
            btnXMLSer.TabIndex = 11;
            btnXMLSer.Text = "XML Serialize";
            btnXMLSer.UseVisualStyleBackColor = true;
            btnXMLSer.Click += btnXMLSer_Click;
            // 
            // btnXMLDSer
            // 
            btnXMLDSer.Location = new Point(131, 51);
            btnXMLDSer.Name = "btnXMLDSer";
            btnXMLDSer.Size = new Size(119, 23);
            btnXMLDSer.TabIndex = 12;
            btnXMLDSer.Text = "XML DeSerialize";
            btnXMLDSer.UseVisualStyleBackColor = true;
            btnXMLDSer.Click += btnXMLDSer_Click;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = Color.Transparent;
            groupBox1.Controls.Add(txtId);
            groupBox1.Controls.Add(txtName);
            groupBox1.Controls.Add(txtAge);
            groupBox1.Controls.Add(txtGPA);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(btnCreate);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.ForeColor = SystemColors.ButtonFace;
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(311, 223);
            groupBox1.TabIndex = 13;
            groupBox1.TabStop = false;
            groupBox1.Text = "Student Info";
            // 
            // groupBox2
            // 
            groupBox2.BackColor = Color.Transparent;
            groupBox2.Controls.Add(btnBiDeSer);
            groupBox2.Controls.Add(btnBiSer);
            groupBox2.Controls.Add(btnJSONSer);
            groupBox2.Controls.Add(btnDSer);
            groupBox2.Controls.Add(btnXMLDSer);
            groupBox2.Controls.Add(btnXMLSer);
            groupBox2.Location = new Point(329, 12);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(262, 121);
            groupBox2.TabIndex = 14;
            groupBox2.TabStop = false;
            groupBox2.Text = "List Export";
            // 
            // btnBiDeSer
            // 
            btnBiDeSer.Location = new Point(131, 80);
            btnBiDeSer.Name = "btnBiDeSer";
            btnBiDeSer.Size = new Size(119, 23);
            btnBiDeSer.TabIndex = 14;
            btnBiDeSer.Text = "Binary DeSerialize";
            btnBiDeSer.UseVisualStyleBackColor = true;
            btnBiDeSer.Click += btnBiDeSer_Click;
            // 
            // btnBiSer
            // 
            btnBiSer.Location = new Point(6, 80);
            btnBiSer.Name = "btnBiSer";
            btnBiSer.Size = new Size(119, 23);
            btnBiSer.TabIndex = 13;
            btnBiSer.Text = "Binary Serialize";
            btnBiSer.UseVisualStyleBackColor = true;
            btnBiSer.Click += btnBiSer_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.BackgroundColor = SystemColors.ActiveCaption;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(6, 16);
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.Size = new Size(413, 169);
            dgvStudents.TabIndex = 16;
            dgvStudents.CellContentClick += dgvStudents_CellContentClick;
            // 
            // groupBox3
            // 
            groupBox3.BackColor = Color.Transparent;
            groupBox3.Controls.Add(dgvStudents);
            groupBox3.Location = new Point(12, 241);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(425, 191);
            groupBox3.TabIndex = 17;
            groupBox3.TabStop = false;
            groupBox3.Text = "Students List";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            ClientSize = new Size(601, 433);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Form1";
            Text = "Student Admin Portal";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox txtId;
        private TextBox txtName;
        private TextBox txtAge;
        private TextBox txtGPA;
        private Button btnCreate;
        private Button btnJSONSer;
        private Button btnDSer;
        private Button btnXMLSer;
        private Button btnXMLDSer;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private DataGridView dgvStudents;
        private GroupBox groupBox3;
        private Button btnBiDeSer;
        private Button btnBiSer;
    }
}
