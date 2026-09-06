using FileHandling;
using GeneralStructures;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection.Emit;
using System.Runtime.Remoting.Channels;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;

namespace GameEngine
{

    public struct GameSettings
    {
        private ushort _data;

        public GameSettings(short? numberOfQuestions, QuestionDifficulty? addition, QuestionDifficulty? subtraction, QuestionDifficulty? multiplication, QuestionDifficulty? division, QuestionDifficulty? equations, QuestionDifficulty? quadraticE)
        {
            this._data = 0;
            this.NumberOfQuestions = numberOfQuestions;

            WriteOnTheShort(addition,0);
            WriteOnTheShort(subtraction,2);
            WriteOnTheShort(multiplication,4);
            WriteOnTheShort(division,6);
            WriteOnTheShort(equations,8);
            WriteOnTheShort(quadraticE,10);
        }

        public short? NumberOfQuestions { get; }
        public GameMode GameType { get { return NumberOfQuestions == null ? GameMode.TimeLimited : GameMode.QuestionLimited; } }

        public QuestionDifficulty? Addition
        { get { return ReadFromTheShort(0); } }
        public QuestionDifficulty? Subtraction
        { get { return ReadFromTheShort(2); } }
        public QuestionDifficulty? Multiplication
        { get { return ReadFromTheShort(4); } }
        public QuestionDifficulty? Division
        { get { return ReadFromTheShort(6); } }
        public QuestionDifficulty? Equations
        { get { return ReadFromTheShort(8); } }
        public QuestionDifficulty? QuadraticE
        { get { return ReadFromTheShort(10); } }


        private void WriteOnTheShort(QuestionDifficulty? difficultyToWrite, int indexOfTheFirstBit)
        {
            if (indexOfTheFirstBit < 0 || indexOfTheFirstBit > 10 || indexOfTheFirstBit % 2 != 0)
                return;

            bool currentFirstBit = Convert.ToBoolean((short)Math.Pow(2, indexOfTheFirstBit) & _data);
            bool currentSecondBit = Convert.ToBoolean((short)Math.Pow(2, indexOfTheFirstBit + 1) & _data);

            bool desiredFirstBit = (difficultyToWrite == QuestionDifficulty.Hard || difficultyToWrite == QuestionDifficulty.Easy);
            bool desiredSecondBit = (difficultyToWrite == QuestionDifficulty.Hard || difficultyToWrite == QuestionDifficulty.Medium);

            if (currentFirstBit != desiredFirstBit)
                _data = (ushort)(_data ^ (int)Math.Pow(2, indexOfTheFirstBit));

            if (currentSecondBit != desiredSecondBit)
                _data = (ushort)(_data ^ (int)Math.Pow(2, indexOfTheFirstBit + 1));
        }
        private QuestionDifficulty? ReadFromTheShort(int indexOfTheFirstBit)
        {
            if (indexOfTheFirstBit < 0 || indexOfTheFirstBit > 10 || indexOfTheFirstBit % 2 != 0)
                return null;

            bool firstBit = Convert.ToBoolean((short)Math.Pow(2, indexOfTheFirstBit) & _data);
            bool secondBit = Convert.ToBoolean((short)Math.Pow(2, indexOfTheFirstBit + 1) & _data);

            short count = 0;

            if (firstBit)
                count += 1;
            if (secondBit)
                count += 2;

            if (count == 0)
                return null;
            else
                return (QuestionDifficulty)(count - 1);
        }

    }

    public class GameEngine
    {
        private bool _isGameOngoing = false;
        private List<Question> _allQuestions;

        public GameEngine()
        {

        }

        public class Clock
        {
            private System.Timers.Timer _timer;
            private Dictionary<uint, List<Action>> _scheduledEvents;
            private readonly object _dictionaryLock = new object();


            public Clock()
            {
                _timer = new System.Timers.Timer(1)
                {
                    AutoReset = true
                };
                _timer.Elapsed += (sender, e) => Tick();
                _timer.Start();

                _scheduledEvents = new Dictionary<uint, List<Action>>(5);
            }

            private void Tick()
            {
                ClockTime += 1;
                uint nowTime = ClockTime;

                Action [] functionsToCall = null;

                lock (_dictionaryLock)
                {
                    if (_scheduledEvents.TryGetValue(nowTime, out List<Action> actions))
                    {
                        functionsToCall = actions.ToArray();
                        _scheduledEvents.Remove(nowTime);
                    }
                }

                if (functionsToCall != null)
                    foreach (Action fun in functionsToCall)
                        fun.Invoke();

            }

            public uint ClockTime { get; private set; } // in mS

            public void AddEvent(uint fireAfter,Action functionToCall) // in ms
            {
                fireAfter += ClockTime;

                lock (_dictionaryLock)
                {
                    if (_scheduledEvents.TryGetValue(fireAfter, out List<Action> existingList))
                        existingList.Add(functionToCall);
                    else
                    {
                        List<Action> listOfActions = new List<Action>(2);
                        listOfActions.Add(functionToCall);

                        _scheduledEvents.Add(fireAfter, listOfActions);
                    }
                }
            }
        
        }

        
    }
}
