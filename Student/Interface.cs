using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student
{
    /// <summary>
    ///  Интерфейс – человек 
    /// </summary>
    public interface IPerson
    {
        string First { get; set; }
        string Last { get; set; }
        int Age { get; set; }
        int StudentId { get; set; }
    }

    /// <summary>
    /// Интерфейс – печать
    /// </summary>
    public interface IPrint
    {
        string GetInfo();
    }
}