using Hashage2025;
public class Program
{
    public static void Main(string[] args)
    {
        string motHasher = "Le serrano est très salé Johan.";
        Hashage hashage = new Hashage();
        string hashSHA256 = hashage.GenerateSHA256String(motHasher);
        Console.WriteLine(hashSHA256);
        string hashSale = hashage.LeSerranoTresSale(hashSHA256);
        Console.WriteLine(hashSale);
    }
}