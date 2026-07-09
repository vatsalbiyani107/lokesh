using concurrentEvent;
using concurrentEvent.Models;
using Microsoft.EntityFrameworkCore;

int totalRequests = 200;

var tasks = new List<Task>();
for (int i = 1; i <= totalRequests; i++)
{
    int id = i;

    tasks.Add(SaveRecord(id));
}

await Task.WhenAll(tasks);
async Task SaveRecord(int id)
{
    using (var db = new pikeContext())
    {
        var slabService = new clsSlab(db);

        var slab = new tblSlab
        {
            Slabid = "HSM-2024-00124",
            weight = 100 + id,
            Length = 200 + id,
            width = 50 + id,
            status = "Rolled"
        };


        await slabService.insertSlab(slab);

        Console.WriteLine($"Completed Request {slab.Slabid} {slab.weight} {slab.width} {slab.Length} {slab.status}");
    }
}
