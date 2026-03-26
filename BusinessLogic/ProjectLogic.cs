using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BusinessLogic
{
    public class ProjectLogic:IEntityOperation
    {
        public static List<Projects> projectList = new List<Projects>();
        public ProjectLogic()
        {

        }

        public void AddProject(Projects project)
        {
            
            projectList.Add(project);
        }
        
        public List<Projects> ViewProjectList()
        {
            return projectList;
        }

        public void GetById(int pid)
        {
            for (int i = 0; i < projectList.Count; i++)
            {
                if (pid == projectList[i].projectId)
                {
                    Console.WriteLine(" Project name : " + projectList[i].projectName);
                }
            }
        }

        public void DeleteProject(int pid)
        {
            for (int i = 0; i < projectList.Count; i++)
            {
                if (pid == projectList[i].projectId)
                {
                    projectList.RemoveAt(i);
                    break;
                }
            }
        }

        public void AddEmployeeToProject(int pid, Employees emp)
        {
            for (int i = 0; i < projectList.Count; i++)
            {
                if (pid == projectList[i].projectId)
                {
                    projectList[i].employeeToProject.Add(emp);
                    break;
                }
            }
        }

        public void DeleteEmployeeToProject(int pid, Employees emp)
        {
            for (int i = 0; i < projectList.Count; i++)
            {
                if (pid == projectList[i].projectId)
                {
                    projectList[i].employeeToProject.Remove(emp);
                    break;
                }
            }
        }
        public bool IsExistProject(int pid)
        {
            for (int i = 0; i < projectList.Count; i++)
            {
                if (pid == projectList[i].projectId)
                {
                    return true;
                }
            }
            return false;
        }
        
        public static void Serialize(List<Projects> projectList)
        {

            XmlSerializer serializer = new XmlSerializer(typeof(List<Projects>));

            using (TextWriter writer = new StreamWriter(@"C:\Users\dell\source\BusinessLogic\Project.xml"))
            {
                serializer.Serialize(writer, projectList);
            }
        }
    }
}

