
using System;
using System.IO;

namespace CSharpLearning
{
    class FileIOOpearation
    {
        private static void WriteTextIntoFile(string path)
        {
            var sw = new StreamWriter(path);
            sw.WriteLine("Hello From Divil by Console App");
            sw.Dispose();
        }

        private static void ReadTextFromFile(string path)
        {
            var sr = new StreamReader(path);
            string result = sr.ReadToEnd();
            sr.Dispose();
            Console.WriteLine(result);
        }
        static void Main()
        {
            //StreamReader and StreamWriter
            string path = @"D:\Training\C#\Divil\CSharpLearningWithDivil\CSharpLearning\divilTest.docx";

            WriteTextIntoFile(path);
            //File.Delete(path);
            //File.AppendAllText(path, "Append text from file method");            
            //FileInfo fileInfo = new FileInfo(path);
            //Directory
            //DirectoryInfo directoryInfo = new DirectoryInfo(@"D:\Training\C#\Divil\CSharpLearningWithDivil\CSharpLearning");            
            ReadTextFromFile(path);

        }       
    }
}
