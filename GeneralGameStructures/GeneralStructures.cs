using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;

namespace GeneralStructures
{
    public enum QuestionDifficulty { Easy, Medium, Hard };
    public enum QuestionType { Addition, Subtraction, Multiplication, Division, Equations, QuadraticEquations };
    public enum GameMode { TimeLimited, QuestionLimited };

    public class Question
    {
        public Question(QuestionDifficulty difficulty, QuestionType type, uint? questionTime, float firstNumber, float secondNumber, float rightAnswer)
        {
            this.Difficulty = difficulty;
            this.Type = type;

            this.QuestionTime = questionTime;

            this.FirstNumber = firstNumber;
            this.SecondNumber = secondNumber;
            this.ThirdNumber = null;

            this.RightAnswer = rightAnswer;
            this.SecondRightAnswer = null;


            this.QuestionStartingTime = null;


            this.UserAnswer = null;
            this.IsRightAnswer= null;
            this.TimeTaken = null;
            this.PointsGained = 0;

        }

        public Question(QuestionDifficulty difficulty, uint? questionTime, float firstNumber, float secondNumber, float thirdNumber, float rightAnswer, float secondRightAnswer)
        {
            this.Difficulty = difficulty;
            this.Type = QuestionType.QuadraticEquations;

            this.QuestionTime = questionTime;

            this.FirstNumber = firstNumber;
            this.SecondNumber = secondNumber;
            this.ThirdNumber = thirdNumber;

            this.RightAnswer = rightAnswer;
            this.SecondRightAnswer = secondRightAnswer;


            this.QuestionStartingTime = null;


            this.UserAnswer = null;
            this.IsRightAnswer = null;
            this.TimeTaken = null;
            this.PointsGained = 0;
        }

        public float FirstNumber { get; }
        public float SecondNumber { get; }
        public float? ThirdNumber { get; }

        public float RightAnswer { get; }
        public float? SecondRightAnswer { get; } // For Quadratic equations 
        
        public QuestionDifficulty Difficulty { get; }
        public QuestionType Type { get; }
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

        public bool Start(uint StartingQuestionTime)
        {
            if (this.QuestionStartingTime != null)
                return false;

            this.QuestionStartingTime = StartingQuestionTime;

            return true;
        }

        public bool Answer(uint timerTime, float answer, bool isRight, uint pointsGained)
        {
            if (this.QuestionStartingTime == null)
                return false;

            if (this.IsQuestionDone) // if it's Answered / Skipped / ended it can not be answered
                return false;

            uint qTimeTaken = (uint)(timerTime - QuestionStartingTime);

            if (this.QuestionTime != null)
                if (this.QuestionTime < qTimeTaken)
                {
                    this.TimeTaken = this.QuestionTime;
                    return false;
                }

            this.UserAnswer = answer;
            this.TimeTaken = qTimeTaken;
            this.IsRightAnswer = isRight;
            this.PointsGained = pointsGained;

            return true;
        }

        public bool SkipQuestion(uint timerTime)
        {
            if (this.QuestionStartingTime == null)
                return false;

            if (this.TimeTaken != null) // if it's Answered / Skipped / ended it can not be Skipped 
                return false;

            uint qTimeTaken = (uint)(timerTime - QuestionStartingTime);

            this.TimeTaken = qTimeTaken;

            return true;
        }

    };



    public class GameStatistics
    {
        public GameStatistics(GameMode qameType)
        {
            this.GameType = qameType;
            this._gameTimeTaken = null;
            this.TotalPoints = 0;
        }

        public GameMode GameType { get; }

        private uint? _gameTimeTaken;
        public uint? GameTimeTaken
        {
            get
            {
                return _gameTimeTaken;
            }
            set
            {
                if (_gameTimeTaken == null)
                    _gameTimeTaken = value;
                else
                    return;
            }
        }              
        
        public ushort NumberOfTimedOutQuestions { get; private set; }
        public ushort NumberOfSkippedQuestions { get; private set; }
        public ushort NumberOfWrongAnswers { get; private set; }
        public ushort NumberOfRightAnswers { get; private set; }
        public ushort TotalPoints { get; private set; }


        public bool AddOneToTimedOut()
        {
            if (GameType == GameMode.TimeLimited)
                return false;

            NumberOfTimedOutQuestions = (ushort) (NumberOfTimedOutQuestions + 1);
            return true;
        }
        public void AddOneToSkipped()
        {
            NumberOfSkippedQuestions = (ushort) (NumberOfSkippedQuestions + 1);
        }
        public void AddOneToWrongAnswers()
        {
            NumberOfWrongAnswers = (ushort) (NumberOfWrongAnswers + 1);
        }
        public void AddOneToRightAnswers(ushort GainedPoints)
        {
            NumberOfRightAnswers = (ushort) (NumberOfRightAnswers + 1);
            TotalPoints = (ushort) (TotalPoints + GainedPoints);
        }



    }
}
