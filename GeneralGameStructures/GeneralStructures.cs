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
    public enum GType { TimeLimited, QuestionLimited };

    public class Question
    {
        public Question(QDifficulty Difficulty, QType Type, uint? QuestionTime, float FirstNumber, float SecondNumber, float RightAnswer)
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
            this.PointsGained = 0;

        }

        public Question(QDifficulty Difficulty, uint? QuestionTime, float FirstNumber, float SecondNumber, float ThirdNumber, float RightAnswer, float SecondRightAnswer)
        {
            this.Difficulty = Difficulty;
            this.Type = QType.QuadraticE;

            this.QuestionTime = QuestionTime;

            this.FirstNumber = FirstNumber;
            this.SecondNumber = SecondNumber;
            this.ThirdNumber = ThirdNumber;

            this.RightAnswer = RightAnswer;
            this.SecondRightAnswer = SecondRightAnswer;


            this.QuestionStartingTime = null;


            this.UserAnswer = null;
            this.IsRightAnswer = null;
            this.TimeTaken = null;
            this.PointsGained = 0;
        }

        public delegate void TimeIsUpEvent();
        public event TimeIsUpEvent OnQTimeEnds;

        Thread QuestionCountDownThread;

        public float FirstNumber { get; }
        public float SecondNumber { get; }
        public float? ThirdNumber { get; }

        public float RightAnswer { get; }
        public float? SecondRightAnswer { get; } // For Quadratic equations 
        
        public QDifficulty Difficulty { get; }
        public QType Type { get; }
        public uint? QuestionTime { get; } // in mS

        public bool IsQuestionDone // Answered / Skipped / Time Ended
        {
            get
            {
                if (TimeTaken == null)
                    return false;

                return true;
            }
        }
        
        
        public uint? QuestionStartingTime { get; private set; } // in mS


        public float? UserAnswer { get; private set;}
        public bool? IsRightAnswer { get; private set; }
        public uint? TimeTaken { get; private set; }
        public uint PointsGained { get; private set; }

        private void _CountDown()
        {
            // It starts counting from the starting point
            Thread.Sleep((int)(this.QuestionTime / 1000));

            if (this.TimeTaken == null)
                this.TimeTaken = this.QuestionTime;

            OnQTimeEnds?.Invoke();
        }

        public bool Start(uint StartingQuestionTime)
        {
            if (this.QuestionStartingTime != null)
                return false;

            this.QuestionStartingTime = StartingQuestionTime;

            if (this.QuestionTime != null)
            {
                QuestionCountDownThread = new Thread(() => _CountDown());

                QuestionCountDownThread.Start();
            }

            return true;
        }

        public bool Answer(uint TimerTime, float Answer, bool IsRight, uint PointsGained)
        {
            if (this.QuestionStartingTime == null)
                return false;

            if (this.TimeTaken != null) // if it's Answered / Skipped / ended it can not be answered
                return false;

            QuestionCountDownThread.Abort();

            var QTimeTaken = (uint)(TimerTime - QuestionStartingTime);

            if (this.QuestionTime != null)
                if (this.QuestionTime < QTimeTaken)
                {
                    this.TimeTaken = this.QuestionTime;
                    return false;
                }

            this.UserAnswer = Answer;
            this.TimeTaken = QTimeTaken;
            this.IsRightAnswer = IsRight;
            this.PointsGained = PointsGained;

            return true;
        }

        public bool SkipQuestion(uint TimerTime)
        {
            if (this.QuestionStartingTime == null)
                return false;

            if (this.TimeTaken != null) // if it's Answered / Skipped / ended it can not be Skipped 
                return false;

            QuestionCountDownThread.Abort();

            var QTimeTaken = (uint)(TimerTime - QuestionStartingTime);

            this.TimeTaken = QTimeTaken;

            return true;
        }

    };



    public class GameStatistics
    {
        public GameStatistics(GType GameType)
        {
            this.GameType = GameType;
            this._GameTimeTaken = null;
            this.TotalPoints = 0;
        }

        public GType GameType { get; }

        private uint? _GameTimeTaken;
        public uint? GameTimeTaken
        {
            get
            {
                return _GameTimeTaken;
            }
            set
            {
                if (_GameTimeTaken == null)
                    _GameTimeTaken = value;
                else
                    return;
            }
        }              
        
        public uint NumberOfTimedOutQuestions { get; private set; }
        public uint NumberOfSkippedQuestions { get; private set; }
        public uint NumberOfWrongAnswers { get; private set; }
        public uint NumberOfRightAnswers { get; private set; }
        public uint TotalPoints { get; private set; }


        public bool AddOneToTimedOut()
        {
            if (GameType == GType.TimeLimited)
                return false;

            NumberOfTimedOutQuestions = (uint) (NumberOfTimedOutQuestions + 1);
            return true;
        }
        public void AddOneToSkipped()
        {
            NumberOfSkippedQuestions = (uint)(NumberOfSkippedQuestions + 1);
        }
        public void AddOneToWrongAnswers()
        {
            NumberOfWrongAnswers = (uint)(NumberOfWrongAnswers + 1);
        }
        public void AddOneToRightAnswers(uint GainedPoints)
        {
            NumberOfRightAnswers = (uint)(NumberOfRightAnswers + 1);
            TotalPoints = (uint)(TotalPoints + GainedPoints);
        }



    }
}
