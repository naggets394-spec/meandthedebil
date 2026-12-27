using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ExamApp
{
    internal class Act
    {
        int from = 0;
        int to = 0;
        Action act;
        Act(int from, int to, Action act)
        {
            this.from = from;
            this.to = to;
            this.act = act;
        }
        
        private void GenV(Action act)
        {
            
        }
    }
}
