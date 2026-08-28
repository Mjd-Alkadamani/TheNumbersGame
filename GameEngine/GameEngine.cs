using FileHandling;
using GeneralStructures;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Runtime.Remoting.Channels;
using System.Security.AccessControl;
using System.Security.Permissions;
using System.Text;
using System.Threading.Tasks;

namespace GameEngine
{

    public struct GameSettings
    {

        public GameSettings(short? numberOfQuestions, QDifficulty? addition, QDifficulty? subtraction, QDifficulty? multiplication, QDifficulty? division, QDifficulty? equations, QDifficulty? quadraticE)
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

        private void WriteOnTheShort(QDifficulty? difficultyToWrite,int indexOfTheFirstBit)
        {
            if (indexOfTheFirstBit < 0 || indexOfTheFirstBit > 10 || indexOfTheFirstBit % 2 != 0)
                return;

            bool currentFirstBit = Convert.ToBoolean((short)Math.Pow(2, indexOfTheFirstBit) & _data);
            bool currentSecondBit = Convert.ToBoolean((short)Math.Pow(2, indexOfTheFirstBit + 1) & _data);

            bool desiredFirstBit = (difficultyToWrite == QDifficulty.Hard || difficultyToWrite == QDifficulty.Easy);
            bool desiredSecondBit = (difficultyToWrite == QDifficulty.Hard || difficultyToWrite == QDifficulty.Medium);

            if (currentFirstBit != desiredFirstBit)
                _data = (ushort)(_data ^ (int)Math.Pow(2, indexOfTheFirstBit));

            if (currentSecondBit != desiredSecondBit)
                _data = (ushort)(_data ^ (int)Math.Pow(2, indexOfTheFirstBit + 1));
        }

        private QDifficulty? ReadFromTheShort (int indexOfTheFirstBit)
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
                return (QDifficulty)(count - 1);
        }

        private ushort _data;
        public short? NumberOfQuestions { get; }
        public GType GameType { get { return NumberOfQuestions == null ? GType.TimeLimited : GType.QuestionLimited; } }

        public QDifficulty? Addition
        { get { return ReadFromTheShort(0); } }
        public QDifficulty? Subtraction
        { get { return ReadFromTheShort(2); } }
        public QDifficulty? Multiplication
        { get { return ReadFromTheShort(4); } }
        public QDifficulty? Division
        { get { return ReadFromTheShort(6); } }
        public QDifficulty? Equations
        { get { return ReadFromTheShort(8); } }
        public QDifficulty? QuadraticE
        { get { return ReadFromTheShort(10); } }
    }

    public class GameEngine
    {
        GameEngine() 
        {
        }



    }
}
