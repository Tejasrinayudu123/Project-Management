using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace BusinessLogic
{
    public class RoleLogic: IRoleOperation
    {
        public static List<Roles> roleList = new List<Roles>();

        public RoleLogic()
        {

        }

        public void AddRole(Roles role)
        {
            roleList.Add(role);
        }

        public List<Roles> ViewRoleList()
        {
            return roleList;
        }

        public void GetById(int rid)
        {
            
            for (int i = 0; i < roleList.Count; i++)
            {
                if (rid == roleList[i].roleId)
                {
                    Console.Write(" Role name : " + roleList[i].roleName);
                    Console.Write(" Role Id : " + roleList[i].roleId);
                }
            }
        }
        public void DeleteRole(int rid)
        {
            for (int i = 0; i < roleList.Count; i++)
            {
                if (rid == roleList[i].roleId)
                {
                    roleList.RemoveAt(i);
                }
            }
        }
        public bool IsExistRole(int rid)
        {
            for (int i = 0; i < roleList.Count; i++)
            {
                if (rid == roleList[i].roleId)
                {
                    return true;
                }
            }
            return false;
        }
       
        public Roles IsExistGetRole(int rid)
        {
            Roles role = new Roles();
            for (int i = 0; i < roleList.Count; i++)
            {
                if (rid == roleList[i].roleId)
                {
                    role = roleList[i];
                    return role;
                }
            }
            return role;
        }
        public static void Serialize(List<Roles> roleList)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Roles>));
            using (TextWriter writer = new StreamWriter(@"C:\Users\dell\source\BusinessLogic\Role.xml"))
            {
                serializer.Serialize(writer, roleList);
            }
        }
    }
}
