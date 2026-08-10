using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GeneralStructures
{
    enum Difficulty { Easy, Medium, Hard, OverKill };
    enum Type { Addition, Subtraction, Multiplication, division };

    struct Question
    {
        float FirstNumber;
        float SecoundNumber;
        float TheredNumber;

        float RightAnswer;
        float UserAnswer;

        Difficulty Difficulty;
        Type QuestionType;

        short StartingQuestionTime; // (in seconds)
        short TimeTaken;
    };



    public class GameStatistics
    {
        public GameStatistics(DateTime GameDate)
        { }
    }
}
