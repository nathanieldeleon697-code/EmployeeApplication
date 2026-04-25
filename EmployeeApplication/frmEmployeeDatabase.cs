using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static EmployeeApplication.EmployeeApplication;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {

        private List<EmployeeApplication> employeeList = new List<EmployeeApplication>();

        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

       
        private void btnSubmit_Click(object sender, EventArgs e)
        {
            
            EmployeeApplication newEmployee = new EmployeeApplication(
                txtEmployeeID.Text,
                label3.Text,
                label4.Text,
                label5.Text
            );

            employeeList.Add(newEmployee);

            
            dgvEmployeeList.DataSource = null;
            dgvEmployeeList.DataSource = employeeList;

           
        }
    }
}