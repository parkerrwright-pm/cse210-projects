using System;
namespace EternalQuest
{
    public abstract class Goal
    {
        private string _name;
        private string _description;
        private int _points;

        protected string Name => _name;
        protected string Description => _description;
        protected int Points => _points;

        public Goal(string name, string description, int points)
        {
            _name = name;
            _description = description;
            _points = points;
        }

        public abstract long RecordEvent();
        public abstract bool IsComplete();
        public abstract string GetStringRepresentation();

        public virtual string GetDetailsString()
        {
            string maker = IsComplete() ? "X" : " ";
            return $"[{maker}] {_name}: {_description} ({_points} points)";
        }
        public int GetPoints()
        {
            return _points;
        }
    }
}
