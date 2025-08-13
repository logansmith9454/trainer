namespace EOLRbTrainer
{
    internal class Cycle
    {
        private int _rotation;

        protected Cycle()
        {
            _rotation = 0;
        }

        protected Cycle(int rotation)
        {
            _rotation = rotation;
        }

        public int GetRotation()
        {
            return _rotation;
        }

        public void SetRotation(int rotation)
        {
            _rotation = rotation;
        }

        public virtual void Move(int rotations)
        {
            _rotation = (_rotation + rotations) % 4;
        }

    }
}