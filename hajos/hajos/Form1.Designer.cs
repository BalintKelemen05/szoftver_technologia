namespace hajos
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
            dGW_kerdesek = new DataGridView();
            valasz_Gomb1 = new ValaszGomb();
            valaszGomb2 = new ValaszGomb();
            valaszGomb3 = new ValaszGomb();
            tb_kerdes = new TextBox();
            pictureBox1 = new PictureBox();
            btn_tovabb = new Button();
            ((System.ComponentModel.ISupportInitialize)dGW_kerdesek).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // dGW_kerdesek
            // 
            dGW_kerdesek.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dGW_kerdesek.Location = new Point(12, 12);
            dGW_kerdesek.Name = "dGW_kerdesek";
            dGW_kerdesek.Size = new Size(405, 298);
            dGW_kerdesek.TabIndex = 0;
            // 
            // valasz_Gomb1
            // 
            valasz_Gomb1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            valasz_Gomb1.BackColor = Color.LightGray;
            valasz_Gomb1.BorderStyle = BorderStyle.None;
            valasz_Gomb1.Location = new Point(85, 363);
            valasz_Gomb1.Multiline = true;
            valasz_Gomb1.Name = "valasz_Gomb1";
            valasz_Gomb1.ReadOnly = true;
            valasz_Gomb1.Size = new Size(162, 42);
            valasz_Gomb1.TabIndex = 1;
            valasz_Gomb1.Click += valasz_Gomb1_Click;
            // 
            // valaszGomb2
            // 
            valaszGomb2.Anchor = AnchorStyles.Bottom;
            valaszGomb2.BackColor = Color.LightGray;
            valaszGomb2.BorderStyle = BorderStyle.None;
            valaszGomb2.Location = new Point(306, 363);
            valaszGomb2.Multiline = true;
            valaszGomb2.Name = "valaszGomb2";
            valaszGomb2.ReadOnly = true;
            valaszGomb2.Size = new Size(162, 42);
            valaszGomb2.TabIndex = 2;
            valaszGomb2.Click += valaszGomb2_Click;
            // 
            // valaszGomb3
            // 
            valaszGomb3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            valaszGomb3.BackColor = Color.LightGray;
            valaszGomb3.BorderStyle = BorderStyle.None;
            valaszGomb3.Location = new Point(516, 363);
            valaszGomb3.Multiline = true;
            valaszGomb3.Name = "valaszGomb3";
            valaszGomb3.ReadOnly = true;
            valaszGomb3.Size = new Size(162, 42);
            valaszGomb3.TabIndex = 3;
            valaszGomb3.Click += valaszGomb3_Click;
            // 
            // tb_kerdes
            // 
            tb_kerdes.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tb_kerdes.Location = new Point(12, 316);
            tb_kerdes.Multiline = true;
            tb_kerdes.Name = "tb_kerdes";
            tb_kerdes.ReadOnly = true;
            tb_kerdes.Size = new Size(776, 23);
            tb_kerdes.TabIndex = 4;
            // 
            // pictureBox1
            // 
            pictureBox1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            pictureBox1.Location = new Point(494, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(281, 298);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            // 
            // btn_tovabb
            // 
            btn_tovabb.Location = new Point(677, 411);
            btn_tovabb.Name = "btn_tovabb";
            btn_tovabb.Size = new Size(111, 27);
            btn_tovabb.TabIndex = 6;
            btn_tovabb.Text = "Tovább";
            btn_tovabb.UseVisualStyleBackColor = true;
            btn_tovabb.Click += btn_tovabb_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btn_tovabb);
            Controls.Add(pictureBox1);
            Controls.Add(tb_kerdes);
            Controls.Add(valaszGomb3);
            Controls.Add(valaszGomb2);
            Controls.Add(valasz_Gomb1);
            Controls.Add(dGW_kerdesek);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dGW_kerdesek).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dGW_kerdesek;
        private ValaszGomb valasz_Gomb1;
        private ValaszGomb valaszGomb2;
        private ValaszGomb valaszGomb3;
        private TextBox tb_kerdes;
        private PictureBox pictureBox1;
        private Button btn_tovabb;
    }
}
