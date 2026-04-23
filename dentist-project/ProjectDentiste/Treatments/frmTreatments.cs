using BL_Framwork;
using DTO_Framwork;
using ProjectDentiste.MainForm;
using System;
using System.Collections.Generic;

using System.Windows.Forms;

namespace ProjectDentiste.Treatments
{
    public partial class frmTreatments : Form
    {
        List<TreatmentDTO> _TreatmentDTO= new List<TreatmentDTO>();
        TreatmentDTO dto;
        PatientDTO PatientDto = new PatientDTO();


        public frmTreatments()
        {
            InitializeComponent();
        }

     

        public frmTreatments(PatientDTO patientDto)
        {
            InitializeComponent();
            PatientDto = patientDto;


        }

        private void btnADD_Click(object sender, EventArgs e)
        {
            if(string.IsNullOrWhiteSpace(cbTreatmentName.Text))
            {
                return;
            }

            
             dto= new TreatmentDTO()
            {
                
                TreatmentTypeID = cbTreatmentName.SelectedIndex,
                Description= txtDescription.Text,
                Quantity= Convert.ToInt32(txtQuantity.Text),
                UnitPrice= Convert.ToDecimal(txtUnitPrice.Text),
                TotalPrice= Convert.ToDecimal(txtTotalPrice.Text),
                RdvID= Convert.ToInt32(txtAppointmentID.Text),


             };

            _TreatmentDTO.Add(dto);
            dgListTreatments.DataSource = null;
            dgListTreatments.DataSource = _TreatmentDTO;





        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            TreatmentBL treatment = new TreatmentBL(dto);
            if (treatment.Save())
            {
                txtTreatmentDetailsID.Text = dto.RdvID.ToString();
                MessageBox.Show("The Treatment Added Successfully", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("The Treatment NOT Added ", "Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);



            }




        }

        private void cbTreatmentName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(txtQuantity.Text=="")
            {
                txtQuantity.Text = 1.ToString();
            }
            switch(cbTreatmentName.Text)
            {
                case "Scaling":
                    decimal price= TreatmentBL.GetPriceOfTreatment(cbTreatmentName.SelectedIndex+1);

                    int quantity = Convert.ToInt32(txtQuantity.Text);
                    decimal UnitPrice= price;
                    txtTotalPrice.Text = (quantity * UnitPrice).ToString();
                    break;




            }
        }

        private void frmTreatments_Load(object sender, EventArgs e)
        {
            txtAppointmentID.Text = PatientDto.RdvID.ToString();
            txtPatientName.Text = PatientDto.FullName;
            txtDentistName.Text = PatientDto.DentisteFullName;
            txtAppointmentDate.Text = DateTime.Now.ToString(); 
            txtStatus.Text = PatientDto.Status;

        }
    }
}
