using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VacationRequest.Core.WorkFlow
{
    internal interface IRequestHandler
    {
        void SetNextHandler(IRequestHandler next);
        void Process(VcationRequest request);
    }
}
