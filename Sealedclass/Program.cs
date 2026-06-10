using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



    using System;
using System.Reflection;

namespace sealedclass
    {
        sealed class Employee
        {
            int eid;
            string ename;
            double esal;

            public Employee(int eid, string ename, double esal)
            {
                this.eid = eid;
                this.ename = ename;
                this.esal = esal;
            }

            public void EmployeeDetails()
            {
                Console.WriteLine("Employee id is" + eid);
                Console.WriteLine("Employee Name is" + ename);
                Console.WriteLine("Employee Salary is" + esal);
            }
        }

        //class Company : Employee
        //{
        //    int cid;
        //    string cname;
        //    string caddress;

        //    public Company(int cid, string cname, string caddress) : base(35, "shyam", 120000)
        //    {
        //        this.cid = cid;
        //        this.cname = cname;
        //        this.caddress = caddress;
        //    }

        //    public void companyDeetails()
        //    {
        //    base.EmployeeDetails();
        //        Console.WriteLine("Company ID is" + cid);
        //        Console.WriteLine("Compnay Name is" + cname);
        //        Console.WriteLine("Company Address is" + caddress);
        //    }
        //}

        class program
        {
            static void Main(string[] args)
            {
                Employee E = new Employee(35, "Shyam", 120000);
                E.EmployeeDetails();

                //Company c = new Company(214, "Deloitte", "HYD");
                //c.compnayDeetails();
            }
        }
    }




