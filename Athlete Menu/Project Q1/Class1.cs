using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Q2
{
    internal class Athlete
    {
        public string playerName;
        public int playerAge;
        public string playerPosition;

        public Athlete()
        {
        }

        public Athlete(string playerName, int playerAge, string playerPosition)
        {
            this.playerName = playerName;
            this.playerAge = playerAge;
            this.playerPosition = playerPosition;
        }


    }
}

