using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EmployeeApplication
{
    public class EmployeeApplication
    {
        
       
        private string employeeId;
        private string firstName;
        private string lastName;
        private string position;

       
        public string ID { get { return employeeId; } set { employeeId = value; } }
        public string FName { get { return firstName; } set { firstName = value; } }
        public string LName { get { return lastName; } set { lastName = value; } }
        public string Pos { get { return position; } set { position = value; } }

       
        public EmployeeApplication() { }

       
        public EmployeeApplication(string id, string fName, string lName, string pos)
        {
            this.employeeId = id;
            this.firstName = fName;
            this.lastName = lName;
            this.position = pos;
        }
    }
}