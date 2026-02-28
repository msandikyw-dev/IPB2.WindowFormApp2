using IPB2.WindowFormApp.Database.AppDbContextModels;
using System.Xml.Linq;

namespace IPB2.WindowFormApp
{
    public partial class FormStudent : Form
    {
        public FormStudent()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            AppDbContext db = new AppDbContext();
            TblStudent student = new TblStudent()
            {
                Id = Guid.NewGuid().ToString(),
                Name = txtName.Text,
                FatherName = txtFatherName.Text,
                ContactNumber = txtMobileNo.Text,
                DateOfBirth = txtDOB.Value,
                Address = txtAddress.Text,
                IsDelete = false
            };
            db.TblStudents.Add(student);
            int result = db.SaveChanges();
            MessageBox.Show(result > 0 ? "Saving Successful." : "Saving Failed");

            ClearForm();
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtFatherName.Clear();
            txtMobileNo.Clear();
            txtAddress.Clear();
            txtName.Focus();
        }

        private void MobileNoKeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsLetter(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
