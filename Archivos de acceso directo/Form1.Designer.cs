using System.Drawing;
using System.Windows.Forms;

namespace Archivos_de_acceso_directo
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
            txtID = new TextBox();
            txtName = new TextBox();
            txtAge = new TextBox();
            btnSave = new Button();
            btnSearch = new Button();
            btnDelete = new Button();
            btnClear = new Button();
            btnExit = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            listBoxRecords = new ListBox();
            labelTitle = new Label();
            SuspendLayout();
            // 
            // txtID
            // 
            txtID.Location = new Point(67, 98);
            txtID.Name = "txtID";
            txtID.Size = new Size(100, 27);
            txtID.TabIndex = 0;
            txtID.TextChanged += txtID_TextChanged;
            // 
            // txtName
            // 
            txtName.Location = new Point(67, 131);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 27);
            txtName.TabIndex = 1;
            // 
            // txtAge
            // 
            txtAge.Location = new Point(317, 131);
            txtAge.Name = "txtAge";
            txtAge.Size = new Size(60, 27);
            txtAge.TabIndex = 2;
            txtAge.TextChanged += txtAge_TextChanged;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(32, 171);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(84, 38);
            btnSave.TabIndex = 3;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnSearch
            // 
            btnSearch.Location = new Point(122, 171);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(84, 38);
            btnSearch.TabIndex = 4;
            btnSearch.Text = "Buscar";
            btnSearch.UseVisualStyleBackColor = true;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(212, 171);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(84, 38);
            btnDelete.TabIndex = 5;
            btnDelete.Text = "Eliminar";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(302, 171);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(75, 34);
            btnClear.TabIndex = 6;
            btnClear.Text = "Limpiar";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(302, 211);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(75, 32);
            btnExit.TabIndex = 7;
            btnExit.Text = "Salir";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(34, 105);
            label1.Name = "label1";
            label1.Size = new Size(27, 20);
            label1.TabIndex = 8;
            label1.Text = "ID:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(9, 138);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 9;
            label2.Text = "Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(273, 134);
            label3.Name = "label3";
            label3.Size = new Size(39, 20);
            label3.TabIndex = 10;
            label3.Text = "Age:";
            // 
            // listBoxRecords
            // 
            listBoxRecords.Location = new Point(430, 30);
            listBoxRecords.Name = "listBoxRecords";
            listBoxRecords.Size = new Size(300, 350);
            listBoxRecords.TabIndex = 11;
            listBoxRecords.DoubleClick += listBoxRecords_DoubleClick;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            labelTitle.Location = new Point(20, 10);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(300, 45);
            labelTitle.TabIndex = 12;
            labelTitle.Text = "Shortcut files";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(762, 425);
            Controls.Add(label3);
            Controls.Add(listBoxRecords);
            Controls.Add(labelTitle);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtID);
            Controls.Add(txtName);
            Controls.Add(txtAge);
            Controls.Add(btnSave);
            Controls.Add(btnSearch);
            Controls.Add(btnDelete);
            Controls.Add(btnClear);
            Controls.Add(btnExit);
            Name = "Form1";
            Text = "Archivos de acceso directo";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        private TextBox txtID;
        private TextBox txtName;
        private TextBox txtAge;
        private Button btnSave;
        private Button btnSearch;
        private Button btnDelete;
        private Button btnClear;
        private Button btnExit;
        private ListBox listBoxRecords;
        private Label labelTitle;

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
    }
}
