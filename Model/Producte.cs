namespace Model
{
    internal class Producte
    {
        int id;
        int iva;
        string nom, desc, imgUrl;
        ImageSource imgBtm;
        double preu;
        int stock;

        public Producte(int id, int iva, double preu, string nom)
        {
            Id = id;
            Iva = iva;
            Preu = preu;
            Nom = nom;
        }

        public Producte(int id, int iva, double preu, string nom, string desc, string imgUrl, int stock)
        {
            Id = id;
            Iva = iva;
            Preu = preu;
            Nom = nom;
            Desc = desc;
            ImgUrl = imgUrl;
            Stock = stock;
        }

        public int Id { get => id; set => id = value; }
        public int Iva { get => iva; set => iva = value; }
        public double Preu { get => preu; set => preu = value; }
        public string Nom { get => nom; set => nom = value; }
        public string Desc { get => desc; set => desc = value; }
        public string ImgUrl { get => imgUrl; set => imgUrl = value; }
        public ImageSource ImgBtm { get => imgBtm; set => imgBtm = value; }
        public int Stock { get => stock; set => stock = value; }
    }
}
