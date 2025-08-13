namespace EOLRbTrainer
{
    class Cube
    {

        private readonly Lr _lrb;
        private readonly Lr _lrd;
        private readonly Ori _ori1;
        private readonly Ori _ori2;
        private readonly Ori _ori3;
        private readonly Ori _ori4;
        private readonly Corners _corners;
        private readonly Centers _centers;

        private readonly Dictionary<char, char> _uDict = new Dictionary<char, char>
            { { 'a', 'b' }, { 'b', 'c' }, { 'c', 'd' }, { 'd', 'a' } };

        private readonly Dictionary<char, char> _uPDict = new Dictionary<char, char>
            { { 'a', 'd' }, { 'd', 'c' }, { 'c', 'b' }, { 'b', 'a' } };

        private readonly Dictionary<char, char> _u2Dict = new Dictionary<char, char>
            { { 'a', 'c' }, { 'c', 'a' }, { 'b', 'd' }, { 'd', 'b' } };

        private readonly Dictionary<char, char> _mDict = new Dictionary<char, char>
            { { 'a', 'c' }, { 'c', 'u' }, { 'u', 'w' }, { 'w', 'a' } };

        private readonly Dictionary<char, char> _mpDict = new Dictionary<char, char>
            { { 'a', 'w' }, { 'w', 'u' }, { 'u', 'c' }, { 'c', 'a' } };

        private readonly Dictionary<char, char> _m2Dict = new Dictionary<char, char>
            { { 'a', 'u' }, { 'u', 'a' }, { 'c', 'w' }, { 'w', 'c' } };

        private readonly List<Edge> _allEdges = new List<Edge>();
        private readonly List<Lr> _lrEdges = new List<Lr>();
        private readonly List<Ori> _oriEdges = new List<Ori>();




        public Cube()
        {
            _lrb = new Lr('b', true, 'b');
            _lrd = new Lr('d', true, 'd');
            _ori1 = new Ori('a', true);
            _ori2 = new Ori('c', true);
            _ori3 = new Ori('u', true);
            _ori4 = new Ori('w', true);
            _corners = new Corners();
            _centers = new Centers();
            _allEdges.Add(_lrb);
            _allEdges.Add(_lrd);
            _allEdges.Add(_ori1);
            _allEdges.Add(_ori2);
            _allEdges.Add(_ori3);
            _allEdges.Add(_ori4);
            _lrEdges.Add(_lrb);
            _lrEdges.Add(_lrd);
            _oriEdges.Add(_ori1);
            _oriEdges.Add(_ori2);
            _oriEdges.Add(_ori3);
            _oriEdges.Add(_ori4);


        }

        public Cube(Corners corners, Centers centers, Lr lrb, Lr lrd, Ori ori1, Ori ori2, Ori ori3, Ori ori4)
        {
            _corners = corners;
            _centers = centers;
            _lrb = lrb;
            _lrd = lrd;
            _ori1 = ori1;
            _ori2 = ori2;
            _ori3 = ori3;
            _ori4 = ori4;
            _allEdges.Add(_lrb);
            _allEdges.Add(_lrd);
            _allEdges.Add(_ori1);
            _allEdges.Add(_ori2);
            _allEdges.Add(_ori3);
            _allEdges.Add(_ori4);
            _lrEdges.Add(_lrb);
            _lrEdges.Add(_lrd);
            _oriEdges.Add(_ori1);
            _oriEdges.Add(_ori2);
            _oriEdges.Add(_ori3);
            _oriEdges.Add(_ori4);
        }

        public Cube(Cube cube)
        {
            _corners = new Corners(cube._corners);
            _centers = new Centers(cube._centers);
            _lrb = new Lr(cube._lrb);
            _lrd = new Lr(cube._lrd);
            _ori1 = new Ori(cube._ori1);
            _ori2 = new Ori(cube._ori2);
            _ori3 = new Ori(cube._ori3);
            _ori4 = new Ori(cube._ori4);
            _allEdges.Add(_lrb);
            _allEdges.Add(_lrd);
            _allEdges.Add(_ori1);
            _allEdges.Add(_ori2);
            _allEdges.Add(_ori3);
            _allEdges.Add(_ori4);
            _lrEdges.Add(_lrb);
            _lrEdges.Add(_lrd);
            _oriEdges.Add(_ori1);
            _oriEdges.Add(_ori2);
            _oriEdges.Add(_ori3);
            _oriEdges.Add(_ori4);
        }

        public List<Lr> GetLrList()
        {
            return _lrEdges;
        }

        public List<Ori> GetOriList()
        {
            return _oriEdges;
        }

        public int GetCentersRotation()
        {
            return _centers.GetRotation();
        }

        public void MoveCorners(int rotation)
        {
            _corners.Move(rotation);
        }

        public void MoveCenters(int rotation)
        {
            _centers.Move(rotation);
        }

        public void U()
        {
            foreach (Edge edge in _allEdges)
            {
                if ("abcd".Contains(edge.GetLocation()))
                {
                    edge.Move(_uDict[edge.GetLocation()], true);
                }
            }

            _corners.Move(1);

        }

        public void Up()
        {
            foreach (Edge edge in _allEdges)
            {
                if ("abcd".Contains(edge.GetLocation()))
                {
                    edge.Move(_uPDict[edge.GetLocation()], true);
                }
            }

            _corners.Move(3);
        }

        public void U2()
        {
            foreach (var edge in _allEdges)
            {
                if ("abcd".Contains(edge.GetLocation()))
                {
                    edge.Move(_u2Dict[edge.GetLocation()], true);
                }
            }

            _corners.Move(2);
        }

        public void M()
        {
            foreach (var edge in _allEdges)
            {
                if ("acuw".Contains(edge.GetLocation()))
                {
                    edge.Move(_mDict[edge.GetLocation()], false);
                }
            }

            _centers.Move(1);
        }

        private void Mp()
        {
            foreach (var edge in _allEdges)
            {
                if ("acuw".Contains(edge.GetLocation()))
                {
                    edge.Move(_mpDict[edge.GetLocation()], false);
                }
            }

            _centers.Move(3);
        }

        private void M2()
        {
            foreach (var edge in _allEdges)
            {
                if ("acuw".Contains(edge.GetLocation()))
                {
                    edge.Move(_m2Dict[edge.GetLocation()], true);
                }
            }

            _centers.Move(2);
        }

        public void UMoves(string moves,
            Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string> location)
        {
            var uCube = new Cube(this);
            uCube.U();
            location[uCube.CubeToTuple()] = moves + " U";

            var upCube = new Cube(this);
            upCube.Up();
            location[upCube.CubeToTuple()] = moves + " U'";

            var u2Cube = new Cube(this);
            u2Cube.U2();
            location[u2Cube.CubeToTuple()] = moves + " U2";
        }

        public void MMoves(string moves,
            Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string> location)
        {
            var mCube = new Cube(this);
            mCube.M();
            var mTuple = mCube.CubeToTuple();

            var mpCube = new Cube(this);
            mpCube.Mp();
            var mpTuple = mpCube.CubeToTuple();

            if (mTuple == mpTuple)
            {
                location[mTuple] = moves + " M*";
            }
            else
            {
                location[mTuple] = moves + " M";
                location[mpTuple] = moves + " M'";
            }

            var m2Cube = new Cube(this);
            m2Cube.M2();
            location[m2Cube.CubeToTuple()] = moves + " M2";
        }

        public void AllMoves(string moves,
            Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string> location)
        {
            var uCube = new Cube(this);
            uCube.U();
            location[uCube.CubeToTuple()] = moves + " U";

            var upCube = new Cube(this);
            upCube.Up();
            location[upCube.CubeToTuple()] = moves + " U'";

            var u2Cube = new Cube(this);
            u2Cube.U2();
            location[u2Cube.CubeToTuple()] = moves + " U2";

            var mCube = new Cube(this);
            mCube.M();
            var mTuple = mCube.CubeToTuple();

            var mpCube = new Cube(this);
            mpCube.Mp();
            var mpTuple = mpCube.CubeToTuple();

            if (mTuple == mpTuple)
            {
                location[mTuple] = moves + " M*";
            }
            else
            {
                location[mTuple] = moves + " M";
                location[mpTuple] = moves + " M'";
            }

            var m2Cube = new Cube(this);
            m2Cube.M2();
            location[m2Cube.CubeToTuple()] = moves + " M2";
        }

        private void DisplayCube()
        {
            Console.WriteLine($"Corners location: {_corners.GetRotation()}");
            Console.WriteLine($"Centers oriented: {_centers.GetIsOriented()}");
            foreach (var lrEdge in _lrEdges)
                Console.WriteLine(
                    $"Lr edge: {lrEdge.GetSolvedLocation()} - Location: {lrEdge.GetLocation()} - Orientation: {lrEdge.GetOrientation()}");
            _oriEdges.Sort((x, y) => x.GetLocation().CompareTo(y.GetLocation()));

            foreach (var oriEdge in _oriEdges)
            {
                Console.WriteLine(
                    $"Ori edge location: {oriEdge.GetLocation()} - Orientation: {oriEdge.GetOrientation()}");
            }
        }

        public void ValidateState()
        {
            var flipParity = false;
            foreach (var edge in _allEdges)
            {
                if (edge.GetOrientation() == false)
                {
                    flipParity = !flipParity;
                }
            }

            if (flipParity)
            {
                this.DisplayCube();
                throw new ArgumentException(
                    "Invalid cube state (edge parity). Please restart the program and enter valid inputs.");
            }
        }

        public (int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)) CubeToTuple()
        {
            var cornerInt = _corners.GetRotation();
            var centerBool = _centers.GetIsOriented();
            var lrTuple = ((_lrb.GetLocation(), _lrb.GetOrientation()), ((_lrd.GetLocation(), _lrd.GetOrientation())));
            List<(char loc, bool ori)> oriList = new List<(char, bool)>();
            foreach (var oriEdge in _oriEdges)
            {
                oriList.Add((oriEdge.GetLocation(), oriEdge.GetOrientation()));
            }

            oriList.Sort((x, y) => x.loc.CompareTo(y.loc));
            var oriTuple = (oriList[0].ori, oriList[1].ori, oriList[2].ori, oriList[3].ori);
            return (cornerInt, centerBool, lrTuple, oriTuple);
        }
    }
}