using concurrentEvent.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace concurrentEvent
{
    public class clsSlab
    {
        public pikeContext dbcontext;
        public clsSlab(pikeContext _dbContext)
        {
            dbcontext = _dbContext;
        }
        public async Task insertSlab(tblSlab slab)
        {
            var vslab =await ( from s in dbcontext.tblSlabs
                         where s.Slabid == slab.Slabid
                         select s).FirstOrDefaultAsync();
            slab.updatedAt = DateTime.Now;
            if (vslab != null)
            {
                vslab.weight = slab.weight;
                vslab.Length = slab.Length;
                vslab.width = slab.width;
                vslab.status = slab.status;
            }
            else
            {
                await dbcontext.tblSlabs.AddAsync(slab);
            }
            await dbcontext.SaveChangesAsync();
        }
    }
}
