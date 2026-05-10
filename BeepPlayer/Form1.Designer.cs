namespace BeepPlayer
{
    partial class fm
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.btn1 = new System.Windows.Forms.Button();
            this.btn2 = new System.Windows.Forms.Button();
            this.btn3 = new System.Windows.Forms.Button();
            this.btn4 = new System.Windows.Forms.Button();
            this.btn5 = new System.Windows.Forms.Button();
            this.btn6 = new System.Windows.Forms.Button();
            this.btn7 = new System.Windows.Forms.Button();
            this.btn8 = new System.Windows.Forms.Button();
            this.palMain = new System.Windows.Forms.Panel();
            this.palMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn1
            // 
            this.btn1.Location = new System.Drawing.Point(67, 125);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(75, 143);
            this.btn1.TabIndex = 0;
            this.btn1.Text = "Do";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // btn2
            // 
            this.btn2.Location = new System.Drawing.Point(148, 125);
            this.btn2.Name = "btn2";
            this.btn2.Size = new System.Drawing.Size(75, 143);
            this.btn2.TabIndex = 1;
            this.btn2.Text = "Re";
            this.btn2.UseVisualStyleBackColor = true;
            this.btn2.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // btn3
            // 
            this.btn3.Location = new System.Drawing.Point(229, 125);
            this.btn3.Name = "btn3";
            this.btn3.Size = new System.Drawing.Size(75, 143);
            this.btn3.TabIndex = 2;
            this.btn3.Text = "Mi";
            this.btn3.UseVisualStyleBackColor = true;
            this.btn3.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // btn4
            // 
            this.btn4.Location = new System.Drawing.Point(310, 125);
            this.btn4.Name = "btn4";
            this.btn4.Size = new System.Drawing.Size(75, 143);
            this.btn4.TabIndex = 3;
            this.btn4.Text = "Fa";
            this.btn4.UseVisualStyleBackColor = true;
            this.btn4.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // btn5
            // 
            this.btn5.Location = new System.Drawing.Point(391, 125);
            this.btn5.Name = "btn5";
            this.btn5.Size = new System.Drawing.Size(75, 143);
            this.btn5.TabIndex = 4;
            this.btn5.Text = "So";
            this.btn5.UseVisualStyleBackColor = true;
            this.btn5.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // btn6
            // 
            this.btn6.Location = new System.Drawing.Point(472, 125);
            this.btn6.Name = "btn6";
            this.btn6.Size = new System.Drawing.Size(75, 143);
            this.btn6.TabIndex = 5;
            this.btn6.Text = "La";
            this.btn6.UseVisualStyleBackColor = true;
            this.btn6.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // btn7
            // 
            this.btn7.Location = new System.Drawing.Point(553, 125);
            this.btn7.Name = "btn7";
            this.btn7.Size = new System.Drawing.Size(75, 143);
            this.btn7.TabIndex = 6;
            this.btn7.Text = "Si";
            this.btn7.UseVisualStyleBackColor = true;
            this.btn7.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // btn8
            // 
            this.btn8.ForeColor = System.Drawing.Color.Red;
            this.btn8.Location = new System.Drawing.Point(634, 125);
            this.btn8.Name = "btn8";
            this.btn8.Size = new System.Drawing.Size(75, 143);
            this.btn8.TabIndex = 7;
            this.btn8.Text = "Do";
            this.btn8.UseVisualStyleBackColor = true;
            this.btn8.Click += new System.EventHandler(this.btn1_Click_1);
            // 
            // palMain
            // 
            this.palMain.Controls.Add(this.btn1);
            this.palMain.Controls.Add(this.btn8);
            this.palMain.Controls.Add(this.btn2);
            this.palMain.Controls.Add(this.btn7);
            this.palMain.Controls.Add(this.btn3);
            this.palMain.Controls.Add(this.btn6);
            this.palMain.Controls.Add(this.btn4);
            this.palMain.Controls.Add(this.btn5);
            this.palMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.palMain.Location = new System.Drawing.Point(0, 0);
            this.palMain.Name = "palMain";
            this.palMain.Size = new System.Drawing.Size(800, 450);
            this.palMain.TabIndex = 8;
            // 
            // fm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.palMain);
            this.Name = "fm";
            this.Text = "frmBeepPlayer";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.SizeChanged += new System.EventHandler(this.Form1_SizeChanged);
            this.palMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.Button btn2;
        private System.Windows.Forms.Button btn3;
        private System.Windows.Forms.Button btn4;
        private System.Windows.Forms.Button btn5;
        private System.Windows.Forms.Button btn6;
        private System.Windows.Forms.Button btn7;
        private System.Windows.Forms.Button btn8;
        private System.Windows.Forms.Panel palMain;
    }
}

