using Heimdall.Domain.Entities;
using Heimdall.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Heimdall.Infrastructure.Persistence.Repositories;

internal sealed class UserRepository(ILogger<IRepository<User>> logger, ApplicationDbContext dbContext)
    : BaseRepository<User>(logger, dbContext), IUserRepository;
