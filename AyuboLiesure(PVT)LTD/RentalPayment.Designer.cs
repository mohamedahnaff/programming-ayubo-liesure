namespace AyuboLiesure_PVT_LTD
{
    partial class rentalPaymentForm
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
            this.rentalPaymentLoadTable = new System.Windows.Forms.DataGridView();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.PaymentTypeIDComboBox = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.deleteBtn = new System.Windows.Forms.Button();
            this.clearBtn = new System.Windows.Forms.Button();
            this.updateBtn = new System.Windows.Forms.Button();
            this.TotalAmountBox = new System.Windows.Forms.TextBox();
            this.PayDateBox = new System.Windows.Forms.TextBox();
            this.BasicRentalChargeBox = new System.Windows.Forms.TextBox();
            this.DriverChargeBox = new System.Windows.Forms.TextBox();
            this.VehicleChargeBox = new System.Windows.Forms.TextBox();
            this.insertBtn = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.searchBtn = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.rentalPaymentLoadTable)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rentalPaymentLoadTable
            // 
            this.rentalPaymentLoadTable.AllowUserToAddRows = false;
            this.rentalPaymentLoadTable.AllowUserToDeleteRows = false;
            this.rentalPaymentLoadTable.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.rentalPaymentLoadTable.Location = new System.Drawing.Point(12, 438);
            this.rentalPaymentLoadTable.Name = "rentalPaymentLoadTable";
            this.rentalPaymentLoadTable.ReadOnly = true;
            this.rentalPaymentLoadTable.RowHeadersWidth = 62;
            this.rentalPaymentLoadTable.RowTemplate.Height = 28;
            this.rentalPaymentLoadTable.Size = new System.Drawing.Size(727, 243);
            this.rentalPaymentLoadTable.TabIndex = 18;
            this.rentalPaymentLoadTable.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.rentalPaymentLoadTable_CellClick);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.searchBtn);
            this.groupBox1.Controls.Add(this.textBox1);
            this.groupBox1.Controls.Add(this.PaymentTypeIDComboBox);
            this.groupBox1.Controls.Add(this.label14);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.label10);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.deleteBtn);
            this.groupBox1.Controls.Add(this.clearBtn);
            this.groupBox1.Controls.Add(this.updateBtn);
            this.groupBox1.Controls.Add(this.TotalAmountBox);
            this.groupBox1.Controls.Add(this.PayDateBox);
            this.groupBox1.Controls.Add(this.BasicRentalChargeBox);
            this.groupBox1.Controls.Add(this.DriverChargeBox);
            this.groupBox1.Controls.Add(this.VehicleChargeBox);
            this.groupBox1.Controls.Add(this.insertBtn);
            this.groupBox1.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(727, 420);
            this.groupBox1.TabIndex = 17;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Rental Payment Details";
            // 
            // PaymentTypeIDComboBox
            // 
            this.PaymentTypeIDComboBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PaymentTypeIDComboBox.FormattingEnabled = true;
            this.PaymentTypeIDComboBox.Location = new System.Drawing.Point(214, 302);
            this.PaymentTypeIDComboBox.Name = "PaymentTypeIDComboBox";
            this.PaymentTypeIDComboBox.Size = new System.Drawing.Size(351, 30);
            this.PaymentTypeIDComboBox.TabIndex = 3;
            this.PaymentTypeIDComboBox.SelectedIndexChanged += new System.EventHandler(this.PaymentTypeIDComboBox_SelectedIndexChanged);
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(37, 305);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(161, 22);
            this.label14.TabIndex = 0;
            this.label14.Text = "Payment Type ID : ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(66, 264);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(132, 22);
            this.label5.TabIndex = 0;
            this.label5.Text = "Total Amount : ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(10, 189);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(188, 22);
            this.label3.TabIndex = 0;
            this.label3.Text = "Basic Rental Charge : ";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(101, 227);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(97, 22);
            this.label4.TabIndex = 0;
            this.label4.Text = "Pay Date : ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(58, 115);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(140, 22);
            this.label10.TabIndex = 0;
            this.label10.Text = "Driver Charge : ";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(52, 152);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(146, 22);
            this.label2.TabIndex = 0;
            this.label2.Text = "Vehicle Charge : ";
            // 
            // deleteBtn
            // 
            this.deleteBtn.BackColor = System.Drawing.Color.Orange;
            this.deleteBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.deleteBtn.Location = new System.Drawing.Point(464, 370);
            this.deleteBtn.Name = "deleteBtn";
            this.deleteBtn.Size = new System.Drawing.Size(104, 38);
            this.deleteBtn.TabIndex = 2;
            this.deleteBtn.Text = "Delete";
            this.deleteBtn.UseVisualStyleBackColor = false;
            this.deleteBtn.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // clearBtn
            // 
            this.clearBtn.BackColor = System.Drawing.Color.Orange;
            this.clearBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.clearBtn.Location = new System.Drawing.Point(82, 370);
            this.clearBtn.Name = "clearBtn";
            this.clearBtn.Size = new System.Drawing.Size(104, 38);
            this.clearBtn.TabIndex = 2;
            this.clearBtn.Text = "Clear";
            this.clearBtn.UseVisualStyleBackColor = false;
            this.clearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // updateBtn
            // 
            this.updateBtn.BackColor = System.Drawing.Color.Orange;
            this.updateBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateBtn.Location = new System.Drawing.Point(335, 370);
            this.updateBtn.Name = "updateBtn";
            this.updateBtn.Size = new System.Drawing.Size(104, 38);
            this.updateBtn.TabIndex = 2;
            this.updateBtn.Text = "Update";
            this.updateBtn.UseVisualStyleBackColor = false;
            this.updateBtn.Click += new System.EventHandler(this.updateBtn_Click);
            // 
            // TotalAmountBox
            // 
            this.TotalAmountBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TotalAmountBox.Location = new System.Drawing.Point(214, 261);
            this.TotalAmountBox.Name = "TotalAmountBox";
            this.TotalAmountBox.Size = new System.Drawing.Size(351, 30);
            this.TotalAmountBox.TabIndex = 1;
            this.TotalAmountBox.TextChanged += new System.EventHandler(this.TotalAmountBox_TextChanged);
            // 
            // PayDateBox
            // 
            this.PayDateBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.PayDateBox.Location = new System.Drawing.Point(214, 224);
            this.PayDateBox.Name = "PayDateBox";
            this.PayDateBox.Size = new System.Drawing.Size(351, 30);
            this.PayDateBox.TabIndex = 1;
            this.PayDateBox.TextChanged += new System.EventHandler(this.PayDateBox_TextChanged);
            // 
            // BasicRentalChargeBox
            // 
            this.BasicRentalChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BasicRentalChargeBox.Location = new System.Drawing.Point(214, 186);
            this.BasicRentalChargeBox.Name = "BasicRentalChargeBox";
            this.BasicRentalChargeBox.Size = new System.Drawing.Size(351, 30);
            this.BasicRentalChargeBox.TabIndex = 1;
            this.BasicRentalChargeBox.TextChanged += new System.EventHandler(this.BasicRentalChargeBox_TextChanged);
            // 
            // DriverChargeBox
            // 
            this.DriverChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.DriverChargeBox.Location = new System.Drawing.Point(214, 112);
            this.DriverChargeBox.Name = "DriverChargeBox";
            this.DriverChargeBox.Size = new System.Drawing.Size(351, 30);
            this.DriverChargeBox.TabIndex = 1;
            this.DriverChargeBox.TextChanged += new System.EventHandler(this.DriverChargeBox_TextChanged);
            // 
            // VehicleChargeBox
            // 
            this.VehicleChargeBox.Font = new System.Drawing.Font("Times New Roman", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.VehicleChargeBox.Location = new System.Drawing.Point(214, 149);
            this.VehicleChargeBox.Name = "VehicleChargeBox";
            this.VehicleChargeBox.Size = new System.Drawing.Size(351, 30);
            this.VehicleChargeBox.TabIndex = 1;
            this.VehicleChargeBox.TextChanged += new System.EventHandler(this.VehicleChargeBox_TextChanged);
            // 
            // insertBtn
            // 
            this.insertBtn.BackColor = System.Drawing.Color.Orange;
            this.insertBtn.Font = new System.Drawing.Font("Bodoni MT", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.insertBtn.Location = new System.Drawing.Point(207, 370);
            this.insertBtn.Name = "insertBtn";
            this.insertBtn.Size = new System.Drawing.Size(104, 38);
            this.insertBtn.TabIndex = 2;
            this.insertBtn.Text = "Insert";
            this.insertBtn.UseVisualStyleBackColor = false;
            this.insertBtn.Click += new System.EventHandler(this.insertBtn_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 11F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(216, 49);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(95, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Search : ";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.Location = new System.Drawing.Point(317, 49);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(248, 33);
            this.textBox1.TabIndex = 4;
            // 
            // searchBtn
            // 
            this.searchBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.searchBtn.Font = new System.Drawing.Font("Times New Roman", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchBtn.Location = new System.Drawing.Point(589, 49);
            this.searchBtn.Name = "searchBtn";
            this.searchBtn.Size = new System.Drawing.Size(104, 33);
            this.searchBtn.TabIndex = 5;
            this.searchBtn.Text = "Search";
            this.searchBtn.UseVisualStyleBackColor = false;
            this.searchBtn.Click += new System.EventHandler(this.searchBtn_Click);
            // 
            // rentalPaymentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(754, 693);
            this.Controls.Add(this.rentalPaymentLoadTable);
            this.Controls.Add(this.groupBox1);
            this.Name = "rentalPaymentForm";
            this.Text = "Rental Payment";
            this.Load += new System.EventHandler(this.rentalPaymentForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.rentalPaymentLoadTable)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView rentalPaymentLoadTable;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.ComboBox PaymentTypeIDComboBox;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button deleteBtn;
        private System.Windows.Forms.Button clearBtn;
        private System.Windows.Forms.Button updateBtn;
        private System.Windows.Forms.TextBox TotalAmountBox;
        private System.Windows.Forms.TextBox PayDateBox;
        private System.Windows.Forms.TextBox BasicRentalChargeBox;
        private System.Windows.Forms.TextBox DriverChargeBox;
        private System.Windows.Forms.TextBox VehicleChargeBox;
        private System.Windows.Forms.Button insertBtn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button searchBtn;
        private System.Windows.Forms.TextBox textBox1;
    }
}