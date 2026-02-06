namespace AyuboLiesure_PVT_LTD
{
    partial class hirePaymentForm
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
            this.hirePaymentLoadTable = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.PaymentTypeIDComboBox = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.updateBtn = new System.Windows.Forms.Button();
            this.TotalAmountBox = new System.Windows.Forms.TextBox();
            this.OvernightStayChargeBox = new System.Windows.Forms.TextBox();
            this.VehicleNightParkChargeBox = new System.Windows.Forms.TextBox();
            this.WaitingChargBox = new System.Windows.Forms.TextBox();
            this.ExtraKMChargeBox = new System.Windows.Forms.TextBox();
            this.BasicHireChargeBox = new System.Windows.Forms.TextBox();
            this.ExtraHourChargeBox = new System.Windows.Forms.TextBox();
            this.insertBtn = new System.Windows.Forms.Button();
            this.exitBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.hirePaymentLoadTable)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // hirePaymentLoadTable
            // 
            this.hirePaymentLoadTable.AllowUserToAddRows = false;
            this.hirePaymentLoadTable.AllowUserToDeleteRows = false;
            this.hirePaymentLoadTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.hirePaymentLoadTable.Location = new System.Drawing.Point(12, 452);
            this.hirePaymentLoadTable.Name = "hirePaymentLoadTable";
            this.hirePaymentLoadTable.ReadOnly = true;
            this.hirePaymentLoadTable.RowHeadersWidth = 62;
            this.hirePaymentLoadTable.RowTemplate.Height = 28;
            this.hirePaymentLoadTable.Size = new System.Drawing.Size(1080, 258);
            this.hirePaymentLoadTable.TabIndex = 14;
            this.hirePaymentLoadTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.hirePaymentLoadTable_CellClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.PaymentTypeIDComboBox);
            this.groupBox1.Controls.Add(this.label9);
            this.groupBox1.Controls.Add(this.label7);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.deleteBtn);
            this.groupBox1.Controls.Add(this.clearBtn);
            this.groupBox1.Controls.Add(this.updateBtn);
            this.groupBox1.Controls.Add(this.TotalAmountBox);
            this.groupBox1.Controls.Add(this.OvernightStayChargeBox);
            this.groupBox1.Controls.Add(this.VehicleNightParkChargeBox);
            this.groupBox1.Controls.Add(this.WaitingChargBox);
            this.groupBox1.Controls.Add(this.ExtraKMChargeBox);
            this.groupBox1.Controls.Add(this.BasicHireChargeBox);
            this.groupBox1.Controls.Add(this.ExtraHourChargeBox);
            this.groupBox1.Controls.Add(this.insertBtn);
            this.groupBox1.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 57);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1080, 380);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Hire Payment Details";
            // 
            // PaymentTypeIDComboBox
            // 
            this.PaymentTypeIDComboBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentTypeIDComboBox.FormattingEnabled = true;
            this.PaymentTypeIDComboBox.Location = new System.Drawing.Point(770, 157);
            this.PaymentTypeIDComboBox.Name = "PaymentTypeIDComboBox";
            this.PaymentTypeIDComboBox.Size = new System.Drawing.Size(292, 30);
            this.PaymentTypeIDComboBox.TabIndex = 3;
            this.PaymentTypeIDComboBox.SelectedIndexChanged += new System.EventHandler(this.PaymentTypeIDComboBox_SelectedIndexChanged_1);
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(594, 160);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(161, 22);
            this.label9.TabIndex = 0;
            this.label9.Text = "Payment Type ID : ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(623, 118);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(132, 22);
            this.label7.TabIndex = 0;
            this.label7.Text = "Total Amount : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(18, 196);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(259, 22);
            this.label5.TabIndex = 0;
            this.label5.Text = "Vehicle Night Parking Charge : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(112, 121);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(165, 22);
            this.label3.TabIndex = 0;
            this.label3.Text = "Extra KM Charge : ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(73, 236);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(204, 22);
            this.label6.TabIndex = 0;
            this.label6.Text = "Overnight Stay Charge : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(130, 159);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(147, 22);
            this.label4.TabIndex = 0;
            this.label4.Text = "Waiting Charge : ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(104, 47);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(173, 22);
            this.label10.TabIndex = 0;
            this.label10.Text = "Basic Hire Charge : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(103, 84);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(174, 22);
            this.label2.TabIndex = 0;
            this.label2.Text = "Extra Hour Charge : ";
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.Orange;
            this.deleteBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.Location = new System.Drawing.Point(958, 329);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(104, 38);
            this.deleteBtn.TabIndex = 2;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.UseVisualStyleBackColor = false;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click_1);
            // 
            // clearBtn
            // 
            this.clearBtn.BackColor = System.Drawing.Color.Orange;
            this.clearBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearBtn.Location = new System.Drawing.Point(576, 329);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(104, 38);
            this.clearBtn.TabIndex = 2;
            this.clearBtn.Text = "Clear";
            this.clearBtn.UseVisualStyleBackColor = false;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click_1);
            // 
            // updateBtn
            // 
            this.updateBtn.BackColor = System.Drawing.Color.Orange;
            this.updateBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateBtn.Location = new System.Drawing.Point(829, 329);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(104, 38);
            this.updateBtn.TabIndex = 2;
            this.updateBtn.Text = "Update";
            this.updateBtn.UseVisualStyleBackColor = false;
            this.updateBtn.Click += new System.EventHandler(this.updateBtn_Click_1);
            // 
            // TotalAmountBox
            // 
            this.TotalAmountBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalAmountBox.Location = new System.Drawing.Point(770, 115);
            this.TotalAmountBox.Name = "TotalAmountBox";
            this.TotalAmountBox.Size = new System.Drawing.Size(292, 30);
            this.TotalAmountBox.TabIndex = 1;
            this.TotalAmountBox.TextChanged += new System.EventHandler(this.TotalAmountBox_TextChanged_1);
            // 
            // OvernightStayChargeBox
            // 
            this.OvernightStayChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.OvernightStayChargeBox.Location = new System.Drawing.Point(296, 233);
            this.OvernightStayChargeBox.Name = "OvernightStayChargeBox";
            this.OvernightStayChargeBox.Size = new System.Drawing.Size(268, 30);
            this.OvernightStayChargeBox.TabIndex = 1;
            this.OvernightStayChargeBox.TextChanged += new System.EventHandler(this.OvernightStayChargeBox_TextChanged_1);
            // 
            // VehicleNightParkChargeBox
            // 
            this.VehicleNightParkChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VehicleNightParkChargeBox.Location = new System.Drawing.Point(296, 193);
            this.VehicleNightParkChargeBox.Name = "VehicleNightParkChargeBox";
            this.VehicleNightParkChargeBox.Size = new System.Drawing.Size(268, 30);
            this.VehicleNightParkChargeBox.TabIndex = 1;
            this.VehicleNightParkChargeBox.TextChanged += new System.EventHandler(this.VehicleNightParkChargeBox_TextChanged_1);
            // 
            // WaitingChargBox
            // 
            this.WaitingChargBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.WaitingChargBox.Location = new System.Drawing.Point(296, 156);
            this.WaitingChargBox.Name = "WaitingChargBox";
            this.WaitingChargBox.Size = new System.Drawing.Size(268, 30);
            this.WaitingChargBox.TabIndex = 1;
            this.WaitingChargBox.TextChanged += new System.EventHandler(this.WaitingChargBox_TextChanged_1);
            // 
            // ExtraKMChargeBox
            // 
            this.ExtraKMChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExtraKMChargeBox.Location = new System.Drawing.Point(296, 118);
            this.ExtraKMChargeBox.Name = "ExtraKMChargeBox";
            this.ExtraKMChargeBox.Size = new System.Drawing.Size(268, 30);
            this.ExtraKMChargeBox.TabIndex = 1;
            this.ExtraKMChargeBox.TextChanged += new System.EventHandler(this.ExtraKMChargeBox_TextChanged_1);
            // 
            // BasicHireChargeBox
            // 
            this.BasicHireChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BasicHireChargeBox.Location = new System.Drawing.Point(296, 44);
            this.BasicHireChargeBox.Name = "BasicHireChargeBox";
            this.BasicHireChargeBox.Size = new System.Drawing.Size(268, 30);
            this.BasicHireChargeBox.TabIndex = 1;
            this.BasicHireChargeBox.TextChanged += new System.EventHandler(this.BasicHireChargeBox_TextChanged_1);
            // 
            // ExtraHourChargeBox
            // 
            this.ExtraHourChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ExtraHourChargeBox.Location = new System.Drawing.Point(296, 81);
            this.ExtraHourChargeBox.Name = "ExtraHourChargeBox";
            this.ExtraHourChargeBox.Size = new System.Drawing.Size(268, 30);
            this.ExtraHourChargeBox.TabIndex = 1;
            this.ExtraHourChargeBox.TextChanged += new System.EventHandler(this.ExtraHourChargeBox_TextChanged_1);
            // 
            // insertBtn
            // 
            this.insertBtn.BackColor = System.Drawing.Color.Orange;
            this.insertBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insertBtn.Location = new System.Drawing.Point(701, 329);
            this.insertBtn.Name = "insertBtn";
            this.insertBtn.Size = new System.Drawing.Size(104, 38);
            this.insertBtn.TabIndex = 2;
            this.insertBtn.Text = "Insert";
            this.insertBtn.UseVisualStyleBackColor = false;
            this.insertBtn.Click += new System.EventHandler(this.insertBtn_Click_1);
            // 
            // exitBtn
            // 
            this.exitBtn.BackColor = System.Drawing.SystemColors.Control;
            this.exitBtn.FlatAppearance.BorderSize = 0;
            this.exitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitBtn.Font = new System.Drawing.Font("Century Gothic", 16F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(2)))), ((int)(((byte)(62)))), ((int)(((byte)(138)))));
            this.exitBtn.Location = new System.Drawing.Point(1049, 0);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(55, 49);
            this.exitBtn.TabIndex = 16;
            this.exitBtn.Text = "X";
            this.exitBtn.UseVisualStyleBackColor = false;
            this.exitBtn.Click += new System.EventHandler(this.exitBtn_Click);
            // 
            // hirePaymentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1104, 722);
            this.Controls.Add(this.exitBtn);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.hirePaymentLoadTable);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "hirePaymentForm";
            this.Text = "Hire Payment";
            this.Load += new System.EventHandler(this.hirePaymentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.hirePaymentLoadTable)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView hirePaymentLoadTable;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox PaymentTypeIDComboBox;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Button updateBtn;
        private System.Windows.Forms.TextBox TotalAmountBox;
        private System.Windows.Forms.TextBox OvernightStayChargeBox;
        private System.Windows.Forms.TextBox VehicleNightParkChargeBox;
        private System.Windows.Forms.TextBox WaitingChargBox;
        private System.Windows.Forms.TextBox ExtraKMChargeBox;
        private System.Windows.Forms.TextBox BasicHireChargeBox;
        private System.Windows.Forms.TextBox ExtraHourChargeBox;
        private System.Windows.Forms.Button insertBtn;
        private System.Windows.Forms.Button exitBtn;
    }
}