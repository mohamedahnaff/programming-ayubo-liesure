namespace AyuboLiesure_PVT_LTD
{
    partial class VehiclePanelForm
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
            this.fuelTypeBtn = new System.Windows.Forms.Button();
            this.workshopBtn = new System.Windows.Forms.Button();
            this.vehicleBtn = new System.Windows.Forms.Button();
            this.vehicleTypeBtn = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.groupBox2.Controls.Add(this.fuelTypeBtn);
            this.groupBox2.Controls.Add(this.workshopBtn);
            this.groupBox2.Controls.Add(this.vehicleBtn);
            this.groupBox2.Controls.Add(this.vehicleTypeBtn);
            this.groupBox2.Font = new System.Drawing.Font("Cooper Black", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox2.Location = new System.Drawing.Point(44, 26);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(555, 316);
            this.groupBox2.TabIndex = 5;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "VEHICLE";
            // 
            // fuelTypeBtn
            // 
            this.fuelTypeBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.fuelTypeBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fuelTypeBtn.Location = new System.Drawing.Point(119, 239);
            this.fuelTypeBtn.Name = "fuelTypeBtn";
            this.fuelTypeBtn.Size = new System.Drawing.Size(296, 47);
            this.fuelTypeBtn.TabIndex = 0;
            this.fuelTypeBtn.Text = "FUEL TYPE";
            this.fuelTypeBtn.UseVisualStyleBackColor = false;
            this.fuelTypeBtn.Click += new System.EventHandler(this.fuelTypeBtn_Click);
            // 
            // workshopBtn
            // 
            this.workshopBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.workshopBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.workshopBtn.Location = new System.Drawing.Point(119, 175);
            this.workshopBtn.Name = "workshopBtn";
            this.workshopBtn.Size = new System.Drawing.Size(296, 47);
            this.workshopBtn.TabIndex = 0;
            this.workshopBtn.Text = "WORKSHOP";
            this.workshopBtn.UseVisualStyleBackColor = false;
            this.workshopBtn.Click += new System.EventHandler(this.workshopBtn_Click);
            // 
            // vehicleBtn
            // 
            this.vehicleBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.vehicleBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vehicleBtn.Location = new System.Drawing.Point(119, 49);
            this.vehicleBtn.Name = "vehicleBtn";
            this.vehicleBtn.Size = new System.Drawing.Size(296, 47);
            this.vehicleBtn.TabIndex = 0;
            this.vehicleBtn.Text = "VEHICLE";
            this.vehicleBtn.UseVisualStyleBackColor = false;
            this.vehicleBtn.Click += new System.EventHandler(this.vehicleBtn_Click);
            // 
            // vehicleTypeBtn
            // 
            this.vehicleTypeBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.vehicleTypeBtn.Font = new System.Drawing.Font("Bookman Old Style", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vehicleTypeBtn.Location = new System.Drawing.Point(119, 112);
            this.vehicleTypeBtn.Name = "vehicleTypeBtn";
            this.vehicleTypeBtn.Size = new System.Drawing.Size(296, 47);
            this.vehicleTypeBtn.TabIndex = 0;
            this.vehicleTypeBtn.Text = "VEHICLE TYPE";
            this.vehicleTypeBtn.UseVisualStyleBackColor = false;
            this.vehicleTypeBtn.Click += new System.EventHandler(this.vehicleTypeBtn_Click);
            // 
            // VehiclePanelForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(643, 368);
            this.Controls.Add(this.groupBox2);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "VehiclePanelForm";
            this.Text = "VehiclePanel";
            this.groupBox2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button fuelTypeBtn;
        private System.Windows.Forms.Button workshopBtn;
        private System.Windows.Forms.Button vehicleBtn;
        private System.Windows.Forms.Button vehicleTypeBtn;
    }
}