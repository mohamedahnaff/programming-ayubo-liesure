namespace AyuboLiesure_PVT_LTD
{
    partial class HirePanelForm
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.paymentTypeBtn = new System.Windows.Forms.Button();
            this.packagesBtn = new System.Windows.Forms.Button();
            this.hireBtn = new System.Windows.Forms.Button();
            this.hirePaymentBtn = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox2.Controls.Add(this.paymentTypeBtn);
            this.groupBox2.Controls.Add(this.packagesBtn);
            this.groupBox2.Controls.Add(this.hireBtn);
            this.groupBox2.Controls.Add(this.hirePaymentBtn);
            this.groupBox2.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(38, 23);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(555, 316);
            this.groupBox2.TabIndex = 4;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "HIRE";
            // 
            // paymentTypeBtn
            // 
            this.paymentTypeBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.paymentTypeBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.paymentTypeBtn.Location = new System.Drawing.Point(119, 239);
            this.paymentTypeBtn.Name = "paymentTypeBtn";
            this.paymentTypeBtn.Size = new System.Drawing.Size(296, 47);
            this.paymentTypeBtn.TabIndex = 0;
            this.paymentTypeBtn.Text = "PAYMENT TYPE";
            this.paymentTypeBtn.UseVisualStyleBackColor = false;
            this.paymentTypeBtn.Click += new System.EventHandler(this.paymentTypeBtn_Click);
            // 
            // packagesBtn
            // 
            this.packagesBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.packagesBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.packagesBtn.Location = new System.Drawing.Point(119, 175);
            this.packagesBtn.Name = "packagesBtn";
            this.packagesBtn.Size = new System.Drawing.Size(296, 47);
            this.packagesBtn.TabIndex = 0;
            this.packagesBtn.Text = "PACKAGES";
            this.packagesBtn.UseVisualStyleBackColor = false;
            this.packagesBtn.Click += new System.EventHandler(this.packagesBtn_Click);
            // 
            // hireBtn
            // 
            this.hireBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.hireBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hireBtn.Location = new System.Drawing.Point(119, 49);
            this.hireBtn.Name = "hireBtn";
            this.hireBtn.Size = new System.Drawing.Size(296, 47);
            this.hireBtn.TabIndex = 0;
            this.hireBtn.Text = "HIRE";
            this.hireBtn.UseVisualStyleBackColor = false;
            this.hireBtn.Click += new System.EventHandler(this.hireBtn_Click);
            // 
            // hirePaymentBtn
            // 
            this.hirePaymentBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.hirePaymentBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hirePaymentBtn.Location = new System.Drawing.Point(119, 112);
            this.hirePaymentBtn.Name = "hirePaymentBtn";
            this.hirePaymentBtn.Size = new System.Drawing.Size(296, 47);
            this.hirePaymentBtn.TabIndex = 0;
            this.hirePaymentBtn.Text = "HIRE PAYMENT";
            this.hirePaymentBtn.UseVisualStyleBackColor = false;
            this.hirePaymentBtn.Click += new System.EventHandler(this.hirePaymentBtn_Click);
            // 
            // HirePanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(643, 368);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "HirePanelForm";
            this.Text = "HirePanel";
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button packagesBtn;
        private System.Windows.Forms.Button hirePaymentBtn;
        private System.Windows.Forms.Button paymentTypeBtn;
        private System.Windows.Forms.Button hireBtn;
    }
}