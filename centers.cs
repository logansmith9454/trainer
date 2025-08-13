namespace EOLRbTrainer
{
    internal class Centers : Cycle
    {
        private bool _isOriented;

        public Centers()
        {
            _isOriented = true;
        }

        public Centers(bool isOriented)
        {
            if (!isOriented)
            {
                SetRotation(1);
            }

            _isOriented = isOriented;
        }

        public Centers(Centers centers) : base(centers.GetRotation())
        {
            _isOriented = centers.GetIsOriented();
        }

        public bool GetIsOriented()
        {
            return _isOriented;

        }


        public override void Move(int rotations)
        {
            base.Move(rotations);
            if (GetRotation() == 1 || GetRotation() == 3)
            {
                _isOriented = false;
            }
            else
            {
                _isOriented = true;
            }
        }
    }
}