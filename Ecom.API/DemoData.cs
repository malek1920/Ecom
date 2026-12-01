using Ecom.Core.Entities.Product;
using Ecom.infrastructure.Data;

namespace Ecom.API
{
    /// <summary>
    /// Ajoute quelques catégories et produits de démonstration au premier démarrage,
    /// en utilisant les images déjà présentes dans wwwroot/Images.
    /// </summary>
    public static class DemoData
    {
        public static void Seed(AppDbContext db, string webRootPath)
        {
            // Déjà fait ? (il n'existe que le produit "test" créé par la migration)
            if (!db.Products.Any(p => p.Id == 1 && p.Name == "test") || db.Products.Any(p => p.Id != 1))
                return;

            using var transaction = db.Database.BeginTransaction();

            // Supprime le produit "test" de la migration initiale
            var testProduct = db.Products.FirstOrDefault(p => p.Id == 1 && p.Name == "test");
            if (testProduct != null)
            {
                db.Photos.RemoveRange(db.Photos.Where(ph => ph.ProductId == 1));
                db.Products.Remove(testProduct);
            }

            // La catégorie 1 "test" devient "Ordinateurs"
            var laptops = db.Categories.FirstOrDefault(c => c.Id == 1);
            if (laptops == null)
            {
                laptops = new Category { Name = "Ordinateurs", Description = "PC portables" };
                db.Categories.Add(laptops);
            }
            else if (laptops.Name == "test")
            {
                laptops.Name = "Ordinateurs";
                laptops.Description = "PC portables";
            }
            var phones = new Category { Name = "Téléphones", Description = "Smartphones" };
            var watches = new Category { Name = "Montres", Description = "Montres et accessoires" };
            db.Categories.AddRange(phones, watches);
            db.SaveChanges();

            var items = new (string Name, string Folder, string Description, decimal NewPrice, decimal OldPrice, int CategoryId)[]
            {
                ("ASUS ROG Strix G16", "ASUS ROG Strix G16", "PC portable gaming 16 pouces, Intel Core i7, RTX 4060, 16 Go RAM, SSD 1 To.", 1499m, 1699m, laptops.Id),
                ("Lenovo Legion Pro", "Lenovo Legion Pro", "PC portable gaming 16 pouces, AMD Ryzen 7, RTX 4070, 32 Go RAM.", 1399m, 1599m, laptops.Id),
                ("HP Victus 15.6 i5 Gaming", "HP Victus 15.6 i5 Gaming", "PC portable 15,6 pouces, Intel Core i5, GTX 1650, 8 Go RAM, SSD 512 Go.", 799m, 899m, laptops.Id),
                ("ASUS TUF Dash 15 (2022)", "ASUS TUF Dash 15 (2022)", "PC portable fin et léger, Intel Core i7, RTX 3060, écran 144 Hz.", 999m, 1199m, laptops.Id),
                ("ASUS ROG Zephyrus", "ASUS ROG ZEPHRA", "Ultrabook gaming premium, écran QHD 165 Hz.", 1799m, 1999m, laptops.Id),
                ("Apple iPhone 13", "Apple iPhone 13", "Écran Super Retina XDR 6,1 pouces, puce A15 Bionic, 128 Go.", 599m, 699m, phones.Id),
                ("Apple iPhone 15 Pro", "Apple iPhone 15 Pro", "Titane, puce A17 Pro, triple caméra 48 Mpx, 256 Go.", 999m, 1099m, phones.Id),
                ("FOSSiBOT F106 Pro", "FOSSiBOT F106 Pro", "Smartphone robuste IP68, batterie 10 600 mAh.", 199m, 249m, phones.Id),
                ("Montre Casio Homme", "Casio Men's", "Montre analogique classique, bracelet en acier inoxydable.", 49m, 69m, watches.Id),
            };

            foreach (var item in items)
            {
                var product = new Product
                {
                    Name = item.Name,
                    Description = item.Description,
                    NewPrice = item.NewPrice,
                    OldPrice = item.OldPrice,
                    CategoryId = item.CategoryId,
                    Photos = new List<Photo>()
                };

                var folder = Path.Combine(webRootPath ?? "wwwroot", "Images", item.Folder);
                if (Directory.Exists(folder))
                {
                    foreach (var file in Directory.GetFiles(folder).OrderBy(f => f))
                    {
                        product.Photos.Add(new Photo { ImageName = $"/Images/{item.Folder}/{Path.GetFileName(file)}" });
                    }
                }
                db.Products.Add(product);
            }
            db.SaveChanges();
            transaction.Commit();
        }
    }
}
