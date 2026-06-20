using Blocks.EntityFrameworkCore;
using Submission.Domain.Entities;

namespace Submission.Persistence.Data.Test;

public static class Seed
{
    public static void SeedTestData(this IServiceProvider serviceProvider)
    {
        serviceProvider.SeedTestData<SubmissionDbContext>(context =>
        {
            context.SeedFromJsonFile<Journal>(disableAutoGenerate: true);
            context.SeedFromJsonFile<Person>(disableAutoGenerate: true);
        });
    }
}
