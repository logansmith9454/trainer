namespace EOLRbTrainer
{
    public class Ori(char location, bool orientation) : Edge
    {

        public Ori(Ori oriEdge) : this(oriEdge.GetLocation(), oriEdge.GetOrientation())
        {
        }
        
        // public void SetLocation(char newLocation, bool newOrientation)
        // {
        //     SetLocation(newLocation);
        //     SetOrientation(newOrientation);
        // }


    }
}