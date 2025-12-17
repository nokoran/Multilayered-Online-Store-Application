using System;
using System.Collections.Generic;
using Application;

namespace ConsoleEShop.Consoles
{
    public class TestConsoleWrapper : IConsole
    {
        private readonly List<string> LinesToRead = new List<string>();

        public TestConsoleWrapper(List<string> lines) // might need to change to params or smth
        {
            LinesToRead = lines;
        }

        public TestConsoleWrapper()
        {

        }

        public void Write(string message)
        {
            //sonar fuck u
        }

        public void WriteLine(string message)
        {
            //sonar fuck u
        }

        public string ReadLine()
        {
            string result = LinesToRead[0];
            LinesToRead.RemoveAt(0);
            return result;
        }
    }
}
