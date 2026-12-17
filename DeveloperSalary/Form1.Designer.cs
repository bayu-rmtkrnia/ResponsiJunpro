namespace DeveloperSalary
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
            lblNama = new Label();
            txtNama = new TextBox();
            txtFitur = new TextBox();
            txtBug = new TextBox();
            cbProyek = new ComboBox();
            cbStatus = new ComboBox();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            label12 = new Label();
            label13 = new Label();
            label14 = new Label();
            label15 = new Label();
            label16 = new Label();
            label17 = new Label();
            btnInsert = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvData = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)dgvData).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(236, 9);
            label1.Name = "label1";
            label1.Size = new Size(87, 25);
            label1.TabIndex = 0;
            label1.Text = "Devecap";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(171, 38);
            label2.Name = "label2";
            label2.Size = new Size(202, 15);
            label2.TabIndex = 1;
            label2.Text = "Developer Team Performance Tracker";
            // 
            // lblNama
            // 
            lblNama.AutoSize = true;
            lblNama.Location = new Point(37, 94);
            lblNama.Name = "lblNama";
            lblNama.Size = new Size(95, 15);
            lblNama.TabIndex = 2;
            lblNama.Text = "Nama Developer";
            // 
            // txtNama
            // 
            txtNama.Location = new Point(142, 94);
            txtNama.Name = "txtNama";
            txtNama.Size = new Size(121, 23);
            txtNama.TabIndex = 3;
            txtNama.TextChanged += txtNama_TextChanged;
            // 
            // txtFitur
            // 
            txtFitur.Location = new Point(142, 219);
            txtFitur.Name = "txtFitur";
            txtFitur.Size = new Size(74, 23);
            txtFitur.TabIndex = 4;
            txtFitur.TextChanged += txtFitur_TextChanged;
            // 
            // txtBug
            // 
            txtBug.Location = new Point(142, 248);
            txtBug.Name = "txtBug";
            txtBug.Size = new Size(74, 23);
            txtBug.TabIndex = 5;
            txtBug.TextChanged += txtBug_TextChanged;
            // 
            // cbProyek
            // 
            cbProyek.FormattingEnabled = true;
            cbProyek.Location = new Point(142, 123);
            cbProyek.Name = "cbProyek";
            cbProyek.Size = new Size(121, 23);
            cbProyek.TabIndex = 6;
            cbProyek.SelectedIndexChanged += cbProyek_SelectedIndexChanged;
            // 
            // cbStatus
            // 
            cbStatus.FormattingEnabled = true;
            cbStatus.Location = new Point(142, 152);
            cbStatus.Name = "cbStatus";
            cbStatus.Size = new Size(121, 23);
            cbStatus.TabIndex = 7;
            cbStatus.SelectedIndexChanged += cbStatus_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(37, 123);
            label4.Name = "label4";
            label4.Size = new Size(69, 15);
            label4.TabIndex = 8;
            label4.Text = "Pilih Proyek";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(37, 155);
            label5.Name = "label5";
            label5.Size = new Size(83, 15);
            label5.TabIndex = 9;
            label5.Text = "Status Kontrak";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold);
            label6.Location = new Point(37, 67);
            label6.Name = "label6";
            label6.Size = new Size(114, 15);
            label6.TabIndex = 10;
            label6.Text = "DATA DEVELOPER";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold);
            label7.Location = new Point(43, 196);
            label7.Name = "label7";
            label7.Size = new Size(97, 15);
            label7.TabIndex = 11;
            label7.Text = "DATA KINERJA";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(43, 219);
            label8.Name = "label8";
            label8.Size = new Size(69, 15);
            label8.TabIndex = 12;
            label8.Text = "Fitur Selesai";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(43, 248);
            label9.Name = "label9";
            label9.Size = new Size(69, 15);
            label9.TabIndex = 13;
            label9.Text = "Jumlah Bug";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(126, 219);
            label10.Name = "label10";
            label10.Size = new Size(10, 15);
            label10.TabIndex = 14;
            label10.Text = ":";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(126, 248);
            label11.Name = "label11";
            label11.Size = new Size(10, 15);
            label11.TabIndex = 15;
            label11.Text = ":";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(127, 94);
            label12.Name = "label12";
            label12.RightToLeft = RightToLeft.Yes;
            label12.Size = new Size(10, 15);
            label12.TabIndex = 16;
            label12.Text = ":";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(127, 123);
            label13.Name = "label13";
            label13.Size = new Size(10, 15);
            label13.TabIndex = 17;
            label13.Text = ":";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(127, 152);
            label14.Name = "label14";
            label14.Size = new Size(10, 15);
            label14.TabIndex = 18;
            label14.Text = ":";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(237, 221);
            label15.Name = "label15";
            label15.Size = new Size(133, 15);
            label15.TabIndex = 19;
            label15.Text = "(Jumlah Fitur yg selesai)";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(240, 253);
            label16.Name = "label16";
            label16.Size = new Size(153, 15);
            label16.TabIndex = 20;
            label16.Text = "(Jumlah bug yg ditemukan)";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Font = new Font("Segoe UI Black", 9F, FontStyle.Bold);
            label17.Location = new Point(43, 325);
            label17.Name = "label17";
            label17.Size = new Size(139, 15);
            label17.TabIndex = 21;
            label17.Text = "DATA PERFORMA TIM";
            // 
            // btnInsert
            // 
            btnInsert.Location = new Point(61, 292);
            btnInsert.Name = "btnInsert";
            btnInsert.Size = new Size(117, 23);
            btnInsert.TabIndex = 22;
            btnInsert.Text = "Insert";
            btnInsert.UseVisualStyleBackColor = true;
            btnInsert.Click += btnInsert_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(206, 292);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(117, 23);
            btnUpdate.TabIndex = 23;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(370, 292);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(117, 23);
            btnDelete.TabIndex = 24;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvData
            // 
            dgvData.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvData.Location = new Point(43, 343);
            dgvData.Name = "dgvData";
            dgvData.Size = new Size(466, 147);
            dgvData.TabIndex = 25;
            dgvData.CellClick += dgvData_CellClick;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(536, 519);
            Controls.Add(dgvData);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnInsert);
            Controls.Add(label17);
            Controls.Add(label16);
            Controls.Add(label15);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(label12);
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(cbStatus);
            Controls.Add(cbProyek);
            Controls.Add(txtBug);
            Controls.Add(txtFitur);
            Controls.Add(txtNama);
            Controls.Add(lblNama);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dgvData).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label lblNama;
        private TextBox txtNama;
        private TextBox txtFitur;
        private TextBox txtBug;
        private ComboBox cbProyek;
        private ComboBox cbStatus;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
        private Label label12;
        private Label label13;
        private Label label14;
        private Label label15;
        private Label label16;
        private Label label17;
        private Button btnInsert;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvData;
    }
}
