using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB_EF
{
    public class Class1
    {
        public void view()
        {
            using(var cont=new PROLIFICSPROJECTMANAGEMENTEntities())
            {
                var result = cont.Employees;
                foreach(var item in result)
                {
                    Console.WriteLine("Id : "+item.EmployeeId);
                }
                Console.ReadKey();
            }
        }
    }
}
