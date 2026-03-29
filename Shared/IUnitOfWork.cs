using System;
using System.Collections.Generic;
using System.Text;

namespace TestConsole1.Shared
{
    public interface IUnitOfWork
    {
        Task SaveChangesAsync();
    }
}
