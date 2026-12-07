namespace EternalQuest
{
    public class ChecklistGoal : Goal
    {
        private int _targetCount;
        private int _currentCount;
        private int _bonus;

        public ChecklistGoal(
            string name,
            string description,
            int points,
            int targetCount,
            int bonus,
            int currentCount = 0)
            : base(name, description, points)
        {
            _targetCount = targetCount;
            _currentCount = currentCount;
            _bonus = bonus;
        }

        public override long RecordEvent()
        {
            if (IsComplete())
            {
                return 0;
            }

            _currentCount++;

            if (IsComplete())
            {
                return (long)Points + _bonus;
            }

            return Points;
        }

        public override bool IsComplete()
        {
            return _currentCount >= _targetCount;
        }

        public override string GetDetailsString()
        {
            return $"{base.GetDetailsString()} -- Completed {_currentCount}/{_targetCount} times";
        }

        public override string GetStringRepresentation()
        {
            return $"ChecklistGoal|{Name}|{Description}|{Points}|{_targetCount}|{_currentCount}|{_bonus}";
        }
    }
}