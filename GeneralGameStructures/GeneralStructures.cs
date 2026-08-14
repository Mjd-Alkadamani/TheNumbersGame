using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace GeneralStructures
{
    public enum QDifficulty { Easy, Medium, Hard, OverKill };
    public enum QType { Addition, Subtraction, Multiplication, Division, Equations, QuadraticE };

    public class Question
    {
        Question(QDifficulty Difficulty, QType Type, short QuestionTime, float FirstNumber, float SecondNumber, float RightAnswer)
        {
            this.Difficulty = Difficulty;
            this.Type = Type;

            this.QuestionTime = QuestionTime;

            this.FirstNumber = FirstNumber;
            this.SecondNumber = SecondNumber;
            this.ThirdNumber = null;

            this.RightAnswer = RightAnswer;
            this.SecondRightAnswer = null;


            this.QuestionStartingTime = null;


            this.UserAnswer = null;
            this.IsRightAnswer= null;
            this.TimeTaken = null;
        }

        Question(QDifficulty Difficulty, short QuestionTime, float FirstNumber, float SecondNumber, float ThirdNumber, float RightAnswer, float SecondRightAnswer)
        {
            this.Difficulty = Difficulty;
            this.Type = QType.QuadraticE;

            this.QuestionTime = QuestionTime;

            this.FirstNumber = FirstNumber; ;
            this.SecondNumber = SecondNumber;
            this.ThirdNumber = ThirdNumber;

            this.RightAnswer = RightAnswer;
            this.SecondRightAnswer = SecondRightAnswer;


            this.QuestionStartingTime = null;


            this.UserAnswer = null;
            this.IsRightAnswer = null;
            this.TimeTaken = null;
        }

        public delegate void TimeIsUpEvent();
        public event TimeIsUpEvent OnQTimeEnds;

        Thread QuestionCountDownThread;

        private void _CountDown()
        {
            // It start counting from the starting point
            Thread.Sleep(this.QuestionTime * 100);

            if (this.TimeTaken == null)
                this.TimeTaken = this.QuestionTime;

            OnQTimeEnds?.Invoke();
        }

        public bool Start(short StartingQuestionTime)
        {
            if (this.QuestionStartingTime != null)
                return false;

            this.QuestionStartingTime = StartingQuestionTime;

            QuestionCountDownThread = new Thread(() => _CountDown());

            QuestionCountDownThread.Start();

            return true;
        }

        public bool Answer(short TimerTime,float Answer,bool IsRight)
        {
            if (this.TimeTaken != null) // if it's Answered / Skipped / ended it can not be answered
                return false;

            QuestionCountDownThread.Abort();

            var QTimeTaken = (short)(TimerTime - QuestionStartingTime);

            if (this.QuestionTime < QTimeTaken)
            {
                this.TimeTaken = this.QuestionTime;
                return false;
            }

            this.UserAnswer = Answer;
            this.TimeTaken = QTimeTaken;
            this.IsRightAnswer = IsRight;

            return true;
        }

        public bool SkipQuestion(short TimerTime)
        {
            if (this.TimeTaken != null) // if it's Answered / Skipped / ended it can not be Skipped 
                return false;

            QuestionCountDownThread.Abort();

            var QTimeTaken = (short)(TimerTime - QuestionStartingTime);

            this.TimeTaken = QTimeTaken;

            return true;
        }

        public float FirstNumber { get; }
        public float SecondNumber { get; }
        public float? ThirdNumber { get; }

        public float RightAnswer { get; }
        public float? SecondRightAnswer { get; } // For Quadratic equations 
        
        public QDifficulty Difficulty { get; }
        public QType Type { get; }
        public short QuestionTime { get; } // in 100 mSeconds

        public bool IsQuestionDone // Answerd / Skipped / Time Ended
        {
            get
            {
                if (TimeTaken == null)
                    return false;

                return true;
            }
        }
        
        
        public short? QuestionStartingTime { get; private set; } // (in 100 mSeconds)


        public float? UserAnswer { get; private set;}
        public bool? IsRightAnswer { get; private set; }
        public short? TimeTaken { get; private set; }


    };



    public class GameStatistics
    {
        public GameStatistics(DateTime GameDate)
        { }
    }
}
