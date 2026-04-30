namespace LUSTRE_IT201WM_LABACT1_FINAL
{
    partial class Form1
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
            this.groupBoxRegistration = new System.Windows.Forms.GroupBox();
            this.cmbVehicleType = new System.Windows.Forms.ComboBox();
            this.txtSlot = new System.Windows.Forms.TextBox();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxActions = new System.Windows.Forms.GroupBox();
            this.btnUpdateStatus = new System.Windows.Forms.Button();
            this.btnRegisterVehicle = new System.Windows.Forms.Button();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.G5 = new System.Windows.Forms.Button();
            this.G4 = new System.Windows.Forms.Button();
            this.G3 = new System.Windows.Forms.Button();
            this.G2 = new System.Windows.Forms.Button();
            this.G1 = new System.Windows.Forms.Button();
            this.F5 = new System.Windows.Forms.Button();
            this.F4 = new System.Windows.Forms.Button();
            this.F3 = new System.Windows.Forms.Button();
            this.F2 = new System.Windows.Forms.Button();
            this.F1 = new System.Windows.Forms.Button();
            this.E5 = new System.Windows.Forms.Button();
            this.E4 = new System.Windows.Forms.Button();
            this.E3 = new System.Windows.Forms.Button();
            this.E2 = new System.Windows.Forms.Button();
            this.E1 = new System.Windows.Forms.Button();
            this.D5 = new System.Windows.Forms.Button();
            this.D4 = new System.Windows.Forms.Button();
            this.D3 = new System.Windows.Forms.Button();
            this.D2 = new System.Windows.Forms.Button();
            this.D1 = new System.Windows.Forms.Button();
            this.C5 = new System.Windows.Forms.Button();
            this.C4 = new System.Windows.Forms.Button();
            this.C3 = new System.Windows.Forms.Button();
            this.C2 = new System.Windows.Forms.Button();
            this.C1 = new System.Windows.Forms.Button();
            this.B5 = new System.Windows.Forms.Button();
            this.B4 = new System.Windows.Forms.Button();
            this.B3 = new System.Windows.Forms.Button();
            this.B2 = new System.Windows.Forms.Button();
            this.B1 = new System.Windows.Forms.Button();
            this.A5 = new System.Windows.Forms.Button();
            this.A4 = new System.Windows.Forms.Button();
            this.A3 = new System.Windows.Forms.Button();
            this.A2 = new System.Windows.Forms.Button();
            this.A1 = new System.Windows.Forms.Button();
            this.group = new System.Windows.Forms.GroupBox();
            this.lblDisplayFee = new System.Windows.Forms.Label();
            this.lblDisplaySlot = new System.Windows.Forms.Label();
            this.lblDisplayHours = new System.Windows.Forms.Label();
            this.lblDisplayInfo = new System.Windows.Forms.Label();
            this.lblDisplayPlate = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblDisplayServiceCharge = new System.Windows.Forms.Label();
            this.lblDisplayStandardFee = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.groupBox6 = new System.Windows.Forms.GroupBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.lblChange = new System.Windows.Forms.Label();
            this.txtPayAmount = new System.Windows.Forms.TextBox();
            this.cmbDiscount = new System.Windows.Forms.ComboBox();
            this.btnClearForm = new System.Windows.Forms.Button();
            this.btnGenerateReceipt = new System.Windows.Forms.Button();
            this.btnProcessPayment = new System.Windows.Forms.Button();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.groupBoxRegistration.SuspendLayout();
            this.groupBoxActions.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.group.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox6.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxRegistration
            // 
            this.groupBoxRegistration.Controls.Add(this.cmbVehicleType);
            this.groupBoxRegistration.Controls.Add(this.txtSlot);
            this.groupBoxRegistration.Controls.Add(this.txtHours);
            this.groupBoxRegistration.Controls.Add(this.txtPlate);
            this.groupBoxRegistration.Controls.Add(this.label4);
            this.groupBoxRegistration.Controls.Add(this.label3);
            this.groupBoxRegistration.Controls.Add(this.label2);
            this.groupBoxRegistration.Controls.Add(this.label1);
            this.groupBoxRegistration.Location = new System.Drawing.Point(12, 45);
            this.groupBoxRegistration.Name = "groupBoxRegistration";
            this.groupBoxRegistration.Size = new System.Drawing.Size(146, 222);
            this.groupBoxRegistration.TabIndex = 0;
            this.groupBoxRegistration.TabStop = false;
            this.groupBoxRegistration.Text = "Vehicle Registration";
            this.groupBoxRegistration.Enter += new System.EventHandler(this.groupBox1_Enter);
            // 
            // cmbVehicleType
            // 
            this.cmbVehicleType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicleType.FormattingEnabled = true;
            this.cmbVehicleType.Items.AddRange(new object[] {
            "Motorcycle",
            "Car",
            "Van"});
            this.cmbVehicleType.Location = new System.Drawing.Point(9, 91);
            this.cmbVehicleType.Name = "cmbVehicleType";
            this.cmbVehicleType.Size = new System.Drawing.Size(118, 21);
            this.cmbVehicleType.TabIndex = 10;
            // 
            // txtSlot
            // 
            this.txtSlot.Location = new System.Drawing.Point(9, 185);
            this.txtSlot.Name = "txtSlot";
            this.txtSlot.Size = new System.Drawing.Size(118, 20);
            this.txtSlot.TabIndex = 7;
            // 
            // txtHours
            // 
            this.txtHours.Location = new System.Drawing.Point(9, 137);
            this.txtHours.Name = "txtHours";
            this.txtHours.Size = new System.Drawing.Size(118, 20);
            this.txtHours.TabIndex = 6;
            // 
            // txtPlate
            // 
            this.txtPlate.Location = new System.Drawing.Point(9, 46);
            this.txtPlate.Name = "txtPlate";
            this.txtPlate.Size = new System.Drawing.Size(118, 20);
            this.txtPlate.TabIndex = 4;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(9, 168);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(71, 13);
            this.label4.TabIndex = 3;
            this.label4.Text = "Assigned Slot";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(9, 120);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Hours Parked";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(9, 75);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "Vehicle Type";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(9, 29);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(71, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Plate Number";
            // 
            // groupBoxActions
            // 
            this.groupBoxActions.Controls.Add(this.btnUpdateStatus);
            this.groupBoxActions.Controls.Add(this.btnRegisterVehicle);
            this.groupBoxActions.Location = new System.Drawing.Point(12, 273);
            this.groupBoxActions.Name = "groupBoxActions";
            this.groupBoxActions.Size = new System.Drawing.Size(146, 146);
            this.groupBoxActions.TabIndex = 8;
            this.groupBoxActions.TabStop = false;
            this.groupBoxActions.Text = "Actions";
            this.groupBoxActions.Enter += new System.EventHandler(this.groupBox2_Enter);
            // 
            // btnUpdateStatus
            // 
            this.btnUpdateStatus.Location = new System.Drawing.Point(12, 89);
            this.btnUpdateStatus.Name = "btnUpdateStatus";
            this.btnUpdateStatus.Size = new System.Drawing.Size(121, 23);
            this.btnUpdateStatus.TabIndex = 1;
            this.btnUpdateStatus.Text = "Update Status";
            this.btnUpdateStatus.UseVisualStyleBackColor = true;
            this.btnUpdateStatus.Click += new System.EventHandler(this.btnUpdateStatus_Click_1);
            // 
            // btnRegisterVehicle
            // 
            this.btnRegisterVehicle.Location = new System.Drawing.Point(12, 41);
            this.btnRegisterVehicle.Name = "btnRegisterVehicle";
            this.btnRegisterVehicle.Size = new System.Drawing.Size(121, 23);
            this.btnRegisterVehicle.TabIndex = 0;
            this.btnRegisterVehicle.Text = "Register Vehicle";
            this.btnRegisterVehicle.UseVisualStyleBackColor = true;
            this.btnRegisterVehicle.Click += new System.EventHandler(this.button1_Click);
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.G5);
            this.groupBox3.Controls.Add(this.G4);
            this.groupBox3.Controls.Add(this.G3);
            this.groupBox3.Controls.Add(this.G2);
            this.groupBox3.Controls.Add(this.G1);
            this.groupBox3.Controls.Add(this.F5);
            this.groupBox3.Controls.Add(this.F4);
            this.groupBox3.Controls.Add(this.F3);
            this.groupBox3.Controls.Add(this.F2);
            this.groupBox3.Controls.Add(this.F1);
            this.groupBox3.Controls.Add(this.E5);
            this.groupBox3.Controls.Add(this.E4);
            this.groupBox3.Controls.Add(this.E3);
            this.groupBox3.Controls.Add(this.E2);
            this.groupBox3.Controls.Add(this.E1);
            this.groupBox3.Controls.Add(this.D5);
            this.groupBox3.Controls.Add(this.D4);
            this.groupBox3.Controls.Add(this.D3);
            this.groupBox3.Controls.Add(this.D2);
            this.groupBox3.Controls.Add(this.D1);
            this.groupBox3.Controls.Add(this.C5);
            this.groupBox3.Controls.Add(this.C4);
            this.groupBox3.Controls.Add(this.C3);
            this.groupBox3.Controls.Add(this.C2);
            this.groupBox3.Controls.Add(this.C1);
            this.groupBox3.Controls.Add(this.B5);
            this.groupBox3.Controls.Add(this.B4);
            this.groupBox3.Controls.Add(this.B3);
            this.groupBox3.Controls.Add(this.B2);
            this.groupBox3.Controls.Add(this.B1);
            this.groupBox3.Controls.Add(this.A5);
            this.groupBox3.Controls.Add(this.A4);
            this.groupBox3.Controls.Add(this.A3);
            this.groupBox3.Controls.Add(this.A2);
            this.groupBox3.Controls.Add(this.A1);
            this.groupBox3.Location = new System.Drawing.Point(164, 46);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(384, 373);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Parking Status";
            // 
            // G5
            // 
            this.G5.BackColor = System.Drawing.Color.Lime;
            this.G5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.G5.Location = new System.Drawing.Point(313, 317);
            this.G5.Name = "G5";
            this.G5.Size = new System.Drawing.Size(51, 37);
            this.G5.TabIndex = 34;
            this.G5.Text = "G5";
            this.G5.UseVisualStyleBackColor = false;
            this.G5.Click += new System.EventHandler(this.G5_Click);
            // 
            // G4
            // 
            this.G4.BackColor = System.Drawing.Color.Lime;
            this.G4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.G4.Location = new System.Drawing.Point(239, 317);
            this.G4.Name = "G4";
            this.G4.Size = new System.Drawing.Size(51, 37);
            this.G4.TabIndex = 33;
            this.G4.Text = "G4";
            this.G4.UseVisualStyleBackColor = false;
            this.G4.Click += new System.EventHandler(this.G4_Click);
            // 
            // G3
            // 
            this.G3.BackColor = System.Drawing.Color.Lime;
            this.G3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.G3.Location = new System.Drawing.Point(165, 317);
            this.G3.Name = "G3";
            this.G3.Size = new System.Drawing.Size(51, 37);
            this.G3.TabIndex = 32;
            this.G3.Text = "G3";
            this.G3.UseVisualStyleBackColor = false;
            this.G3.Click += new System.EventHandler(this.G3_Click);
            // 
            // G2
            // 
            this.G2.BackColor = System.Drawing.Color.Lime;
            this.G2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.G2.Location = new System.Drawing.Point(91, 317);
            this.G2.Name = "G2";
            this.G2.Size = new System.Drawing.Size(51, 37);
            this.G2.TabIndex = 31;
            this.G2.Text = "G2";
            this.G2.UseVisualStyleBackColor = false;
            this.G2.Click += new System.EventHandler(this.G2_Click);
            // 
            // G1
            // 
            this.G1.BackColor = System.Drawing.Color.Lime;
            this.G1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.G1.Location = new System.Drawing.Point(17, 317);
            this.G1.Name = "G1";
            this.G1.Size = new System.Drawing.Size(51, 37);
            this.G1.TabIndex = 30;
            this.G1.Text = "G1";
            this.G1.UseVisualStyleBackColor = false;
            this.G1.Click += new System.EventHandler(this.G1_Click);
            // 
            // F5
            // 
            this.F5.BackColor = System.Drawing.Color.Lime;
            this.F5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.F5.Location = new System.Drawing.Point(313, 269);
            this.F5.Name = "F5";
            this.F5.Size = new System.Drawing.Size(51, 37);
            this.F5.TabIndex = 29;
            this.F5.Text = "F5";
            this.F5.UseVisualStyleBackColor = false;
            this.F5.Click += new System.EventHandler(this.F5_Click);
            // 
            // F4
            // 
            this.F4.BackColor = System.Drawing.Color.Lime;
            this.F4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.F4.Location = new System.Drawing.Point(239, 269);
            this.F4.Name = "F4";
            this.F4.Size = new System.Drawing.Size(51, 37);
            this.F4.TabIndex = 28;
            this.F4.Text = "F4";
            this.F4.UseVisualStyleBackColor = false;
            this.F4.Click += new System.EventHandler(this.F4_Click);
            // 
            // F3
            // 
            this.F3.BackColor = System.Drawing.Color.Lime;
            this.F3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.F3.Location = new System.Drawing.Point(165, 269);
            this.F3.Name = "F3";
            this.F3.Size = new System.Drawing.Size(51, 37);
            this.F3.TabIndex = 27;
            this.F3.Text = "F3";
            this.F3.UseVisualStyleBackColor = false;
            this.F3.Click += new System.EventHandler(this.F3_Click);
            // 
            // F2
            // 
            this.F2.BackColor = System.Drawing.Color.Lime;
            this.F2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.F2.Location = new System.Drawing.Point(91, 269);
            this.F2.Name = "F2";
            this.F2.Size = new System.Drawing.Size(51, 37);
            this.F2.TabIndex = 26;
            this.F2.Text = "F2";
            this.F2.UseVisualStyleBackColor = false;
            this.F2.Click += new System.EventHandler(this.F2_Click);
            // 
            // F1
            // 
            this.F1.BackColor = System.Drawing.Color.Lime;
            this.F1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.F1.Location = new System.Drawing.Point(17, 269);
            this.F1.Name = "F1";
            this.F1.Size = new System.Drawing.Size(51, 37);
            this.F1.TabIndex = 25;
            this.F1.Text = "F1";
            this.F1.UseVisualStyleBackColor = false;
            this.F1.Click += new System.EventHandler(this.F1_Click);
            // 
            // E5
            // 
            this.E5.BackColor = System.Drawing.Color.Lime;
            this.E5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E5.Location = new System.Drawing.Point(313, 221);
            this.E5.Name = "E5";
            this.E5.Size = new System.Drawing.Size(51, 37);
            this.E5.TabIndex = 24;
            this.E5.Text = "E5";
            this.E5.UseVisualStyleBackColor = false;
            this.E5.Click += new System.EventHandler(this.E5_Click);
            // 
            // E4
            // 
            this.E4.BackColor = System.Drawing.Color.Lime;
            this.E4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E4.Location = new System.Drawing.Point(239, 221);
            this.E4.Name = "E4";
            this.E4.Size = new System.Drawing.Size(51, 37);
            this.E4.TabIndex = 23;
            this.E4.Text = "E4";
            this.E4.UseVisualStyleBackColor = false;
            this.E4.Click += new System.EventHandler(this.E4_Click);
            // 
            // E3
            // 
            this.E3.BackColor = System.Drawing.Color.Lime;
            this.E3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E3.Location = new System.Drawing.Point(165, 221);
            this.E3.Name = "E3";
            this.E3.Size = new System.Drawing.Size(51, 37);
            this.E3.TabIndex = 22;
            this.E3.Text = "E3";
            this.E3.UseVisualStyleBackColor = false;
            this.E3.Click += new System.EventHandler(this.E3_Click);
            // 
            // E2
            // 
            this.E2.BackColor = System.Drawing.Color.Lime;
            this.E2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E2.Location = new System.Drawing.Point(91, 221);
            this.E2.Name = "E2";
            this.E2.Size = new System.Drawing.Size(51, 37);
            this.E2.TabIndex = 21;
            this.E2.Text = "E2";
            this.E2.UseVisualStyleBackColor = false;
            this.E2.Click += new System.EventHandler(this.E2_Click);
            // 
            // E1
            // 
            this.E1.BackColor = System.Drawing.Color.Lime;
            this.E1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.E1.Location = new System.Drawing.Point(17, 221);
            this.E1.Name = "E1";
            this.E1.Size = new System.Drawing.Size(51, 37);
            this.E1.TabIndex = 20;
            this.E1.Text = "E1";
            this.E1.UseVisualStyleBackColor = false;
            this.E1.Click += new System.EventHandler(this.E1_Click);
            // 
            // D5
            // 
            this.D5.BackColor = System.Drawing.Color.Lime;
            this.D5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D5.Location = new System.Drawing.Point(313, 173);
            this.D5.Name = "D5";
            this.D5.Size = new System.Drawing.Size(51, 37);
            this.D5.TabIndex = 19;
            this.D5.Text = "D5";
            this.D5.UseVisualStyleBackColor = false;
            this.D5.Click += new System.EventHandler(this.D5_Click);
            // 
            // D4
            // 
            this.D4.BackColor = System.Drawing.Color.Lime;
            this.D4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D4.Location = new System.Drawing.Point(239, 173);
            this.D4.Name = "D4";
            this.D4.Size = new System.Drawing.Size(51, 37);
            this.D4.TabIndex = 18;
            this.D4.Text = "D4";
            this.D4.UseVisualStyleBackColor = false;
            this.D4.Click += new System.EventHandler(this.D4_Click);
            // 
            // D3
            // 
            this.D3.BackColor = System.Drawing.Color.Lime;
            this.D3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D3.Location = new System.Drawing.Point(165, 173);
            this.D3.Name = "D3";
            this.D3.Size = new System.Drawing.Size(51, 37);
            this.D3.TabIndex = 17;
            this.D3.Text = "D3";
            this.D3.UseVisualStyleBackColor = false;
            this.D3.Click += new System.EventHandler(this.D3_Click);
            // 
            // D2
            // 
            this.D2.BackColor = System.Drawing.Color.Lime;
            this.D2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D2.Location = new System.Drawing.Point(91, 173);
            this.D2.Name = "D2";
            this.D2.Size = new System.Drawing.Size(51, 37);
            this.D2.TabIndex = 16;
            this.D2.Text = "D2";
            this.D2.UseVisualStyleBackColor = false;
            this.D2.Click += new System.EventHandler(this.D2_Click);
            // 
            // D1
            // 
            this.D1.BackColor = System.Drawing.Color.Lime;
            this.D1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.D1.Location = new System.Drawing.Point(17, 173);
            this.D1.Name = "D1";
            this.D1.Size = new System.Drawing.Size(51, 37);
            this.D1.TabIndex = 15;
            this.D1.Text = "D1";
            this.D1.UseVisualStyleBackColor = false;
            this.D1.Click += new System.EventHandler(this.D1_Click);
            // 
            // C5
            // 
            this.C5.BackColor = System.Drawing.Color.Lime;
            this.C5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C5.Location = new System.Drawing.Point(313, 125);
            this.C5.Name = "C5";
            this.C5.Size = new System.Drawing.Size(51, 37);
            this.C5.TabIndex = 14;
            this.C5.Text = "C5";
            this.C5.UseVisualStyleBackColor = false;
            this.C5.Click += new System.EventHandler(this.C5_Click);
            // 
            // C4
            // 
            this.C4.BackColor = System.Drawing.Color.Lime;
            this.C4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C4.Location = new System.Drawing.Point(239, 125);
            this.C4.Name = "C4";
            this.C4.Size = new System.Drawing.Size(51, 37);
            this.C4.TabIndex = 13;
            this.C4.Text = "C4";
            this.C4.UseVisualStyleBackColor = false;
            this.C4.Click += new System.EventHandler(this.C4_Click);
            // 
            // C3
            // 
            this.C3.BackColor = System.Drawing.Color.Lime;
            this.C3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C3.Location = new System.Drawing.Point(165, 125);
            this.C3.Name = "C3";
            this.C3.Size = new System.Drawing.Size(51, 37);
            this.C3.TabIndex = 12;
            this.C3.Text = "C3";
            this.C3.UseVisualStyleBackColor = false;
            this.C3.Click += new System.EventHandler(this.C3_Click);
            // 
            // C2
            // 
            this.C2.BackColor = System.Drawing.Color.Lime;
            this.C2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C2.Location = new System.Drawing.Point(91, 125);
            this.C2.Name = "C2";
            this.C2.Size = new System.Drawing.Size(51, 37);
            this.C2.TabIndex = 11;
            this.C2.Text = "C2";
            this.C2.UseVisualStyleBackColor = false;
            this.C2.Click += new System.EventHandler(this.C2_Click);
            // 
            // C1
            // 
            this.C1.BackColor = System.Drawing.Color.Lime;
            this.C1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.C1.Location = new System.Drawing.Point(17, 125);
            this.C1.Name = "C1";
            this.C1.Size = new System.Drawing.Size(51, 37);
            this.C1.TabIndex = 10;
            this.C1.Text = "C1";
            this.C1.UseVisualStyleBackColor = false;
            this.C1.Click += new System.EventHandler(this.C1_Click);
            // 
            // B5
            // 
            this.B5.BackColor = System.Drawing.Color.Lime;
            this.B5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B5.Location = new System.Drawing.Point(313, 77);
            this.B5.Name = "B5";
            this.B5.Size = new System.Drawing.Size(51, 37);
            this.B5.TabIndex = 9;
            this.B5.Text = "B5";
            this.B5.UseVisualStyleBackColor = false;
            this.B5.Click += new System.EventHandler(this.B5_Click);
            // 
            // B4
            // 
            this.B4.BackColor = System.Drawing.Color.Lime;
            this.B4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B4.Location = new System.Drawing.Point(239, 77);
            this.B4.Name = "B4";
            this.B4.Size = new System.Drawing.Size(51, 37);
            this.B4.TabIndex = 8;
            this.B4.Text = "B4";
            this.B4.UseVisualStyleBackColor = false;
            this.B4.Click += new System.EventHandler(this.B4_Click);
            // 
            // B3
            // 
            this.B3.BackColor = System.Drawing.Color.Lime;
            this.B3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B3.Location = new System.Drawing.Point(165, 77);
            this.B3.Name = "B3";
            this.B3.Size = new System.Drawing.Size(51, 37);
            this.B3.TabIndex = 7;
            this.B3.Text = "B3";
            this.B3.UseVisualStyleBackColor = false;
            this.B3.Click += new System.EventHandler(this.B3_Click);
            // 
            // B2
            // 
            this.B2.BackColor = System.Drawing.Color.Lime;
            this.B2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B2.Location = new System.Drawing.Point(91, 77);
            this.B2.Name = "B2";
            this.B2.Size = new System.Drawing.Size(51, 37);
            this.B2.TabIndex = 6;
            this.B2.Text = "B2";
            this.B2.UseVisualStyleBackColor = false;
            this.B2.Click += new System.EventHandler(this.B2_Click);
            // 
            // B1
            // 
            this.B1.BackColor = System.Drawing.Color.Lime;
            this.B1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.B1.Location = new System.Drawing.Point(17, 77);
            this.B1.Name = "B1";
            this.B1.Size = new System.Drawing.Size(51, 37);
            this.B1.TabIndex = 5;
            this.B1.Text = "B1";
            this.B1.UseVisualStyleBackColor = false;
            this.B1.Click += new System.EventHandler(this.B1_Click);
            // 
            // A5
            // 
            this.A5.BackColor = System.Drawing.Color.Lime;
            this.A5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A5.Location = new System.Drawing.Point(313, 29);
            this.A5.Name = "A5";
            this.A5.Size = new System.Drawing.Size(51, 37);
            this.A5.TabIndex = 4;
            this.A5.Text = "A5";
            this.A5.UseVisualStyleBackColor = false;
            this.A5.Click += new System.EventHandler(this.A5_Click);
            // 
            // A4
            // 
            this.A4.BackColor = System.Drawing.Color.Lime;
            this.A4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A4.Location = new System.Drawing.Point(239, 29);
            this.A4.Name = "A4";
            this.A4.Size = new System.Drawing.Size(51, 37);
            this.A4.TabIndex = 3;
            this.A4.Text = "A4";
            this.A4.UseVisualStyleBackColor = false;
            this.A4.Click += new System.EventHandler(this.A4_Click);
            // 
            // A3
            // 
            this.A3.BackColor = System.Drawing.Color.Lime;
            this.A3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A3.Location = new System.Drawing.Point(165, 29);
            this.A3.Name = "A3";
            this.A3.Size = new System.Drawing.Size(51, 37);
            this.A3.TabIndex = 2;
            this.A3.Text = "A3";
            this.A3.UseVisualStyleBackColor = false;
            this.A3.Click += new System.EventHandler(this.A3_Click);
            // 
            // A2
            // 
            this.A2.BackColor = System.Drawing.Color.Lime;
            this.A2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A2.Location = new System.Drawing.Point(91, 29);
            this.A2.Name = "A2";
            this.A2.Size = new System.Drawing.Size(51, 37);
            this.A2.TabIndex = 1;
            this.A2.Text = "A2";
            this.A2.UseVisualStyleBackColor = false;
            this.A2.Click += new System.EventHandler(this.button3_Click);
            // 
            // A1
            // 
            this.A1.BackColor = System.Drawing.Color.Lime;
            this.A1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.A1.Location = new System.Drawing.Point(17, 29);
            this.A1.Name = "A1";
            this.A1.Size = new System.Drawing.Size(51, 37);
            this.A1.TabIndex = 0;
            this.A1.Text = "A1";
            this.A1.UseVisualStyleBackColor = false;
            this.A1.Click += new System.EventHandler(this.A1_Click);
            // 
            // group
            // 
            this.group.Controls.Add(this.lblDisplayFee);
            this.group.Controls.Add(this.lblDisplaySlot);
            this.group.Controls.Add(this.lblDisplayHours);
            this.group.Controls.Add(this.lblDisplayInfo);
            this.group.Controls.Add(this.lblDisplayPlate);
            this.group.Controls.Add(this.label9);
            this.group.Controls.Add(this.label8);
            this.group.Controls.Add(this.label7);
            this.group.Controls.Add(this.label6);
            this.group.Controls.Add(this.label5);
            this.group.Location = new System.Drawing.Point(554, 62);
            this.group.Name = "group";
            this.group.Size = new System.Drawing.Size(174, 146);
            this.group.TabIndex = 10;
            this.group.TabStop = false;
            this.group.Text = "Current Transaction";
            this.group.Enter += new System.EventHandler(this.groupBox4_Enter);
            // 
            // lblDisplayFee
            // 
            this.lblDisplayFee.AutoSize = true;
            this.lblDisplayFee.Location = new System.Drawing.Point(109, 121);
            this.lblDisplayFee.Name = "lblDisplayFee";
            this.lblDisplayFee.Size = new System.Drawing.Size(26, 13);
            this.lblDisplayFee.TabIndex = 9;
            this.lblDisplayFee.Text = "P30";
            // 
            // lblDisplaySlot
            // 
            this.lblDisplaySlot.AutoSize = true;
            this.lblDisplaySlot.Location = new System.Drawing.Point(109, 97);
            this.lblDisplaySlot.Name = "lblDisplaySlot";
            this.lblDisplaySlot.Size = new System.Drawing.Size(16, 13);
            this.lblDisplaySlot.TabIndex = 8;
            this.lblDisplaySlot.Text = "---";
            // 
            // lblDisplayHours
            // 
            this.lblDisplayHours.AutoSize = true;
            this.lblDisplayHours.Location = new System.Drawing.Point(109, 73);
            this.lblDisplayHours.Name = "lblDisplayHours";
            this.lblDisplayHours.Size = new System.Drawing.Size(16, 13);
            this.lblDisplayHours.TabIndex = 7;
            this.lblDisplayHours.Text = "---";
            // 
            // lblDisplayInfo
            // 
            this.lblDisplayInfo.AutoSize = true;
            this.lblDisplayInfo.Location = new System.Drawing.Point(109, 50);
            this.lblDisplayInfo.Name = "lblDisplayInfo";
            this.lblDisplayInfo.Size = new System.Drawing.Size(16, 13);
            this.lblDisplayInfo.TabIndex = 6;
            this.lblDisplayInfo.Text = "---";
            // 
            // lblDisplayPlate
            // 
            this.lblDisplayPlate.AutoSize = true;
            this.lblDisplayPlate.Location = new System.Drawing.Point(109, 25);
            this.lblDisplayPlate.Name = "lblDisplayPlate";
            this.lblDisplayPlate.Size = new System.Drawing.Size(16, 13);
            this.lblDisplayPlate.TabIndex = 5;
            this.lblDisplayPlate.Text = "---";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(22, 121);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(70, 13);
            this.label9.TabIndex = 4;
            this.label9.Text = "Overtime Fee";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(21, 97);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(25, 13);
            this.label8.TabIndex = 3;
            this.label8.Text = "Slot";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(21, 73);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(47, 13);
            this.label7.TabIndex = 2;
            this.label7.Text = "Duration";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(21, 49);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(63, 13);
            this.label6.TabIndex = 1;
            this.label6.Text = "Vehicle Info";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(21, 25);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(71, 13);
            this.label5.TabIndex = 0;
            this.label5.Text = "Plate Number";
            // 
            // groupBox5
            // 
            this.groupBox5.Controls.Add(this.lblTotal);
            this.groupBox5.Controls.Add(this.lblDisplayServiceCharge);
            this.groupBox5.Controls.Add(this.lblDisplayStandardFee);
            this.groupBox5.Controls.Add(this.label12);
            this.groupBox5.Controls.Add(this.label13);
            this.groupBox5.Controls.Add(this.label14);
            this.groupBox5.Location = new System.Drawing.Point(554, 214);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(174, 97);
            this.groupBox5.TabIndex = 11;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Fee Calculation";
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(109, 72);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(16, 13);
            this.lblTotal.TabIndex = 12;
            this.lblTotal.Text = "---";
            // 
            // lblDisplayServiceCharge
            // 
            this.lblDisplayServiceCharge.AutoSize = true;
            this.lblDisplayServiceCharge.Location = new System.Drawing.Point(109, 49);
            this.lblDisplayServiceCharge.Name = "lblDisplayServiceCharge";
            this.lblDisplayServiceCharge.Size = new System.Drawing.Size(16, 13);
            this.lblDisplayServiceCharge.TabIndex = 11;
            this.lblDisplayServiceCharge.Text = "---";
            // 
            // lblDisplayStandardFee
            // 
            this.lblDisplayStandardFee.AutoSize = true;
            this.lblDisplayStandardFee.Location = new System.Drawing.Point(109, 25);
            this.lblDisplayStandardFee.Name = "lblDisplayStandardFee";
            this.lblDisplayStandardFee.Size = new System.Drawing.Size(16, 13);
            this.lblDisplayStandardFee.TabIndex = 10;
            this.lblDisplayStandardFee.Text = "---";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(21, 73);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(31, 13);
            this.label12.TabIndex = 2;
            this.label12.Text = "Total";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(21, 49);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(80, 13);
            this.label13.TabIndex = 1;
            this.label13.Text = "Service Charge";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(21, 25);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(71, 13);
            this.label14.TabIndex = 0;
            this.label14.Text = "Standard Fee";
            // 
            // groupBox6
            // 
            this.groupBox6.Controls.Add(this.textBox6);
            this.groupBox6.Controls.Add(this.lblChange);
            this.groupBox6.Controls.Add(this.txtPayAmount);
            this.groupBox6.Controls.Add(this.cmbDiscount);
            this.groupBox6.Controls.Add(this.btnClearForm);
            this.groupBox6.Controls.Add(this.btnGenerateReceipt);
            this.groupBox6.Controls.Add(this.btnProcessPayment);
            this.groupBox6.Controls.Add(this.label15);
            this.groupBox6.Controls.Add(this.label16);
            this.groupBox6.Controls.Add(this.label17);
            this.groupBox6.Location = new System.Drawing.Point(734, 62);
            this.groupBox6.Name = "groupBox6";
            this.groupBox6.Size = new System.Drawing.Size(175, 357);
            this.groupBox6.TabIndex = 11;
            this.groupBox6.TabStop = false;
            this.groupBox6.Text = "Payment And Receipts";
            this.groupBox6.Enter += new System.EventHandler(this.groupBox6_Enter);
            // 
            // textBox6
            // 
            this.textBox6.Location = new System.Drawing.Point(9, 94);
            this.textBox6.Multiline = true;
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(159, 160);
            this.textBox6.TabIndex = 9;
            // 
            // lblChange
            // 
            this.lblChange.AutoSize = true;
            this.lblChange.Location = new System.Drawing.Point(73, 70);
            this.lblChange.Name = "lblChange";
            this.lblChange.Size = new System.Drawing.Size(13, 13);
            this.lblChange.TabIndex = 8;
            this.lblChange.Text = "0";
            this.lblChange.Click += new System.EventHandler(this.label10_Click);
            // 
            // txtPayAmount
            // 
            this.txtPayAmount.Location = new System.Drawing.Point(76, 47);
            this.txtPayAmount.Name = "txtPayAmount";
            this.txtPayAmount.Size = new System.Drawing.Size(92, 20);
            this.txtPayAmount.TabIndex = 7;
            // 
            // cmbDiscount
            // 
            this.cmbDiscount.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDiscount.FormattingEnabled = true;
            this.cmbDiscount.Items.AddRange(new object[] {
            "Employee",
            "PWD/Senior Citizen"});
            this.cmbDiscount.Location = new System.Drawing.Point(76, 22);
            this.cmbDiscount.Name = "cmbDiscount";
            this.cmbDiscount.Size = new System.Drawing.Size(92, 21);
            this.cmbDiscount.TabIndex = 5;
            // 
            // btnClearForm
            // 
            this.btnClearForm.Location = new System.Drawing.Point(29, 320);
            this.btnClearForm.Name = "btnClearForm";
            this.btnClearForm.Size = new System.Drawing.Size(121, 23);
            this.btnClearForm.TabIndex = 4;
            this.btnClearForm.Text = "Clear Form";
            this.btnClearForm.UseVisualStyleBackColor = true;
            this.btnClearForm.Click += new System.EventHandler(this.button39_Click);
            // 
            // btnGenerateReceipt
            // 
            this.btnGenerateReceipt.Location = new System.Drawing.Point(29, 293);
            this.btnGenerateReceipt.Name = "btnGenerateReceipt";
            this.btnGenerateReceipt.Size = new System.Drawing.Size(121, 23);
            this.btnGenerateReceipt.TabIndex = 3;
            this.btnGenerateReceipt.Text = "Generate Receipt";
            this.btnGenerateReceipt.UseVisualStyleBackColor = true;
            this.btnGenerateReceipt.Click += new System.EventHandler(this.btnGenerateReceipt_Click);
            // 
            // btnProcessPayment
            // 
            this.btnProcessPayment.Location = new System.Drawing.Point(29, 266);
            this.btnProcessPayment.Name = "btnProcessPayment";
            this.btnProcessPayment.Size = new System.Drawing.Size(121, 23);
            this.btnProcessPayment.TabIndex = 2;
            this.btnProcessPayment.Text = "Process Payment";
            this.btnProcessPayment.UseVisualStyleBackColor = true;
            this.btnProcessPayment.Click += new System.EventHandler(this.btnProcessPayment_Click);
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(6, 70);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(44, 13);
            this.label15.TabIndex = 2;
            this.label15.Text = "Change";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(6, 50);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(64, 13);
            this.label16.TabIndex = 1;
            this.label16.Text = "Pay Amount";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(6, 26);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(49, 13);
            this.label17.TabIndex = 0;
            this.label17.Text = "Discount";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(918, 425);
            this.Controls.Add(this.groupBox6);
            this.Controls.Add(this.groupBox5);
            this.Controls.Add(this.group);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBoxActions);
            this.Controls.Add(this.groupBoxRegistration);
            this.Name = "Form1";
            this.Text = "Smart Parking Management System";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBoxRegistration.ResumeLayout(false);
            this.groupBoxRegistration.PerformLayout();
            this.groupBoxActions.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.group.ResumeLayout(false);
            this.group.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox6.ResumeLayout(false);
            this.groupBox6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxRegistration;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtSlot;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.GroupBox groupBoxActions;
        private System.Windows.Forms.Button btnUpdateStatus;
        private System.Windows.Forms.Button btnRegisterVehicle;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button A5;
        private System.Windows.Forms.Button A4;
        private System.Windows.Forms.Button A3;
        private System.Windows.Forms.Button A2;
        private System.Windows.Forms.Button A1;
        private System.Windows.Forms.Button G5;
        private System.Windows.Forms.Button G4;
        private System.Windows.Forms.Button G3;
        private System.Windows.Forms.Button G2;
        private System.Windows.Forms.Button G1;
        private System.Windows.Forms.Button F5;
        private System.Windows.Forms.Button F4;
        private System.Windows.Forms.Button F3;
        private System.Windows.Forms.Button F2;
        private System.Windows.Forms.Button F1;
        private System.Windows.Forms.Button E5;
        private System.Windows.Forms.Button E4;
        private System.Windows.Forms.Button E3;
        private System.Windows.Forms.Button E2;
        private System.Windows.Forms.Button E1;
        private System.Windows.Forms.Button D5;
        private System.Windows.Forms.Button D4;
        private System.Windows.Forms.Button D3;
        private System.Windows.Forms.Button D2;
        private System.Windows.Forms.Button D1;
        private System.Windows.Forms.Button C5;
        private System.Windows.Forms.Button C4;
        private System.Windows.Forms.Button C3;
        private System.Windows.Forms.Button C2;
        private System.Windows.Forms.Button C1;
        private System.Windows.Forms.Button B5;
        private System.Windows.Forms.Button B4;
        private System.Windows.Forms.Button B3;
        private System.Windows.Forms.Button B2;
        private System.Windows.Forms.Button B1;
        private System.Windows.Forms.GroupBox group;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.GroupBox groupBox6;
        private System.Windows.Forms.Button btnClearForm;
        private System.Windows.Forms.Button btnGenerateReceipt;
        private System.Windows.Forms.Button btnProcessPayment;
        private System.Windows.Forms.Label lblChange;
        private System.Windows.Forms.TextBox txtPayAmount;
        private System.Windows.Forms.ComboBox cmbDiscount;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label lblDisplayFee;
        private System.Windows.Forms.Label lblDisplaySlot;
        private System.Windows.Forms.Label lblDisplayHours;
        private System.Windows.Forms.Label lblDisplayInfo;
        private System.Windows.Forms.Label lblDisplayPlate;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblDisplayServiceCharge;
        private System.Windows.Forms.Label lblDisplayStandardFee;
        private System.Windows.Forms.ComboBox cmbVehicleType;
    }
}