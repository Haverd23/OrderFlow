using System;
using System.Collections.Generic;
using System.Text;

namespace Order.Core.Data
{
    public interface IRepository
    {
        IUnityOfWork UnityOfWork { get; }
    }
}
