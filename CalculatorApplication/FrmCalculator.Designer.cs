namespace CalculatorApplication
{
    partial class FrmCalculator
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.cBx_Operator = new System.Windows.Forms.ComboBox();
            this.tBx_Input2 = new System.Windows.Forms.TextBox();
            this.tBx_Input1 = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Calculate = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_Answer = new System.Windows.Forms.Label();
            this.lbl_DisplayTotal = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Ebrima", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(125, 122);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(116, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Enter First Number:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Ebrima", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(456, 122);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(133, 15);
            this.label2.TabIndex = 1;
            this.label2.Text = "Enter Second Number:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // cBx_Operator
            // 
            this.cBx_Operator.AllowDrop = true;
            this.cBx_Operator.BackColor = System.Drawing.Color.WhiteSmoke;
            this.cBx_Operator.Font = new System.Drawing.Font("Ebrima", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cBx_Operator.FormattingEnabled = true;
            this.cBx_Operator.Items.AddRange(new object[] {
            "+",
            "-",
            "*",
            "/"});
            this.cBx_Operator.Location = new System.Drawing.Point(320, 150);
            this.cBx_Operator.Name = "cBx_Operator";
            this.cBx_Operator.Size = new System.Drawing.Size(56, 33);
            this.cBx_Operator.TabIndex = 2;
            this.cBx_Operator.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // tBx_Input2
            // 
            this.tBx_Input2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tBx_Input2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tBx_Input2.Font = new System.Drawing.Font("Ebrima", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tBx_Input2.Location = new System.Drawing.Point(441, 151);
            this.tBx_Input2.Name = "tBx_Input2";
            this.tBx_Input2.Size = new System.Drawing.Size(164, 32);
            this.tBx_Input2.TabIndex = 3;
            // 
            // tBx_Input1
            // 
            this.tBx_Input1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.tBx_Input1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.tBx_Input1.Font = new System.Drawing.Font("Ebrima", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tBx_Input1.Location = new System.Drawing.Point(110, 150);
            this.tBx_Input1.Name = "tBx_Input1";
            this.tBx_Input1.Size = new System.Drawing.Size(145, 32);
            this.tBx_Input1.TabIndex = 4;
            this.tBx_Input1.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Britannic Bold", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.Location = new System.Drawing.Point(263, 36);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(168, 30);
            this.label3.TabIndex = 5;
            this.label3.Text = "CALCULATOR";
            // 
            // btn_Calculate
            // 
            this.btn_Calculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.btn_Calculate.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btn_Calculate.Font = new System.Drawing.Font("Ebrima", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_Calculate.ForeColor = System.Drawing.Color.MidnightBlue;
            this.btn_Calculate.Location = new System.Drawing.Point(286, 287);
            this.btn_Calculate.Name = "btn_Calculate";
            this.btn_Calculate.Size = new System.Drawing.Size(122, 40);
            this.btn_Calculate.TabIndex = 6;
            this.btn_Calculate.Text = "Calculate";
            this.btn_Calculate.UseVisualStyleBackColor = false;
            this.btn_Calculate.Click += new System.EventHandler(this.btn_Calculate_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Ebrima", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.Location = new System.Drawing.Point(211, 231);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 17);
            this.label4.TabIndex = 7;
            this.label4.Text = "Answer:";
            // 
            // lbl_Answer
            // 
            this.lbl_Answer.AutoSize = true;
            this.lbl_Answer.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Answer.Font = new System.Drawing.Font("Ebrima", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_Answer.ForeColor = System.Drawing.Color.White;
            this.lbl_Answer.Location = new System.Drawing.Point(286, 230);
            this.lbl_Answer.Name = "lbl_Answer";
            this.lbl_Answer.Size = new System.Drawing.Size(0, 17);
            this.lbl_Answer.TabIndex = 8;
            // 
            // lbl_DisplayTotal
            // 
            this.lbl_DisplayTotal.AutoSize = true;
            this.lbl_DisplayTotal.BackColor = System.Drawing.Color.Transparent;
            this.lbl_DisplayTotal.Font = new System.Drawing.Font("Ebrima", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl_DisplayTotal.ForeColor = System.Drawing.Color.Snow;
            this.lbl_DisplayTotal.Location = new System.Drawing.Point(316, 231);
            this.lbl_DisplayTotal.Name = "lbl_DisplayTotal";
            this.lbl_DisplayTotal.Size = new System.Drawing.Size(117, 20);
            this.lbl_DisplayTotal.TabIndex = 9;
            this.lbl_DisplayTotal.Text = "Answer here.....";
            // 
            // FrmCalculator
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::CalculatorApplication.Properties.Resources.blue;
            this.ClientSize = new System.Drawing.Size(710, 369);
            this.Controls.Add(this.lbl_DisplayTotal);
            this.Controls.Add(this.lbl_Answer);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.btn_Calculate);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.tBx_Input1);
            this.Controls.Add(this.tBx_Input2);
            this.Controls.Add(this.cBx_Operator);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FrmCalculator";
            this.Text = "FrmCalculator";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cBx_Operator;
        private System.Windows.Forms.TextBox tBx_Input2;
        private System.Windows.Forms.TextBox tBx_Input1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Calculate;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lbl_Answer;
        private System.Windows.Forms.Label lbl_DisplayTotal;
    }
}

