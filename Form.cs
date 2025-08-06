namespace Testing
{
    public class Form
    {
        protected double G;
        protected double H;

        public Form(double G, double H)
        {
            this.G = G;
            this.H = H;
        }
        
        public virtual double GetScope()
        {
            return G * 2 + H * 2;
        }
    }
}