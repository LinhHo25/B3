namespace b3
{
    partial class Form1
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
            this.lblten = new System.Windows.Forms.Label();
            this.lblNS = new System.Windows.Forms.Label();
            this.lblGT = new System.Windows.Forms.Label();
            this.lblST = new System.Windows.Forms.Label();
            this.txtHoten = new System.Windows.Forms.TextBox();
            this.dtpNS = new System.Windows.Forms.DateTimePicker();
            this.cbTT = new System.Windows.Forms.CheckBox();
            this.cbPA = new System.Windows.Forms.CheckBox();
            this.cbDL = new System.Windows.Forms.CheckBox();
            this.rbNam = new System.Windows.Forms.RadioButton();
            this.rdNu = new System.Windows.Forms.RadioButton();
            this.btnTT = new System.Windows.Forms.Button();
            this.gbTT = new System.Windows.Forms.GroupBox();
            this.SuspendLayout();
            // 
            // lblten
            // 
            this.lblten.AutoSize = true;
            this.lblten.Location = new System.Drawing.Point(23, 62);
            this.lblten.Name = "lblten";
            this.lblten.Size = new System.Drawing.Size(52, 16);
            this.lblten.TabIndex = 1;
            this.lblten.Text = "Họ Tên";
            // 
            // lblNS
            // 
            this.lblNS.AutoSize = true;
            this.lblNS.Location = new System.Drawing.Point(453, 65);
            this.lblNS.Name = "lblNS";
            this.lblNS.Size = new System.Drawing.Size(69, 16);
            this.lblNS.TabIndex = 2;
            this.lblNS.Text = "Ngày Sinh";
            // 
            // lblGT
            // 
            this.lblGT.AutoSize = true;
            this.lblGT.Location = new System.Drawing.Point(29, 120);
            this.lblGT.Name = "lblGT";
            this.lblGT.Size = new System.Drawing.Size(60, 16);
            this.lblGT.TabIndex = 3;
            this.lblGT.Text = "GIới Tính";
            // 
            // lblST
            // 
            this.lblST.AutoSize = true;
            this.lblST.Location = new System.Drawing.Point(390, 120);
            this.lblST.Name = "lblST";
            this.lblST.Size = new System.Drawing.Size(60, 16);
            this.lblST.TabIndex = 4;
            this.lblST.Text = "Sở Thích";
            // 
            // txtHoten
            // 
            this.txtHoten.Location = new System.Drawing.Point(92, 59);
            this.txtHoten.Name = "txtHoten";
            this.txtHoten.Size = new System.Drawing.Size(333, 22);
            this.txtHoten.TabIndex = 5;
            // 
            // dtpNS
            // 
            this.dtpNS.Location = new System.Drawing.Point(542, 60);
            this.dtpNS.Name = "dtpNS";
            this.dtpNS.Size = new System.Drawing.Size(200, 22);
            this.dtpNS.TabIndex = 6;
            // 
            // cbTT
            // 
            this.cbTT.AutoSize = true;
            this.cbTT.Location = new System.Drawing.Point(456, 119);
            this.cbTT.Name = "cbTT";
            this.cbTT.Size = new System.Drawing.Size(88, 20);
            this.cbTT.TabIndex = 7;
            this.cbTT.Text = "Thể Thao";
            this.cbTT.UseVisualStyleBackColor = true;
            // 
            // cbPA
            // 
            this.cbPA.AutoSize = true;
            this.cbPA.Location = new System.Drawing.Point(568, 119);
            this.cbPA.Name = "cbPA";
            this.cbPA.Size = new System.Drawing.Size(85, 20);
            this.cbPA.TabIndex = 8;
            this.cbPA.Text = "Phim Ảnh";
            this.cbPA.UseVisualStyleBackColor = true;
            // 
            // cbDL
            // 
            this.cbDL.AutoSize = true;
            this.cbDL.Location = new System.Drawing.Point(683, 120);
            this.cbDL.Name = "cbDL";
            this.cbDL.Size = new System.Drawing.Size(73, 20);
            this.cbDL.TabIndex = 9;
            this.cbDL.Text = "Du Lịch";
            this.cbDL.UseVisualStyleBackColor = true;
            // 
            // rbNam
            // 
            this.rbNam.AutoSize = true;
            this.rbNam.Location = new System.Drawing.Point(108, 116);
            this.rbNam.Name = "rbNam";
            this.rbNam.Size = new System.Drawing.Size(57, 20);
            this.rbNam.TabIndex = 10;
            this.rbNam.TabStop = true;
            this.rbNam.Text = "Nam";
            this.rbNam.UseVisualStyleBackColor = true;
            // 
            // rdNu
            // 
            this.rdNu.AutoSize = true;
            this.rdNu.Location = new System.Drawing.Point(217, 116);
            this.rdNu.Name = "rdNu";
            this.rdNu.Size = new System.Drawing.Size(45, 20);
            this.rdNu.TabIndex = 11;
            this.rdNu.TabStop = true;
            this.rdNu.Text = "Nữ";
            this.rdNu.UseVisualStyleBackColor = true;
            this.rdNu.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // btnTT
            // 
            this.btnTT.Location = new System.Drawing.Point(646, 165);
            this.btnTT.Name = "btnTT";
            this.btnTT.Size = new System.Drawing.Size(141, 23);
            this.btnTT.TabIndex = 12;
            this.btnTT.Text = "Xuất Thông Tin";
            this.btnTT.UseVisualStyleBackColor = true;
            this.btnTT.Click += new System.EventHandler(this.btnTT_Click);
            // 
            // gbTT
            // 
            this.gbTT.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.gbTT.Location = new System.Drawing.Point(12, 12);
            this.gbTT.Name = "gbTT";
            this.gbTT.Size = new System.Drawing.Size(826, 207);
            this.gbTT.TabIndex = 13;
            this.gbTT.TabStop = false;
            this.gbTT.Text = "Thông Tin";
            this.gbTT.Enter += new System.EventHandler(this.gbTT_Enter);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(850, 245);
            this.Controls.Add(this.btnTT);
            this.Controls.Add(this.rdNu);
            this.Controls.Add(this.rbNam);
            this.Controls.Add(this.cbDL);
            this.Controls.Add(this.cbPA);
            this.Controls.Add(this.cbTT);
            this.Controls.Add(this.dtpNS);
            this.Controls.Add(this.txtHoten);
            this.Controls.Add(this.lblST);
            this.Controls.Add(this.lblGT);
            this.Controls.Add(this.lblNS);
            this.Controls.Add(this.lblten);
            this.Controls.Add(this.gbTT);
            this.Name = "Form1";
            this.Text = "Demo myclass";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label lblten;
        private System.Windows.Forms.Label lblNS;
        private System.Windows.Forms.Label lblGT;
        private System.Windows.Forms.Label lblST;
        private System.Windows.Forms.TextBox txtHoten;
        private System.Windows.Forms.DateTimePicker dtpNS;
        private System.Windows.Forms.CheckBox cbTT;
        private System.Windows.Forms.CheckBox cbPA;
        private System.Windows.Forms.CheckBox cbDL;
        private System.Windows.Forms.RadioButton rbNam;
        private System.Windows.Forms.RadioButton rdNu;
        private System.Windows.Forms.Button btnTT;
        private System.Windows.Forms.GroupBox gbTT;
    }
}

