namespace SmartParkingSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.grpVehicleRegistration = new System.Windows.Forms.GroupBox();
            this.lblPlateNumber = new System.Windows.Forms.Label();
            this.txtPlateNumber = new System.Windows.Forms.TextBox();
            this.lblVehicleType = new System.Windows.Forms.Label();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.lblHoursParked = new System.Windows.Forms.Label();
            this.txtHoursParked = new System.Windows.Forms.TextBox();
            this.lblAssignedSlot = new System.Windows.Forms.Label();
            this.txtAssignedSlot = new System.Windows.Forms.TextBox();
            this.grpActions = new System.Windows.Forms.GroupBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.grpParkingStatus = new System.Windows.Forms.GroupBox();
            this.grpCurrentTransaction = new System.Windows.Forms.GroupBox();
            this.lblCapPlate = new System.Windows.Forms.Label();
            this.lblTransPlate = new System.Windows.Forms.Label();
            this.lblCapVehicleInfo = new System.Windows.Forms.Label();
            this.lblVehicleInfo = new System.Windows.Forms.Label();
            this.lblCapDuration = new System.Windows.Forms.Label();
            this.lblDuration = new System.Windows.Forms.Label();
            this.lblCapSlot = new System.Windows.Forms.Label();
            this.lblSlot = new System.Windows.Forms.Label();
            this.lblCapOvertimeFee = new System.Windows.Forms.Label();
            this.lblOvertimeFee = new System.Windows.Forms.Label();
            this.grpFeeCalculation = new System.Windows.Forms.GroupBox();
            this.lblCapStandardFee = new System.Windows.Forms.Label();
            this.lblStandardFee = new System.Windows.Forms.Label();
            this.lblCapServiceCharge = new System.Windows.Forms.Label();
            this.lblServiceCharge = new System.Windows.Forms.Label();
            this.lblCapTotal = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.grpPayments = new System.Windows.Forms.GroupBox();
            this.lblCapDiscount = new System.Windows.Forms.Label();
            this.cmbDiscount = new System.Windows.Forms.ComboBox();
            this.lblCapPayAmount = new System.Windows.Forms.Label();
            this.txtPayAmount = new System.Windows.Forms.TextBox();
            this.lblCapChange = new System.Windows.Forms.Label();
            this.lblChange = new System.Windows.Forms.Label();
            this.txtReceipt = new System.Windows.Forms.RichTextBox();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.btnGenerateReceipt = new System.Windows.Forms.Button();
            this.btnClearForm = new System.Windows.Forms.Button();
            this.grpVehicleRegistration.SuspendLayout();
            this.grpActions.SuspendLayout();
            this.grpCurrentTransaction.SuspendLayout();
            this.grpFeeCalculation.SuspendLayout();
            this.grpPayments.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpVehicleRegistration
            // 
            this.grpVehicleRegistration.Controls.Add(this.lblPlateNumber);
            this.grpVehicleRegistration.Controls.Add(this.txtPlateNumber);
            this.grpVehicleRegistration.Controls.Add(this.lblVehicleType);
            this.grpVehicleRegistration.Controls.Add(this.cmbVehicleType);
            this.grpVehicleRegistration.Controls.Add(this.lblHoursParked);
            this.grpVehicleRegistration.Controls.Add(this.txtHoursParked);
            this.grpVehicleRegistration.Controls.Add(this.lblAssignedSlot);
            this.grpVehicleRegistration.Controls.Add(this.txtAssignedSlot);
            this.grpVehicleRegistration.Location = new System.Drawing.Point(7, 75);
            this.grpVehicleRegistration.Name = "grpVehicleRegistration";
            this.grpVehicleRegistration.Size = new System.Drawing.Size(165, 215);
            this.grpVehicleRegistration.TabIndex = 0;
            this.grpVehicleRegistration.TabStop = false;
            this.grpVehicleRegistration.Text = "Vehicle Registration";
            // 
            // lblPlateNumber
            // 
            this.lblPlateNumber.AutoSize = true;
            this.lblPlateNumber.Location = new System.Drawing.Point(10, 22);
            this.lblPlateNumber.Name = "lblPlateNumber";
            this.lblPlateNumber.Size = new System.Drawing.Size(71, 13);
            this.lblPlateNumber.TabIndex = 0;
            this.lblPlateNumber.Text = "Plate Number";
            // 
            // txtPlateNumber
            // 
            this.txtPlateNumber.Location = new System.Drawing.Point(10, 40);
            this.txtPlateNumber.Name = "txtPlateNumber";
            this.txtPlateNumber.Size = new System.Drawing.Size(140, 20);
            this.txtPlateNumber.TabIndex = 1;
            // 
            // lblVehicleType
            // 
            this.lblVehicleType.AutoSize = true;
            this.lblVehicleType.Location = new System.Drawing.Point(10, 66);
            this.lblVehicleType.Name = "lblVehicleType";
            this.lblVehicleType.Size = new System.Drawing.Size(69, 13);
            this.lblVehicleType.TabIndex = 2;
            this.lblVehicleType.Text = "Vehicle Type";
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.FormattingEnabled = true;
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Car",
            "Motorcycle",
            "Van"});
            this.cmbVehicleType.Location = new System.Drawing.Point(10, 84);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(140, 21);
            this.cmbVehicleType.TabIndex = 3;
            this.cmbVehicleType.SelectedIndexChanged += new System.EventHandler(this.cmbVehicleType_SelectedIndexChanged);
            // 
            // lblHoursParked
            // 
            this.lblHoursParked.AutoSize = true;
            this.lblHoursParked.Location = new System.Drawing.Point(10, 112);
            this.lblHoursParked.Name = "lblHoursParked";
            this.lblHoursParked.Size = new System.Drawing.Size(72, 13);
            this.lblHoursParked.TabIndex = 4;
            this.lblHoursParked.Text = "Hours Parked";
            // 
            // txtHoursParked
            // 
            this.txtHoursParked.Location = new System.Drawing.Point(10, 130);
            this.txtHoursParked.Name = "txtHoursParked";
            this.txtHoursParked.Size = new System.Drawing.Size(140, 20);
            this.txtHoursParked.TabIndex = 5;
            // 
            // lblAssignedSlot
            // 
            this.lblAssignedSlot.AutoSize = true;
            this.lblAssignedSlot.Location = new System.Drawing.Point(10, 158);
            this.lblAssignedSlot.Name = "lblAssignedSlot";
            this.lblAssignedSlot.Size = new System.Drawing.Size(71, 13);
            this.lblAssignedSlot.TabIndex = 6;
            this.lblAssignedSlot.Text = "Assigned Slot";
            // 
            // txtAssignedSlot
            // 
            this.txtAssignedSlot.Location = new System.Drawing.Point(10, 176);
            this.txtAssignedSlot.Name = "txtAssignedSlot";
            this.txtAssignedSlot.Size = new System.Drawing.Size(140, 20);
            this.txtAssignedSlot.TabIndex = 7;
            // 
            // grpActions
            // 
            this.grpActions.Controls.Add(this.btnRegister);
            this.grpActions.Controls.Add(this.btnUpdateStatus);
            this.grpActions.Location = new System.Drawing.Point(7, 309);
            this.grpActions.Name = "grpActions";
            this.grpActions.Size = new System.Drawing.Size(165, 192);
            this.grpActions.TabIndex = 1;
            this.grpActions.TabStop = false;
            this.grpActions.Text = "Actions";
            // 
            // btnRegister
            // 
            this.btnRegister.Location = new System.Drawing.Point(13, 52);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(140, 30);
            this.btnRegister.TabIndex = 0;
            this.btnRegister.Text = "Register Vehicle";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Location = new System.Drawing.Point(13, 105);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(140, 30);
            this.btnUpdateStatus.TabIndex = 1;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click);
            // 
            // grpParkingStatus
            // 
            this.grpParkingStatus.Location = new System.Drawing.Point(178, 77);
            this.grpParkingStatus.Name = "grpParkingStatus";
            this.grpParkingStatus.Size = new System.Drawing.Size(330, 424);
            this.grpParkingStatus.TabIndex = 2;
            this.grpParkingStatus.TabStop = false;
            this.grpParkingStatus.Text = "Parking Status";
            // 
            // grpCurrentTransaction
            // 
            this.grpCurrentTransaction.Controls.Add(this.lblCapPlate);
            this.grpCurrentTransaction.Controls.Add(this.lblTransPlate);
            this.grpCurrentTransaction.Controls.Add(this.lblCapVehicleInfo);
            this.grpCurrentTransaction.Controls.Add(this.lblVehicleInfo);
            this.grpCurrentTransaction.Controls.Add(this.lblCapDuration);
            this.grpCurrentTransaction.Controls.Add(this.lblDuration);
            this.grpCurrentTransaction.Controls.Add(this.lblCapSlot);
            this.grpCurrentTransaction.Controls.Add(this.lblSlot);
            this.grpCurrentTransaction.Controls.Add(this.lblCapOvertimeFee);
            this.grpCurrentTransaction.Controls.Add(this.lblOvertimeFee);
            this.grpCurrentTransaction.Location = new System.Drawing.Point(526, 110);
            this.grpCurrentTransaction.Name = "grpCurrentTransaction";
            this.grpCurrentTransaction.Size = new System.Drawing.Size(200, 195);
            this.grpCurrentTransaction.TabIndex = 3;
            this.grpCurrentTransaction.TabStop = false;
            this.grpCurrentTransaction.Text = "Current Transaction";
            // 
            // lblCapPlate
            // 
            this.lblCapPlate.AutoSize = true;
            this.lblCapPlate.Location = new System.Drawing.Point(10, 25);
            this.lblCapPlate.Name = "lblCapPlate";
            this.lblCapPlate.Size = new System.Drawing.Size(71, 13);
            this.lblCapPlate.TabIndex = 0;
            this.lblCapPlate.Text = "Plate Number";
            // 
            // lblTransPlate
            // 
            this.lblTransPlate.AutoSize = true;
            this.lblTransPlate.Location = new System.Drawing.Point(105, 25);
            this.lblTransPlate.Name = "lblTransPlate";
            this.lblTransPlate.Size = new System.Drawing.Size(0, 13);
            this.lblTransPlate.TabIndex = 1;
            // 
            // lblCapVehicleInfo
            // 
            this.lblCapVehicleInfo.AutoSize = true;
            this.lblCapVehicleInfo.Location = new System.Drawing.Point(10, 52);
            this.lblCapVehicleInfo.Name = "lblCapVehicleInfo";
            this.lblCapVehicleInfo.Size = new System.Drawing.Size(63, 13);
            this.lblCapVehicleInfo.TabIndex = 2;
            this.lblCapVehicleInfo.Text = "Vehicle Info";
            // 
            // lblVehicleInfo
            // 
            this.lblVehicleInfo.AutoSize = true;
            this.lblVehicleInfo.Location = new System.Drawing.Point(105, 52);
            this.lblVehicleInfo.Name = "lblVehicleInfo";
            this.lblVehicleInfo.Size = new System.Drawing.Size(0, 13);
            this.lblVehicleInfo.TabIndex = 3;
            // 
            // lblCapDuration
            // 
            this.lblCapDuration.AutoSize = true;
            this.lblCapDuration.Location = new System.Drawing.Point(10, 79);
            this.lblCapDuration.Name = "lblCapDuration";
            this.lblCapDuration.Size = new System.Drawing.Size(47, 13);
            this.lblCapDuration.TabIndex = 4;
            this.lblCapDuration.Text = "Duration";
            // 
            // lblDuration
            // 
            this.lblDuration.AutoSize = true;
            this.lblDuration.Location = new System.Drawing.Point(105, 79);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(0, 13);
            this.lblDuration.TabIndex = 5;
            // 
            // lblCapSlot
            // 
            this.lblCapSlot.AutoSize = true;
            this.lblCapSlot.Location = new System.Drawing.Point(10, 106);
            this.lblCapSlot.Name = "lblCapSlot";
            this.lblCapSlot.Size = new System.Drawing.Size(25, 13);
            this.lblCapSlot.TabIndex = 6;
            this.lblCapSlot.Text = "Slot";
            // 
            // lblSlot
            // 
            this.lblSlot.AutoSize = true;
            this.lblSlot.Location = new System.Drawing.Point(105, 106);
            this.lblSlot.Name = "lblSlot";
            this.lblSlot.Size = new System.Drawing.Size(0, 13);
            this.lblSlot.TabIndex = 7;
            // 
            // lblCapOvertimeFee
            // 
            this.lblCapOvertimeFee.AutoSize = true;
            this.lblCapOvertimeFee.Location = new System.Drawing.Point(10, 133);
            this.lblCapOvertimeFee.Name = "lblCapOvertimeFee";
            this.lblCapOvertimeFee.Size = new System.Drawing.Size(70, 13);
            this.lblCapOvertimeFee.TabIndex = 8;
            this.lblCapOvertimeFee.Text = "Overtime Fee";
            // 
            // lblOvertimeFee
            // 
            this.lblOvertimeFee.AutoSize = true;
            this.lblOvertimeFee.Location = new System.Drawing.Point(105, 133);
            this.lblOvertimeFee.Name = "lblOvertimeFee";
            this.lblOvertimeFee.Size = new System.Drawing.Size(0, 13);
            this.lblOvertimeFee.TabIndex = 9;
            // 
            // grpFeeCalculation
            // 
            this.grpFeeCalculation.Controls.Add(this.lblCapStandardFee);
            this.grpFeeCalculation.Controls.Add(this.lblStandardFee);
            this.grpFeeCalculation.Controls.Add(this.lblCapServiceCharge);
            this.grpFeeCalculation.Controls.Add(this.lblServiceCharge);
            this.grpFeeCalculation.Controls.Add(this.lblCapTotal);
            this.grpFeeCalculation.Controls.Add(this.lblTotal);
            this.grpFeeCalculation.Location = new System.Drawing.Point(526, 346);
            this.grpFeeCalculation.Name = "grpFeeCalculation";
            this.grpFeeCalculation.Size = new System.Drawing.Size(200, 110);
            this.grpFeeCalculation.TabIndex = 4;
            this.grpFeeCalculation.TabStop = false;
            this.grpFeeCalculation.Text = "Fee Calculation";
            // 
            // lblCapStandardFee
            // 
            this.lblCapStandardFee.AutoSize = true;
            this.lblCapStandardFee.Location = new System.Drawing.Point(10, 25);
            this.lblCapStandardFee.Name = "lblCapStandardFee";
            this.lblCapStandardFee.Size = new System.Drawing.Size(71, 13);
            this.lblCapStandardFee.TabIndex = 0;
            this.lblCapStandardFee.Text = "Standard Fee";
            // 
            // lblStandardFee
            // 
            this.lblStandardFee.AutoSize = true;
            this.lblStandardFee.Location = new System.Drawing.Point(110, 25);
            this.lblStandardFee.Name = "lblStandardFee";
            this.lblStandardFee.Size = new System.Drawing.Size(0, 13);
            this.lblStandardFee.TabIndex = 1;
            // 
            // lblCapServiceCharge
            // 
            this.lblCapServiceCharge.AutoSize = true;
            this.lblCapServiceCharge.Location = new System.Drawing.Point(10, 52);
            this.lblCapServiceCharge.Name = "lblCapServiceCharge";
            this.lblCapServiceCharge.Size = new System.Drawing.Size(80, 13);
            this.lblCapServiceCharge.TabIndex = 2;
            this.lblCapServiceCharge.Text = "Service Charge";
            // 
            // lblServiceCharge
            // 
            this.lblServiceCharge.AutoSize = true;
            this.lblServiceCharge.Location = new System.Drawing.Point(110, 52);
            this.lblServiceCharge.Name = "lblServiceCharge";
            this.lblServiceCharge.Size = new System.Drawing.Size(0, 13);
            this.lblServiceCharge.TabIndex = 3;
            // 
            // lblCapTotal
            // 
            this.lblCapTotal.AutoSize = true;
            this.lblCapTotal.Location = new System.Drawing.Point(10, 79);
            this.lblCapTotal.Name = "lblCapTotal";
            this.lblCapTotal.Size = new System.Drawing.Size(31, 13);
            this.lblCapTotal.TabIndex = 4;
            this.lblCapTotal.Text = "Total";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(110, 79);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(0, 13);
            this.lblTotal.TabIndex = 5;
            // 
            // grpPayments
            // 
            this.grpPayments.Controls.Add(this.lblCapDiscount);
            this.grpPayments.Controls.Add(this.cmbDiscount);
            this.grpPayments.Controls.Add(this.lblCapPayAmount);
            this.grpPayments.Controls.Add(this.txtPayAmount);
            this.grpPayments.Controls.Add(this.lblCapChange);
            this.grpPayments.Controls.Add(this.lblChange);
            this.grpPayments.Controls.Add(this.txtReceipt);
            this.grpPayments.Controls.Add(this.btnProcessPayment);
            this.grpPayments.Controls.Add(this.btnGenerateReceipt);
            this.grpPayments.Controls.Add(this.btnClearForm);
            this.grpPayments.Location = new System.Drawing.Point(732, 55);
            this.grpPayments.Name = "grpPayments";
            this.grpPayments.Size = new System.Drawing.Size(230, 459);
            this.grpPayments.TabIndex = 5;
            this.grpPayments.TabStop = false;
            this.grpPayments.Text = "Payments and Receipts";
            // 
            // lblCapDiscount
            // 
            this.lblCapDiscount.AutoSize = true;
            this.lblCapDiscount.Location = new System.Drawing.Point(10, 30);
            this.lblCapDiscount.Name = "lblCapDiscount";
            this.lblCapDiscount.Size = new System.Drawing.Size(49, 13);
            this.lblCapDiscount.TabIndex = 0;
            this.lblCapDiscount.Text = "Discount";
            // 
            // cmbDiscount
            // 
            this.cmbDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscount.FormattingEnabled = true;
            this.cmbDiscount.Items.AddRange(new object[] {
            "None",
            "Employee",
            "Senior Citizen"});
            this.cmbDiscount.Location = new System.Drawing.Point(80, 27);
            this.cmbDiscount.Name = "cmbDiscount";
            this.cmbDiscount.Size = new System.Drawing.Size(140, 21);
            this.cmbDiscount.TabIndex = 1;
            this.cmbDiscount.SelectedIndexChanged += new System.EventHandler(this.cmbDiscount_SelectedIndexChanged);
            // 
            // lblCapPayAmount
            // 
            this.lblCapPayAmount.AutoSize = true;
            this.lblCapPayAmount.Location = new System.Drawing.Point(10, 58);
            this.lblCapPayAmount.Name = "lblCapPayAmount";
            this.lblCapPayAmount.Size = new System.Drawing.Size(64, 13);
            this.lblCapPayAmount.TabIndex = 2;
            this.lblCapPayAmount.Text = "Pay Amount";
            // 
            // txtPayAmount
            // 
            this.txtPayAmount.Location = new System.Drawing.Point(80, 55);
            this.txtPayAmount.Name = "txtPayAmount";
            this.txtPayAmount.Size = new System.Drawing.Size(140, 20);
            this.txtPayAmount.TabIndex = 3;
            // 
            // lblCapChange
            // 
            this.lblCapChange.AutoSize = true;
            this.lblCapChange.Location = new System.Drawing.Point(10, 84);
            this.lblCapChange.Name = "lblCapChange";
            this.lblCapChange.Size = new System.Drawing.Size(44, 13);
            this.lblCapChange.TabIndex = 4;
            this.lblCapChange.Text = "Change";
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Location = new System.Drawing.Point(100, 84);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(13, 13);
            this.lblChange.TabIndex = 5;
            this.lblChange.Text = "0";
            // 
            // txtReceipt
            // 
            this.txtReceipt.Font = new System.Drawing.Font("Courier New", 7.5F);
            this.txtReceipt.Location = new System.Drawing.Point(10, 110);
            this.txtReceipt.Name = "txtReceipt";
            this.txtReceipt.ReadOnly = true;
            this.txtReceipt.Size = new System.Drawing.Size(210, 210);
            this.txtReceipt.TabIndex = 6;
            this.txtReceipt.Text = "";
            // 
            // btnProcessPayment
            // 
            this.btnProcessPayment.BackColor = System.Drawing.Color.Lime;
            this.btnProcessPayment.Cursor = System.Windows.Forms.Cursors.Arrow;
            this.btnProcessPayment.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F, System.Drawing.FontStyle.Bold);
            this.btnProcessPayment.ForeColor = System.Drawing.Color.Black;
            this.btnProcessPayment.Location = new System.Drawing.Point(10, 341);
            this.btnProcessPayment.Name = "btnProcessPayment";
            this.btnProcessPayment.Size = new System.Drawing.Size(210, 28);
            this.btnProcessPayment.TabIndex = 7;
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.UseVisualStyleBackColor = false;
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);
            // 
            // btnGenerateReceipt
            // 
            this.btnGenerateReceipt.Location = new System.Drawing.Point(10, 387);
            this.btnGenerateReceipt.Name = "btnGenerateReceipt";
            this.btnGenerateReceipt.Size = new System.Drawing.Size(210, 28);
            this.btnGenerateReceipt.TabIndex = 8;
            this.btnGenerateReceipt.Text = "Generate Receipt?";
            this.btnGenerateReceipt.UseVisualStyleBackColor = true;
            this.btnGenerateReceipt.Click += new System.EventHandler(this.btnGenerateReceipt_Click);
            // 
            // btnClearForm
            // 
            this.btnClearForm.Location = new System.Drawing.Point(10, 415);
            this.btnClearForm.Name = "btnClearForm";
            this.btnClearForm.Size = new System.Drawing.Size(210, 22);
            this.btnClearForm.TabIndex = 9;
            this.btnClearForm.Text = "Clear Form";
            this.btnClearForm.UseVisualStyleBackColor = true;
            this.btnClearForm.Click += new System.EventHandler(this.btnClearForm_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(975, 541);
            this.Controls.Add(this.grpVehicleRegistration);
            this.Controls.Add(this.grpActions);
            this.Controls.Add(this.grpCurrentTransaction);
            this.Controls.Add(this.grpFeeCalculation);
            this.Controls.Add(this.grpPayments);
            this.Controls.Add(this.grpParkingStatus);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart Parking Management System";
            this.grpVehicleRegistration.ResumeLayout(false);
            this.grpVehicleRegistration.PerformLayout();
            this.grpActions.ResumeLayout(false);
            this.grpCurrentTransaction.ResumeLayout(false);
            this.grpCurrentTransaction.PerformLayout();
            this.grpFeeCalculation.ResumeLayout(false);
            this.grpFeeCalculation.PerformLayout();
            this.grpPayments.ResumeLayout(false);
            this.grpPayments.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.GroupBox grpVehicleRegistration;
        private System.Windows.Forms.Label    lblPlateNumber;
        private System.Windows.Forms.TextBox  txtPlateNumber;
        private System.Windows.Forms.Label    lblVehicleType;
        private System.Windows.Forms.ComboBox cmbVehicleType;
        private System.Windows.Forms.Label    lblHoursParked;
        private System.Windows.Forms.TextBox  txtHoursParked;
        private System.Windows.Forms.Label    lblAssignedSlot;
        private System.Windows.Forms.TextBox  txtAssignedSlot;
        private System.Windows.Forms.GroupBox grpActions;
        private System.Windows.Forms.Button   btnRegister;
        private System.Windows.Forms.Button   btnUpdateStatus;
        private System.Windows.Forms.GroupBox grpParkingStatus;
        private System.Windows.Forms.GroupBox grpCurrentTransaction;
        private System.Windows.Forms.Label    lblCapPlate;
        private System.Windows.Forms.Label    lblTransPlate;
        private System.Windows.Forms.Label    lblCapVehicleInfo;
        private System.Windows.Forms.Label    lblVehicleInfo;
        private System.Windows.Forms.Label    lblCapDuration;
        private System.Windows.Forms.Label    lblDuration;
        private System.Windows.Forms.Label    lblCapSlot;
        private System.Windows.Forms.Label    lblSlot;
        private System.Windows.Forms.Label    lblCapOvertimeFee;
        private System.Windows.Forms.Label    lblOvertimeFee;
        private System.Windows.Forms.GroupBox grpFeeCalculation;
        private System.Windows.Forms.Label    lblCapStandardFee;
        private System.Windows.Forms.Label    lblStandardFee;
        private System.Windows.Forms.Label    lblCapServiceCharge;
        private System.Windows.Forms.Label    lblServiceCharge;
        private System.Windows.Forms.Label    lblCapTotal;
        private System.Windows.Forms.Label    lblTotal;
        private System.Windows.Forms.GroupBox   grpPayments;
        private System.Windows.Forms.Label      lblCapDiscount;
        private System.Windows.Forms.ComboBox   cmbDiscount;
        private System.Windows.Forms.Label      lblCapPayAmount;
        private System.Windows.Forms.TextBox    txtPayAmount;
        private System.Windows.Forms.Label      lblCapChange;
        private System.Windows.Forms.Label      lblChange;
        private System.Windows.Forms.RichTextBox txtReceipt;
        private System.Windows.Forms.Button     btnProcessPayment;
        private System.Windows.Forms.Button     btnGenerateReceipt;
        private System.Windows.Forms.Button     btnClearForm;
    }
}
