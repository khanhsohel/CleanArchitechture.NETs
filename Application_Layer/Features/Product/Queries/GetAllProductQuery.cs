using Application_Layer.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application_Layer.Features.Product.Queries
{
    public class GetAllProductQuery:IRequest<IEnumerable<Domain_Layer.Entities.Product>>
    {
        internal class GetAllProductQueryHandler : IRequestHandler<GetAllProductQuery, IEnumerable<Domain_Layer.Entities.Product>>
        {

            private readonly IProductDbContext _dbContext;

            public GetAllProductQueryHandler(IProductDbContext dbContext)
            {
                _dbContext = dbContext;
            }

            public async Task<IEnumerable<Domain_Layer.Entities.Product>> Handle(GetAllProductQuery request, CancellationToken cancellationToken)
            {

                var result = await _dbContext.Products.ToListAsync(cancellationToken);
                return result;
                
            }
        }


    }

 
}
