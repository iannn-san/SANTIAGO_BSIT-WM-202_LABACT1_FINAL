using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
namespace SmartParkingSystem
{
    public partial class Form1 : Form
    {
        private Dictionary<string, string> parkingSlots = new Dictionary<string, string>();
        private Dictionary<string, Button> slotButtons = new Dictionary<string, Button>();
        private string currentPlate = "";
        private string currentVehicleType = "";
        private int currentHours = 0;
        private string currentSlot = "";
        private decimal currentTotal = 0;

        public Form1()
        {
            InitializeComponent();
            InitializeParkingData();
            InitializeParkingGrid();
        }
        private void InitializeParkingData()
        {
            string[] rows = { "A", "B", "C", "D", "E", "F", "G" };
            for (int col = 1; col <= 5; col++)
                foreach (string row in rows)
                    parkingSlots[row + col] = "Available";
        }
        private void InitializeParkingGrid()
        {
            string[] rows = { "A", "B", "C", "D", "E", "F", "G" };
            int startX = 20;
            int startY = 30;
            int btnWidth = 50;
            int btnHeight = 42;
            int hGap = 10;
            int vGap = 8;
            for (int r = 0; r < rows.Length; r++)
            {
                for (int c = 1; c <= 5; c++)
                {
                    string slotName = rows[r] + c;
                    Button btn = new Button();
                    btn.Text = slotName;
                    btn.Name = "btn" + slotName;
                    btn.Size = new Size(btnWidth, btnHeight);
                    btn.Location = new Point(startX + (c - 1) * (btnWidth + hGap),
                                            startY + r * (btnHeight + vGap));
                    btn.BackColor = Color.Lime;
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderColor = Color.DarkGreen;
                    btn.Font = new Font("Microsoft Sans Serif", 8f, FontStyle.Bold);
                    btn.Tag = slotName;
                    btn.Click += SlotButton_Click;
                    grpParkingStatus.Controls.Add(btn);
                    slotButtons[slotName] = btn;
                }
            }
        }
        private void SlotButton_Click(object sender, EventArgs e)
        {
            Button btn = (Button)sender;
            string slot = btn.Tag.ToString();
            if (parkingSlots.ContainsKey(slot) && parkingSlots[slot] == "Available")
                txtAssignedSlot.Text = slot;
            else
                MessageBox.Show("Slot " + slot + " is occupied by: " + parkingSlots[slot], "Slot Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private decimal GetRate(string vehicleType)
        {
            switch (vehicleType)
            {
                case "Car":        return 50m;
                case "Motorcycle": return 30m;
                case "Van":        return 70m;
                default:           return 0m;
            }
        }
        private decimal ComputeStandardFee(string vehicleType, int hours)
        {
            return GetRate(vehicleType) * hours;
        }
        private decimal ComputeOvertimeFee(string vehicleType, int hours)
        {
            if (hours <= 8) return 0m;
            return GetRate(vehicleType);
        }
        private decimal GetDiscountRate()
        {
            switch (cmbDiscount.Text)
            {
                case "Employee":       return 0.10m;
                case "Senior Citizen": return 0.20m;
                default:               return 0m;
            }
        }
        private void UpdatePayAmount()
        {
            if (currentTotal > 0)
            {
                decimal amountDue = currentTotal - (currentTotal * GetDiscountRate());
                txtPayAmount.Text = amountDue.ToString("0");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string plate       = txtPlateNumber.Text.Trim().ToUpper();
            string vehicleType = cmbVehicleType.Text;
            string hoursText   = txtHoursParked.Text.Trim();
            string slot        = txtAssignedSlot.Text.Trim().ToUpper();

            if (string.IsNullOrEmpty(plate))
            {
                MessageBox.Show("Please enter a plate number.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(vehicleType))
            {
                MessageBox.Show("Please select a vehicle type.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!int.TryParse(hoursText, out int hours) || hours <= 0)
            {
                MessageBox.Show("Please enter a valid number of hours parked.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrEmpty(slot))
            {
                MessageBox.Show("Please enter or select a parking slot.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!slotButtons.ContainsKey(slot))
            {
                MessageBox.Show("Invalid slot. Valid slots are A1 to G5.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (parkingSlots[slot] != "Available")
            {
                MessageBox.Show("Slot " + slot + " is already occupied.", "Slot Occupied",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            currentPlate       = plate;
            currentVehicleType = vehicleType;
            currentHours       = hours;
            currentSlot        = slot;

            parkingSlots[slot] = plate;
            slotButtons[slot].Text      = plate.Length > 5 ? plate.Substring(0, 5) : plate;
            slotButtons[slot].BackColor = Color.Red;
            slotButtons[slot].ForeColor = Color.White;

            decimal standardFee   = ComputeStandardFee(vehicleType, hours);
            decimal serviceCharge = 20m;
            decimal overtimeFee   = ComputeOvertimeFee(vehicleType, hours);
            currentTotal          = standardFee + serviceCharge + overtimeFee;

            lblTransPlate.Text   = plate;
            lblVehicleInfo.Text  = vehicleType;
            lblDuration.Text     = hours + " hrs";
            lblSlot.Text         = slot;
            lblOvertimeFee.Text  = "P" + overtimeFee.ToString("0");

            lblStandardFee.Text  = "P" + standardFee.ToString("0");
            lblServiceCharge.Text = "P" + serviceCharge.ToString("0");
            lblTotal.Text        = "P" + currentTotal.ToString("0");

            UpdatePayAmount();
        }

        private void btnUpdateStatus_Click(object sender, EventArgs e)
        {
            string slot = txtAssignedSlot.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(slot) || !slotButtons.ContainsKey(slot))
            {
                MessageBox.Show("Please enter or select a valid parking slot.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (parkingSlots[slot] != "Available")
            {
                parkingSlots[slot]          = "Available";
                slotButtons[slot].Text      = slot;
                slotButtons[slot].BackColor = Color.Lime;
                slotButtons[slot].ForeColor = Color.Black;
                if (currentSlot == slot) currentSlot = "";
            }
            else
            {
                MessageBox.Show("Slot " + slot + " is already available.", "Info",
                                MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void cmbDiscount_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePayAmount();
        }

        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            if (currentTotal == 0)
            {
                MessageBox.Show("Please register a vehicle first.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(txtPayAmount.Text.Trim(), out decimal payAmount) || payAmount <= 0)
            {
                MessageBox.Show("Please enter a valid pay amount.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            decimal amountDue = currentTotal - (currentTotal * GetDiscountRate());
            if (payAmount < amountDue)
            {
                MessageBox.Show("Insufficient payment. Amount due: P" + amountDue.ToString("0"), "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            lblChange.Text = (payAmount - amountDue).ToString("0");
        }

        private void btnGenerateReceipt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPlate))
            {
                MessageBox.Show("No transaction to generate receipt for.", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            decimal overtimeFee   = ComputeOvertimeFee(currentVehicleType, currentHours);
            decimal standardFee   = ComputeStandardFee(currentVehicleType, currentHours);
            decimal amountDue     = currentTotal - (currentTotal * GetDiscountRate());
            decimal.TryParse(lblChange.Text, out decimal change);

            string r = "";
            r += "      PARKING RECEIPT       \r\n";
            r += "Plate No. : " + currentPlate + "\r\n";
            r += "Vehicle   : " + currentVehicleType + "\r\n";
            r += "Duration  : " + currentHours + " hrs\r\n";
            r += "Slot      : " + currentSlot + "\r\n";
            r += "----------------------------\r\n";
            r += "Standard  : P" + standardFee.ToString("0") + "\r\n";
            r += "Service   : P20\r\n";
            if (overtimeFee > 0)
                r += "Overtime  : P" + overtimeFee.ToString("0") + "\r\n";
            r += "----------------------------\r\n";
            r += "Total     : P" + currentTotal.ToString("0") + "\r\n";
            r += "Discount  : " + cmbDiscount.Text + "\r\n";
            r += "Amount Due: P" + amountDue.ToString("0") + "\r\n";
            r += "Change    : P" + change.ToString("0") + "\r\n";
            r += "       Thank you!           \r\n";
            txtReceipt.Text = r;
        }

        private void btnClearForm_Click(object sender, EventArgs e)
        {
            txtPlateNumber.Clear();
            cmbVehicleType.SelectedIndex = -1;
            txtHoursParked.Clear();
            txtAssignedSlot.Clear();

            lblTransPlate.Text    = "";
            lblVehicleInfo.Text   = "";
            lblDuration.Text      = "";
            lblSlot.Text          = "";
            lblOvertimeFee.Text   = "";
            lblStandardFee.Text   = "";
            lblServiceCharge.Text = "";
            lblTotal.Text         = "";

            txtPayAmount.Clear();
            lblChange.Text = "0";
            txtReceipt.Clear();

            currentPlate       = "";
            currentVehicleType = "";
            currentHours       = 0;
            currentSlot        = "";
            currentTotal       = 0;
        }
        private void cmbVehicleType_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
