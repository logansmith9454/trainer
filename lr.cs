namespace EOLRbTrainer
{
    internal class Lr : Edge
    {
        private readonly char _solvedLocation;

        public Lr()
        {
            _solvedLocation = 'a';
        }

        public Lr(char location, bool orientation, char solvedLocation) : base(location, orientation)
        {
            _solvedLocation = solvedLocation;
        }

        public Lr(Lr lrEdge) : base(lrEdge.GetLocation(), lrEdge.GetOrientation())
        {
            _solvedLocation = lrEdge.GetSolvedLocation();
        }

        public char GetSolvedLocation()
        {
            return _solvedLocation;
        }
    }
}