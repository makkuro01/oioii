namespace praktikatest
{
    public class Class1
    {

        public List<double> Results = new List<double>();
        public double Celsia(double a)
        {
            double result = (a*1.8)+32;
            Results.Add(result);
            return result;
        }
        public double farengeit(double a)
        {
            double result = (a - 32) / 1.8;
            Results.Add(result);
            return result;
        }
        public double metr (double a)
        {
            double result = a * 3.28084;
            Results.Add(result);
            return result;
        }
        public double fyt (double a)
        {
            double result = a / 3.28084;
            Results.Add(result);
            return result;
        }
        public double kg(double a)
        {
            double result = a * 2.205;
            Results.Add(result);
            return result;
        }
        public double fynt(double a)
        {
            double result = a/2.205;
            Results.Add(result);
            return result;
        }
        public void ClearHistory()
        {
            Results.Clear();
            
        }
        public List<double> GetHistory()
        {
            return new List<double>(Results); 
        }
    }
}
