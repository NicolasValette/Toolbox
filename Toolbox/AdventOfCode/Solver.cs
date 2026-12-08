using System;
using System.Collections.Generic;
using System.Text;

namespace Toolbox.AdventOfCode
{
    public abstract class Solver : ISolver
    {
        protected string _input ="";
        protected bool _verbose;
        public virtual string GetSolution1Star()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Not Implemented");
            Console.ResetColor();
            return "None";
        }



        public virtual string GetSolution2Star()
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("Not Implemented");
            Console.ResetColor();
            return "None";
        }


       // public abstract void ReadInputFile(bool isSample = false);

    }
}
