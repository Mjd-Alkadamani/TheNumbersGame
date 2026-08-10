using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;
using GeneralStructures;
using FileHandling;

namespace GameEngine
{
    public class GameEngine
    {
        GameEngine() { }

        GeneralStructures.GameStatistics MatchStatistics = new GameStatistics(DateTime.Now);

    }
}
