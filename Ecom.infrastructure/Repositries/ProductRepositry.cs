using AutoMapper;
using Ecom.Core.DTO;
using Ecom.Core.Entities.Product;
using Ecom.Core.interfaces;
using Ecom.Core.Services;
using Ecom.Core.Sharing;
using Ecom.infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Ecom.infrastructure.Repositries
{
    public class ProductRepositry : GenericRepositry<Product>, IProductRepositry
    {
        private readonly AppDbContext context;
        private readonly IMapper mapper;
        private readonly IImageManagementService imageManagementService;
        public ProductRepositry(AppDbContext context, IMapper mapper, IImageManagementService imageManagementService) : base(context)
        {
            this.context = context;
            this.mapper = mapper;
            this.imageManagementService = imageManagementService;
        }
        public async Task<IEnumerable<ProductDTO>> GetAllAsync(ProductParams productParams)
        {
            var query = context.Products
                .Include(m => m.Category)
                .Include(m => m.Photos)
                .AsNoTracking();



            foreach (var word in (productParams.Search ?? "").Split(' ', StringSplitOptions.RemoveEmptyEntries))
                query = query.Where(p => p.Name.Contains(word) || p.Description.Contains(word));

            if (productParams.CategoryId.HasValue)
                query = query.Where(p => p.CategoryId == productParams.CategoryId);

            productParams.TotatlCount = await query.CountAsync();
            query = productParams.Sort switch
            {
                "PriceAce" => query.OrderBy(p => p.NewPrice).ThenBy(p => p.Id),
                "PriceDce" => query.OrderByDescending(p => p.NewPrice).ThenBy(p => p.Id),
                _ => query.OrderBy(p => p.Name).ThenBy(p => p.Id)
            };
            var page = await query.Skip(productParams.pageSize * (productParams.PageNumber - 1))
                .Take(productParams.pageSize).ToListAsync();
            return mapper.Map<List<ProductDTO>>(page);
        }

        public async Task<bool> AddAsync(AddProductDTO productDTO)
        {
            var product = mapper.Map<Product>(productDTO);
            var images = await imageManagementService.AddImageAsync(productDTO.Photo, productDTO.Name);
            product.Photos = images.Select(path => new Photo { ImageName = path }).ToList();
            context.Products.Add(product);
            await SaveWithImagesAsync(images);
            return true;
        }

        public async Task<bool> UpdateAsync(UpdateProductDTO dto)
        {
            var product = await context.Products.Include(p => p.Photos).FirstOrDefaultAsync(p => p.Id == dto.Id);
            if (product == null) return false;
            mapper.Map(dto, product);
            if (dto.Photo == null || dto.Photo.Count == 0)
            {
                await context.SaveChangesAsync();
                return true;
            }
            var previous = product.Photos.ToList();
            var images = await imageManagementService.AddImageAsync(dto.Photo, dto.Name);
            context.Photos.RemoveRange(previous);
            product.Photos = images.Select(path => new Photo { ImageName = path }).ToList();
            await SaveWithImagesAsync(images);
            foreach (var photo in previous) imageManagementService.DeleteImageAsync(photo.ImageName);
            return true;
        }

        private async Task SaveWithImagesAsync(List<string> images)
        {
            try { await context.SaveChangesAsync(); }
            catch
            {
                foreach (var path in images) imageManagementService.DeleteImageAsync(path);
                throw;
            }
        }

        public async Task DeleteAsync(Product product)
        {
            var paths = await context.Photos.Where(p => p.ProductId == product.Id).Select(p => p.ImageName).ToListAsync();
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            foreach (var path in paths) imageManagementService.DeleteImageAsync(path);
        }
    }
}
