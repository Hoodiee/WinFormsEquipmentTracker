using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinFormsEquipmentTracker
{
    public partial class Form1 : Form
    {
        private EquipmentRepository repo = new EquipmentRepository();

        private void Form1_Load(object sender, EventArgs e)
        {
            RefreshEquipmentList();
        }

        private void RefreshEquipmentList()
        {
            lst_equipment.DataSource = null;
            lst_equipment.DataSource = repo.GetAllEquipment();
            lst_equipment.DisplayMember = "Name";
            lst_equipment.ValueMember = "Id";
        }

        private void lst_equipment_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lst_equipment.SelectedItem is Equipment selected)
            {
                lbl_eq_id.Text = selected.Id;
                lbl_eq_name.Text = selected.Name;
                lbl_eq_location.Text = selected.Location;
                lbl_eq_lastService.Text = selected.LastService?.ToShortDateString() ?? "";
                lbl_eq_status.Text = selected.Status;
                lbl_eq_notes.Text = selected.Notes;
            }
        }
        private void btn_save_Click(object sender, EventArgs e)
        {
            Equipment eq = new Equipment
            {
                Name = txt_eq_name.Text,
                Location = txt_eq_location.Text,
                LastService = dtp_eq_lastService.Value,
                Status = txt_eq_status.Text,
                Notes = txt_eq_notes.Text
            };

            repo.AddEquipment(eq);
            RefreshEquipmentList();

            // Clear input fields
            txt_eq_name.Text = "";
            txt_eq_location.Text = "";
            dtp_eq_lastService.Value = DateTime.Now;
            txt_eq_status.Text = "";
            txt_eq_notes.Text = "";
        }

        // -_- 
        public Form1()
        {
            InitializeComponent();
        }

    }
}
