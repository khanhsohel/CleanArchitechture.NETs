using Application_Layer.Interfaces;
using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Features.Product.Commands
{
    public class CreateProductCommand : IRequest<int>
    {
        public string ProductName { get; set; }
        public string ProductDescription { get; set; }

        public int Price { get; set; }

        internal class CreateProductCommandHandler : IRequestHandler<CreateProductCommand, int>
        {
            private readonly IProductDbContext _dbContext;
            private readonly IProductDbContext _dbContext;
            private readonly IMapper _mapper;  //Register Automapper

          

            public CreateProductCommandHandler(IProductDbContext dbContext , IMapper mapper)
            {
                _dbContext = dbContext;
                _mapper = mapper; //Create Instance
            }

            public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
            {
                //Here mediatR will give data to handler and handler will further do the things
                //return 1;

                var product = _mapper.Map < Domain_Layer.Entities.Product> (request);
                                             //Hume data kaha update karna hai    //Hamara Data Kahase aa raha  
              


                //var product = new Domain_Layer.Entities.Product();

                //Here we have create product table instance in product variable and also we have request 
                //product.ProductName = request.ProductName;
                //product.ProductDescription = request.ProductDescription;
                //product.Price = request.Price;
                //product.CreatedBy = request.ProductName;
                await _dbContext.Products.AddAsync(product);
                await _dbContext.SaveChangesAsync();
                return product.Id;


            }
        }
    }
}
