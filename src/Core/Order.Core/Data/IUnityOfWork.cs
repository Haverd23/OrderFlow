using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Core.Data
{
    public interface IUnityOfWork
    {
        Task<bool> Commit();
    }
}
