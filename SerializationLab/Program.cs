using System.IO;
using System.Reflection;
using System.Xml.Serialization;
using System.Text.Json;

public class Program
{
    public class Person
    {
        public string UserName { get; set; }
        public int UserAge { get; set; }

        public Person(string _name, int _age)
        {
            UserName = _name;
            UserAge = _age;
        }

        public Person() { }
    }


    static void Main(string[] args)
    {
        Person SamplePerson = new Person("Larbi", 29);
        Console.WriteLine($"hello my name is {SamplePerson.UserName} and my age is {SamplePerson.UserAge}");

        //1** BINARY SERIALIZATION

        //instantiate a filestream object to write binary serialization into it 
        using (FileStream fs = new FileStream(("person.dat"), FileMode.Create))
        {
            BinaryWriter writer = new BinaryWriter(fs);
            //we serialize each property of the person object
            writer.Write(SamplePerson.UserName);
            writer.Write(SamplePerson.UserAge);
        }

        Console.WriteLine("Binary Serialization is complete!");

        //2** XML SERIALIZATION
        XmlSerializer xmlSerializer = new XmlSerializer(typeof(Person));
        using (StreamWriter writer = new StreamWriter("person.xml"))
        {
            xmlSerializer.Serialize(writer, SamplePerson);
        }

        Console.WriteLine("XML Serialization is complete!");

        //3** JSON SERIALIZATION
        string jsonString = JsonSerializer.Serialize(SamplePerson);
        Console.WriteLine("JSON Serialization is complete!");
        Console.WriteLine($"Here's the json {jsonString}");













    }

}