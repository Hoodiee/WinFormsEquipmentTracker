namespace WinFormsEquipmentTracker
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.lst_equipment = new System.Windows.Forms.ListBox();
            this.label_title = new System.Windows.Forms.Label();

            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_eq_id = new System.Windows.Forms.Label();
            this.lbl_eq_name = new System.Windows.Forms.Label();
            this.lbl_eq_location = new System.Windows.Forms.Label();
            this.lbl_eq_lastService = new System.Windows.Forms.Label();
            this.lbl_eq_status = new System.Windows.Forms.Label();
            this.lbl_eq_notes = new System.Windows.Forms.Label();

            this.panel3 = new System.Windows.Forms.Panel();
            this.txt_eq_name = new System.Windows.Forms.TextBox();
            this.txt_eq_location = new System.Windows.Forms.TextBox();
            this.dtp_eq_lastService = new System.Windows.Forms.DateTimePicker();
            this.txt_eq_status = new System.Windows.Forms.TextBox();
            this.txt_eq_notes = new System.Windows.Forms.TextBox();
            this.btn_save = new System.Windows.Forms.Button();

            this.label_add_name = new System.Windows.Forms.Label();
            this.label_add_location = new System.Windows.Forms.Label();
            this.label_add_lastService = new System.Windows.Forms.Label();
            this.label_add_status = new System.Windows.Forms.Label();
            this.label_add_notes = new System.Windows.Forms.Label();

            // 
            // panel1 - Equipment List
            // 
            this.panel1.Controls.Add(this.lst_equipment);
            this.panel1.Controls.Add(this.label_title);
            this.panel1.Location = new System.Drawing.Point(12, 12);
            this.panel1.Size = new System.Drawing.Size(381, 426);
            // 
            // lst_equipment
            // 
            this.lst_equipment.FormattingEnabled = true;
            this.lst_equipment.Location = new System.Drawing.Point(6, 26);
            this.lst_equipment.Size = new System.Drawing.Size(372, 394);
            this.lst_equipment.SelectedIndexChanged += new System.EventHandler(this.lst_equipment_SelectedIndexChanged);
            // 
            // label_title
            // 
            this.label_title.AutoSize = true;
            this.label_title.Location = new System.Drawing.Point(3, 10);
            this.label_title.Text = "Equipment List";

            // 
            // panel2 - Details Panel
            // 
            this.panel2.Controls.Add(this.lbl_eq_id);
            this.panel2.Controls.Add(this.lbl_eq_name);
            this.panel2.Controls.Add(this.lbl_eq_location);
            this.panel2.Controls.Add(this.lbl_eq_lastService);
            this.panel2.Controls.Add(this.lbl_eq_status);
            this.panel2.Controls.Add(this.lbl_eq_notes);
            this.panel2.Location = new System.Drawing.Point(399, 12);
            this.panel2.Size = new System.Drawing.Size(389, 212);
            // 
            // Dynamic Labels
            // 
            this.lbl_eq_id.AutoSize = true;
            this.lbl_eq_id.Location = new System.Drawing.Point(3, 10);
            this.lbl_eq_id.Text = "ID:";
            this.lbl_eq_name.AutoSize = true;
            this.lbl_eq_name.Location = new System.Drawing.Point(3, 35);
            this.lbl_eq_name.Text = "Name:";
            this.lbl_eq_location.AutoSize = true;
            this.lbl_eq_location.Location = new System.Drawing.Point(3, 57);
            this.lbl_eq_location.Text = "Location:";
            this.lbl_eq_lastService.AutoSize = true;
            this.lbl_eq_lastService.Location = new System.Drawing.Point(3, 80);
            this.lbl_eq_lastService.Text = "Last Service:";
            this.lbl_eq_status.AutoSize = true;
            this.lbl_eq_status.Location = new System.Drawing.Point(3, 102);
            this.lbl_eq_status.Text = "Status:";
            this.lbl_eq_notes.AutoSize = true;
            this.lbl_eq_notes.Location = new System.Drawing.Point(3, 125);
            this.lbl_eq_notes.Text = "Notes:";

            // 
            // panel3 - Add/Edit Panel
            // 
            this.panel3.Controls.Add(this.txt_eq_name);
            this.panel3.Controls.Add(this.txt_eq_location);
            this.panel3.Controls.Add(this.dtp_eq_lastService);
            this.panel3.Controls.Add(this.txt_eq_status);
            this.panel3.Controls.Add(this.txt_eq_notes);
            this.panel3.Controls.Add(this.btn_save);
            this.panel3.Controls.Add(this.label_add_name);
            this.panel3.Controls.Add(this.label_add_location);
            this.panel3.Controls.Add(this.label_add_lastService);
            this.panel3.Controls.Add(this.label_add_status);
            this.panel3.Controls.Add(this.label_add_notes);
            this.panel3.Location = new System.Drawing.Point(399, 230);
            this.panel3.Size = new System.Drawing.Size(389, 208);

            // 
            // Add/Edit Labels
            // 
            this.label_add_name.AutoSize = true;
            this.label_add_name.Location = new System.Drawing.Point(5, 10);
            this.label_add_name.Text = "Name:";
            this.label_add_location.AutoSize = true;
            this.label_add_location.Location = new System.Drawing.Point(5, 32);
            this.label_add_location.Text = "Location:";
            this.label_add_lastService.AutoSize = true;
            this.label_add_lastService.Location = new System.Drawing.Point(5, 55);
            this.label_add_lastService.Text = "Last Service:";
            this.label_add_status.AutoSize = true;
            this.label_add_status.Location = new System.Drawing.Point(5, 77);
            this.label_add_status.Text = "Status:";
            this.label_add_notes.AutoSize = true;
            this.label_add_notes.Location = new System.Drawing.Point(5, 100);
            this.label_add_notes.Text = "Notes:";

            // 
            // Add/Edit Inputs
            // 
            this.txt_eq_name.Location = new System.Drawing.Point(80, 7);
            this.txt_eq_name.Size = new System.Drawing.Size(292, 20);
            this.txt_eq_location.Location = new System.Drawing.Point(80, 29);
            this.txt_eq_location.Size = new System.Drawing.Size(292, 20);
            this.dtp_eq_lastService.Location = new System.Drawing.Point(80, 52);
            this.dtp_eq_lastService.Size = new System.Drawing.Size(292, 20);
            this.txt_eq_status.Location = new System.Drawing.Point(80, 74);
            this.txt_eq_status.Size = new System.Drawing.Size(292, 20);
            this.txt_eq_notes.Location = new System.Drawing.Point(80, 97);
            this.txt_eq_notes.Size = new System.Drawing.Size(292, 20);

            // 
            // Save Button
            // 
            this.btn_save.Location = new System.Drawing.Point(181, 148);
            this.btn_save.Size = new System.Drawing.Size(75, 23);
            this.btn_save.Text = "Save";
            this.btn_save.UseVisualStyleBackColor = true;
            this.btn_save.Click += new System.EventHandler(this.btn_save_Click);

            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel3);
            this.Text = "Equipment Tracker";
            this.Load += new System.EventHandler(this.Form1_Load);
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ListBox lst_equipment;
        private System.Windows.Forms.Label label_title;

        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_eq_id;
        private System.Windows.Forms.Label lbl_eq_name;
        private System.Windows.Forms.Label lbl_eq_location;
        private System.Windows.Forms.Label lbl_eq_lastService;
        private System.Windows.Forms.Label lbl_eq_status;
        private System.Windows.Forms.Label lbl_eq_notes;

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label_add_name;
        private System.Windows.Forms.Label label_add_location;
        private System.Windows.Forms.Label label_add_lastService;
        private System.Windows.Forms.Label label_add_status;
        private System.Windows.Forms.Label label_add_notes;
        private System.Windows.Forms.TextBox txt_eq_name;
        private System.Windows.Forms.TextBox txt_eq_location;
        private System.Windows.Forms.DateTimePicker dtp_eq_lastService;
        private System.Windows.Forms.TextBox txt_eq_status;
        private System.Windows.Forms.TextBox txt_eq_notes;
        private System.Windows.Forms.Button btn_save;
    }

}
