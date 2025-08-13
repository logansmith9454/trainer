namespace EOLRbTrainer
{
    internal static class Program
    {
        private static void Main()
        {
            Solve();
        }

        private static void Solve()
        {
            Console.Clear();
            var scrambledCube = GetScramble();
            // scrambledCube.DisplayCube();
            var solutionMoves = Solve(scrambledCube);
            DisplaySolution(solutionMoves);

        }
        private static Cube GetScramble()
        {
            var scrambledCube = new Cube();
            Console.Clear();
            var cornerInt = 4;
            var goodCorners = false;
            while (goodCorners == false)
            {
                Console.Write("What is the corner position? (solved = 0, U = 1, U2 = 2, U' = 3)> ");
                var cornerInput = Console.ReadLine();
                try
                {
                    cornerInt = Convert.ToInt32(cornerInput);
                }
                catch
                {
                    Console.WriteLine("Invalid input. Please enter an integer.");
                    continue;
                }

                if (cornerInt < 0 || cornerInt > 3)
                {
                    Console.WriteLine("Invalid input. Please enter an integer between 0 and 3.");
                }
                else
                {
                    goodCorners = true;
                }
            }

            scrambledCube.MoveCorners(cornerInt);

            var centerInt = 0;
            var goodCenters = false;
            while (goodCenters == false)
            {
                Console.Write("Are the centers oriented? (ori = 1, not ori = 0)> ");
                var centerInput = Console.ReadLine();
                try
                {
                    centerInt = Convert.ToInt32(centerInput);
                }
                catch
                {
                    Console.WriteLine("Invalid input. Please enter either 0 or 1.");
                    continue;
                }

                if (centerInt < 0 || centerInt > 1)
                {
                    Console.WriteLine("Invalid input. Please enter either 0 or 1.");
                }
                else
                {
                    goodCenters = true;
                }
            }

            if (centerInt == 0)
            {
                scrambledCube.MoveCenters(1);
            }

            Console.WriteLine("\nEnter the locations of the following pieces.");
            Console.WriteLine("Type the location first (locations are: a, b, c, d, u, w)");
            Console.WriteLine("Type the orientation second (1 for oriented, 0 for misoriented)");
            Console.WriteLine("Your input should look like this: d1");
            var unclaimedEdges = new List<char> { 'a', 'b', 'c', 'd', 'u', 'w' };
            foreach (var lrEdge in scrambledCube.GetLrList())
            {
                var lrCheck = false;
                while (lrCheck == false)
                {
                    Console.Write($"Where is {lrEdge.GetLocation()} located?> ");
                    var lrInput = Console.ReadLine();
                    if (lrInput == null || lrInput.Length != 2)
                    {
                        Console.WriteLine("Invalid input length. Input should be 2 characters.");
                    }
                    else
                    {
                        var lrLocation = lrInput[0];
                        var lrOrientation = lrInput[1];
                        if (!unclaimedEdges.Contains(lrLocation))
                        {
                            Console.WriteLine("An edge is already there.");
                        }
                        else
                        {
                            var orientation = true;
                            if (lrOrientation == '0')
                            {
                                orientation = false;
                            }
                            else if (lrOrientation == '1')
                            {
                                orientation = true;
                            }
                            else
                            {
                                Console.WriteLine("Invalid orientation. Please enter either 0 or 1");
                            }

                            unclaimedEdges.Remove(lrLocation);
                            // Console.WriteLine($"Orientation: {orientation}");
                            lrEdge.Move(lrLocation, orientation);
                            lrCheck = true;
                        }
                    }
                }
            }

            for (var i = 0; i < 4; i++)
            {
                var oriEdge = scrambledCube.GetOriList()[i];

                var location = unclaimedEdges[i];
                var oriCheck = false;
                while (oriCheck == false)
                {
                    Console.Write($"What orientation is {unclaimedEdges[i]}?> ");
                    var oriInput = Console.ReadLine();
                    if (oriInput == null || oriInput.Length != 1)
                    {
                        Console.WriteLine("Invalid input length. Input should be 1 character.");
                    }
                    else
                    {
                        var orientation = 0;
                        try
                        {
                            orientation = Convert.ToInt32(oriInput);
                        }
                        catch
                        {
                            Console.WriteLine("Invalid orientation. Please enter either 0 or 1");
                        }

                        var orientationBool = Convert.ToBoolean(orientation);
                        oriEdge.Move(location, orientationBool);
                        oriCheck = true;
                    }
                }
            }

            scrambledCube.ValidateState();
            return scrambledCube;

        }

        private static List<string> Solve(Cube scrambledCube)
        {
            var solutionMoves = new List<string>();

            var scrambledTuple = scrambledCube.CubeToTuple();
            var solvedTuple = (0, true, (('b', true), ('d', true)), (true, true, true, true));

            var scrambledSide =
                    new List<Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string>>
                    {
                        new Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string>
                            { { scrambledTuple, " " } }
                    };

            var solvedSide = new List<Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string>>
                {
                    new Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string>
                        { { solvedTuple, " " } }
                };

            var uCube = new Cube();
            uCube.U();
            solvedSide[0][uCube.CubeToTuple()] = " ";

            var upCube = new Cube();
            upCube.Up();
            solvedSide[0][upCube.CubeToTuple()] = " ";

            var muCube = new Cube();
            muCube.M();
            muCube.U();
            solvedSide[0][muCube.CubeToTuple()] = " ";

            var mupCube = new Cube();
            mupCube.M();
            mupCube.Up();
            solvedSide[0][mupCube.CubeToTuple()] = " ";


            var uCubeScram = new Cube(scrambledCube);
            uCubeScram.U();
            scrambledSide[0][uCubeScram.CubeToTuple()] = "(U)";

            var upCubeScram = new Cube(scrambledCube);
            upCubeScram.Up();
            scrambledSide[0][upCubeScram.CubeToTuple()] = "(U')";

            var u2CubeScram = new Cube(scrambledCube);
            u2CubeScram.U2();
            scrambledSide[0][u2CubeScram.CubeToTuple()] = "(U2)";

            if (scrambledTuple == solvedTuple)
            {
                return new List<string> { "None" };
            }

            for (var layer = 0; layer < 15; layer++)
            {
                scrambledSide.Add(
                    new Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string>());


                foreach (var cubeState in scrambledSide[layer])
                {
                    TurnCube(cubeState, scrambledSide[layer + 1]);
                }

                solutionMoves = CheckSolved(solvedTuple, solvedSide[layer], scrambledSide[layer + 1]);

                if (solutionMoves[0].Length > 2)
                {
                    return solutionMoves;
                }

                solvedSide.Add(
                    new Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string>());

                foreach (var currentState in solvedSide[layer])
                {
                    TurnCube(currentState, solvedSide[layer + 1]);
                }

                solutionMoves = CheckSolved(solvedTuple, solvedSide[layer + 1], scrambledSide[layer + 1]);

                if (solutionMoves[0].Length > 2)
                {
                    return solutionMoves;
                }

            }

            return solutionMoves;

        }

        private static void TurnCube(
            KeyValuePair<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string> cubeState,
            Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string> location)
        {
            var moves = cubeState.Value;
            var newCube = TupleToCube(cubeState.Key);
            char lastMove;
            if (moves[^1] == 'M' | moves[^1] == 'U')
            {
                lastMove = moves[^1];
            }
            else if ((moves.Length > 1) && moves[^2] == 'M' | moves[^2] == 'U')
            {
                lastMove = moves[^2];
            }
            else if ((moves.Length > 2) && moves[^3] == 'M' | moves[^3] == 'U')
            {
                lastMove = moves[^3];
            }
            else
            {
                newCube.AllMoves(moves, location);
                lastMove = ' ';
            }


            switch (lastMove)
            {
                case 'U':
                {
                    newCube.MMoves(moves, location);
                    break;
                }
                case 'M':
                {
                    newCube.UMoves(moves, location);
                    break;
                }
            }
            // if (lastMove == 'U')
            // {
            //     newCube.MMoves(moves, location);
            // }
            // else if (lastMove == 'M')
            // {
            //     newCube.UMoves(moves, location);
            // }
        }

        private static List<string> CheckSolved(
            (int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)) solvedTuple,
            Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string> solvedSide,
            Dictionary<(int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)), string> scrambledSide)
        {
            var solutionMoves = new List<string>();
            // (int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)) middleState;

            if (solvedSide.Count == 1)
            {
                string? solution;
                var solved = scrambledSide.TryGetValue(solvedTuple, out solution);
                if (solved)
                {
                    solutionMoves.Add(solution!);
                    return solutionMoves;
                }
            }

            else
            {
                var testDuplicate = scrambledSide.Keys.Intersect(solvedSide.Keys);
                if (testDuplicate.Any())
                {
                    var middleStates = scrambledSide.Keys.Intersect(solvedSide.Keys);
                    Console.WriteLine("\nSolution found!");
                    foreach (var solvedState in middleStates)
                    {
                        solutionMoves.Add(scrambledSide[solvedState].Trim() + " " + InvertMoves(solvedSide[solvedState]).Trim().Trim());
                    }
                    
                    
                    
                    
                    
                    // var scrambledMoves = scrambledSide[middleStates];
                    // var solvedMoves = solvedSide[middleStates];
                    // solutionMoves.Add(scrambledMoves);
                    // if (solvedMoves != " ")
                    // {
                    //     solutionMoves.Add(solvedMoves);
                    // }
                    // else
                    // {
                    //     solutionMoves.Add(" ");
                    // }
                }
                else
                {
                    solutionMoves.Add(" ");
                }
            }
            
            return solutionMoves;
        }

        private static Cube TupleToCube((int, bool, ((char, bool), (char, bool)), (bool, bool, bool, bool)) tupledCube)
        {
            var unclaimedEdges = new List<char> { 'a', 'b', 'c', 'd', 'u', 'w' };
            var cornerInt = tupledCube.Item1;
            var centerBool = tupledCube.Item2;
            var lrTuple = tupledCube.Item3;
            var oriTuple = tupledCube.Item4;
            var bTuple = lrTuple.Item1;
            var dTuple = lrTuple.Item2;

            var corners = new Corners(cornerInt);
            var centers = new Centers(centerBool);
            var lrb = new Lr(bTuple.Item1, bTuple.Item2, 'b');
            unclaimedEdges.Remove(bTuple.Item1);
            var lrd = new Lr(dTuple.Item1, dTuple.Item2, 'd');
            unclaimedEdges.Remove(dTuple.Item1);

            var ori1 = new Ori(unclaimedEdges[0], oriTuple.Item1);
            var ori2 = new Ori(unclaimedEdges[1], oriTuple.Item2);
            var ori3 = new Ori(unclaimedEdges[2], oriTuple.Item3);
            var ori4 = new Ori(unclaimedEdges[3], oriTuple.Item4);
            var newCube = new Cube(corners, centers, lrb, lrd, ori1, ori2, ori3, ori4);

            return newCube;
        }

        private static void DisplaySolution(List<string> solutionMoves)
        {
            if (solutionMoves[0] == "None")
            {
                Console.WriteLine("It's already solved!");
            }
            else if (solutionMoves.Count == 1)
            {
                Console.WriteLine("\nMove count: 1");
                Console.WriteLine($"Solution: {solutionMoves[0].Trim()}");
            }
            else
            {
                var movecount = 0;
                foreach (var move in solutionMoves[0].Trim().Split(" "))
                {
                    if (!(move.Contains('(')))
                    {
                        movecount += 1;
                    }
                }
                Console.WriteLine($"{solutionMoves.Count} solutions");
                Console.WriteLine($"Move count: {movecount}");
                foreach (var solution in solutionMoves)
                {
                    Console.WriteLine(solution);

                }
                // foreach (var solution in solutionMoves)
                // {
                //     Console.WriteLine($"Solution: {solution}, {solution == " "}");
                // }
            }
        }

        private static string InvertMoves(string moves)
        {
            var turnMap = new Dictionary<string, string>
            {
            
                { "U", "U'" }, { "U'", "U" }, { "U2", "U2" }, { "M", "M'" }, { "M'", "M" }, { "M2", "M2" }, { "M*", "M*" }
            };
            var invertedMoves = new List<string>();
            var trimmedMoves = moves.Trim();
            // Console.WriteLine($"Moves to invert: {trimmedMoves.Length}");
            var movesList = trimmedMoves.Split(" ");
            // Console.WriteLine($"Moves in list: {trimmedMoves.Length}");
            foreach (var move in movesList)
            {
                if (move != "")
                {
                    invertedMoves.Add(turnMap[move]);
                }
            }

            invertedMoves.Reverse();
            var invertedString = string.Join(" ", invertedMoves);
            return invertedString;
        }

    }
}