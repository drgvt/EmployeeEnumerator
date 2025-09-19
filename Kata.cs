using System;
using System.Xml;

class Kata
{
    static void Main()
    {
        XmlDocument doc = new XmlDocument();
        doc.Load("KataXml.xml");

        XmlElement root = doc.DocumentElement;
        Console.WriteLine($" The company name is {root.GetAttribute("name")} " +
            $"and the company has the following departments and workers");

        int depCounter = 1;
        int empCounter = 1;
        foreach(XmlElement department in root["departments"].GetElementsByTagName("department"))
        {
            Console.WriteLine($"The {depCounter} department is {department.GetAttribute("name")} and there are " +
                $"the following workers");
            XmlNodeList employees = department.GetElementsByTagName("employee");
            foreach (XmlElement employee in employees) 
            {
                string name = employee["name"]?.InnerText;
                string position = employee.SelectSingleNode("position").InnerText;
                Console.WriteLine($"Employee {empCounter}: {name} - {position}");
                if(employee.SelectSingleNode("skills") != null) 
                {
                    Console.WriteLine($"{name} has the following skills:");
                    XmlNodeList skills = employee.GetElementsByTagName("skill");
                    foreach (XmlElement skill in skills)
                    {
                        Console.WriteLine($" - {skill.InnerText}");
                    }
                }
                empCounter++;
            }
            depCounter++;
        }
    }
}
