using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace ExamApp
{
    internal class State
    {
        Random random = new Random();
        public static string path;

        public Actions curr = Actions.Break;
        Dictionary<int, Actions> states = new Dictionary<int, Actions>
        {
            [6] = Actions.UVirradiation,
            [12] = Actions.IRirradiation,
            [14] = Actions.IRirradiation,
            [16] = Actions.IRirradiation
        };
        public int ppm = 0;
        public bool sun { get; private set; } = false;
        public int hours = 0;
        public State()
        {
            path = "data.txt";
            if (!File.Exists(path))
                File.Create(path).Close();
        }
        public void UpdHours()
        {
            hours++;
            if (hours>23)
            {
                hours = 0;
                ppm = 0;
            }
            UpdState();
        }
        void UpdState()
        {
            if (states.Keys.Contains(hours))
            {
                curr = states[hours];
            }
            else curr = Actions.Break;
        }
        public void Break()
        {
            curr = Actions.Break;
        }
        public string Event()
        {
            if (curr == Actions.UVirradiation && random.Next(10)==0)
            {
                switch (random.Next(2))
                {
                    case 0:
                        {
                            return "LAMP_FAIL";
                            break;
                        }
                    case 1:
                        {
                            return "E_TEMP";
                            break;
                        }
                }
            }
            return null;
        }
        public void PushData(string act, int time, double V)
        {
            string data = $"{act} {time} {V}\n";
            File.AppendAllText(path, data);
        }
    }
}
