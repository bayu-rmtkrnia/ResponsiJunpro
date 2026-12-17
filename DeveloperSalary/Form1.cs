using DeveloperSalary.Models;
using DeveloperSalary.Services;

namespace DeveloperSalary
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public DeveloperService DeveloperService = new DeveloperService();
        private void Form1_Load(object sender, EventArgs e)
        {
            dgvData.DataSource = DeveloperService.LoadData();
        }

        private void txtNama_TextChanged(object sender, EventArgs e)
        {

        }

        private void cbProyek_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbStatus_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txtFitur_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBug_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {

        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        
    }
}
