using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FileIOoperations
{
    public class PersonWriter
    {
        private string _filePath;

        public PersonWriter(string filePath)
        {
            _filePath = filePath;
        }

        public void WritePeople(List<Person> people)
        {
            try
            {
                using (BinaryWriter writer = new BinaryWriter(File.Open(_filePath, FileMode.Create)))
                {
                    writer.Write(people.Count);
                    foreach (var person in people)
                    {
                        writer.Write(person.Name);
                        writer.Write(person.Age);
                    }
                }

                Console.WriteLine("People written to binary file successfully.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("IO Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected error: " + ex.Message);
            }
        }

    }
}
