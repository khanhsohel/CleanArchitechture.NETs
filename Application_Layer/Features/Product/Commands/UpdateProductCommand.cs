using Application_Layer.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Features.Product.Commands
{
    public class UpdateProductCommand : IRequest<int>
    {
        public int Id { get; set; }
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }

        public int Price { get; set; }

        internal class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, int>
        {
            private readonly IProductDbContext _dbContext;

            public UpdateProductCommandHandler(IProductDbContext dbContext)
            {
                _dbContext = dbContext;
            }

            public async Task<int> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
            {
               var product = await _dbContext.Products.Where(x => x.Id == request.Id).FirstOrDefaultAsync();
                if (product != null) 
                { 
                    product.ProductName = request.ProductName;
                    product.ProductDescription = request.ProductDescription;
                    product.Price = request.Price;

                    await _dbContext.SaveChangesAsync();
                    return product.Id;

                }
               
                return default(int);
            }
        }

    }
}
