using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class Projects
    {
        public List<Employees> employeeToProject = new List<Employees>();
        

        public int projectId { get; set; }
        public string projectName { get; set; }
        public DateTime  startDate { get; set; }
        public DateTime endDate { get; set; }
        public string description { get; set; }
        

        public Projects()
        {
        }

        public Projects(int ProjectId, string projectName, DateTime startDate, DateTime endDate, string description)
        {
            this.projectId = ProjectId;
            this.projectName = projectName;
            this.startDate = startDate;
            this.endDate = endDate;
            this.description = description;
        }
    }

}

