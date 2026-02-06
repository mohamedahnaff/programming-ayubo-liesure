namespace AyuboLiesure_PVT_LTD
{
    partial class RentalPanelForm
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
            this.rentRateBtn = new System.Windows.Forms.Button();
            this.rentalBtn = new System.Windows.Forms.Button();
            this.rentalPaymentBtn = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox2.Controls.Add(this.paymentTypeBtn);
            this.groupBox2.Controls.Add(this.rentRateBtn);
            this.groupBox2.Controls.Add(this.rentalBtn);
            this.groupBox2.Controls.Add(this.rentalPaymentBtn);
            this.groupBox2.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(38, 28);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(555, 316);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "RENTAL";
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
            // rentRateBtn
            // 
            this.rentRateBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rentRateBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rentRateBtn.Location = new System.Drawing.Point(119, 175);
            this.rentRateBtn.Name = "rentRateBtn";
            this.rentRateBtn.Size = new System.Drawing.Size(296, 47);
            this.rentRateBtn.TabIndex = 0;
            this.rentRateBtn.Text = "RENT RATE";
            this.rentRateBtn.UseVisualStyleBackColor = false;
            this.rentRateBtn.Click += new System.EventHandler(this.rentRateBtn_Click);
            // 
            // rentalBtn
            // 
            this.rentalBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rentalBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rentalBtn.Location = new System.Drawing.Point(119, 49);
            this.rentalBtn.Name = "rentalBtn";
            this.rentalBtn.Size = new System.Drawing.Size(296, 47);
            this.rentalBtn.TabIndex = 0;
            this.rentalBtn.Text = "RENTAL";
            this.rentalBtn.UseVisualStyleBackColor = false;
            this.rentalBtn.Click += new System.EventHandler(this.rentalBtn_Click);
            // 
            // rentalPaymentBtn
            // 
            this.rentalPaymentBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.rentalPaymentBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rentalPaymentBtn.Location = new System.Drawing.Point(119, 112);
            this.rentalPaymentBtn.Name = "rentalPaymentBtn";
            this.rentalPaymentBtn.Size = new System.Drawing.Size(296, 47);
            this.rentalPaymentBtn.TabIndex = 0;
            this.rentalPaymentBtn.Text = "RENTAL PAYMENT";
            this.rentalPaymentBtn.UseVisualStyleBackColor = false;
            this.rentalPaymentBtn.Click += new System.EventHandler(this.rentalPaymentBtn_Click);
            // 
            // RentalPanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(643, 368);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "RentalPanelForm";
            this.Text = "RentalPanel";
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button paymentTypeBtn;
        private System.Windows.Forms.Button rentRateBtn;
        private System.Windows.Forms.Button rentalBtn;
        private System.Windows.Forms.Button rentalPaymentBtn;
    }
}