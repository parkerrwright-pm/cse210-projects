//	Track progress toward a target	Award points per event; add the bonus only when reaching the target; stop awarding afterward

using System;

namespace EternalQuest
{
    public class ChecklistGoal : Goal
    {
        private int _targetCount;
        private int _currentCount;
        private int _bonus;

        public ChecklistGoal(string name, string description, int points, int targetCount, int bonus) : base(name, description, points)
        {
            _targetCount = targetCount;
            _bonus = bonus;
            _currentCount = 0;
        }

        public override void RecordEvent()
        {
            if (!IsComplete())
            {
                _currentCount++;
                if (IsComplete())
                {
                    _points += _bonus;
                }
            }
        }

        public override bool IsComplete()
        {
            return _currentCount >= _targetCount;
        }

        public override string GetStringRepresentation()
        {
            return $"ChecklistGoal|{_name}|{_description}|{_points}|{_targetCount}|{_currentCount}|{_bonus}";
        }

        public override string GetDetailsString()
        {
            return $"{_name}: {_description} ({_points} points) -- Progress: {_currentCount}/{_targetCount}";
        }
    }
}