namespace EOLRbTrainer
{
    internal class Corners : Cycle
    {
        public Corners()
        {
        }

        public Corners(int rotation) : base(rotation)
        {
        }

        public Corners(Corners corners) : base(corners.GetRotation())
        {
        }
    }
}