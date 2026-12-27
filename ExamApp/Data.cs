using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamApp
{
    internal class Data
    {
        Actions action;
        string time;
        float V;
        Data( Actions action, string time )
        {
            this.action = action;
            this.time = time;

        }
    }
}
