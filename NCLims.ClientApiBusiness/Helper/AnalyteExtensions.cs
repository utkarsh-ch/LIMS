using Microsoft.EntityFrameworkCore;
using NCLims.ClientApiBusiness.ResponseModels;
using NCLims.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NCLims.ClientApiBusiness.Helper
{
    public static class AnalyteExtensions
    {
        public static IQueryable<AnalyteResponse> ProjectToAnalyte(
          this IQueryable<Analyte> analytes)
        {
            return analytes.AsNoTracking()
          .Where(a => a.Active &&
                    !a.Deleted)
          .Select(a => new AnalyteResponse
          {
              Name = a.Name,
              Cas = a.Cas
          });
        }
    }
}
